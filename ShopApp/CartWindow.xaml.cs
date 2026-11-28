using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace ShopApp
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();

            RefreshCart();
        }

        // Обновление корзины
        private void RefreshCart()
        {
            using var db = new AppDbContext();

            var ids = MainWindow.Cart
                .Select(p => p.Id)
                .ToList();

            var products = db.Products
                .Include(p => p.Category)
                .Where(p => ids.Contains(p.Id))
                .ToList();

            MainWindow.LoadProductInfo(products);

            MainWindow.Cart.RemoveAll(p =>
                !products.Any(x => x.Id == p.Id));

            for (int i = 0; i < MainWindow.Cart.Count; i++)
            {
                var product = products.FirstOrDefault(p =>
                    p.Id == MainWindow.Cart[i].Id);

                if (product != null)
                    MainWindow.Cart[i] = product;
            }

            CartList.ItemsSource = null;

            CartList.ItemsSource = MainWindow.Cart;

            UpdateTotal();
        }

        // Расчёт стоимости
        private void UpdateTotal()
        {
            decimal total = MainWindow.Cart
                .Sum(p => p.FinalPrice);

            TotalText.Text =
                $"Итого: {total.ToString("C",
                    CultureInfo.GetCultureInfo("ru-RU"))}";
        }

        // Просмотр товара
        private void Details_Click(
            object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Product product)
            {
                new DetailsWindow(product).ShowDialog();

                RefreshCart();
            }
        }

        // Удаление товара
        private void Remove_Click(
            object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not Product product)
                return;

            MainWindow.Cart.Remove(product);

            CartList.ItemsSource = null;

            CartList.ItemsSource = MainWindow.Cart;

            UpdateTotal();
        }

        // Оформление заказа
        private void Checkout_Click(
            object sender, RoutedEventArgs e)
        {
            if (!MainWindow.Cart.Any())
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            string customerName =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите ваше имя:",
                    "Оформление заказа",
                    "Гость");

            if (string.IsNullOrWhiteSpace(customerName))
                return;

            int orderId;
            decimal total;

            try
            {
                using var db = new AppDbContext();

                // Начало транзакции
                using var transaction =
                    db.Database.BeginTransaction(
                        IsolationLevel.Serializable);

                try
                {
                    // Создание заказа
                    var order = new Order
                    {
                        CustomerName = customerName.Trim(),
                        CreatedAt = DateTime.Now,
                        Status = "Новый",
                        TotalAmount = 0
                    };

                    var groups = MainWindow.Cart
                        .GroupBy(p => p.Id)
                        .OrderBy(g => g.Key)
                        .ToList();

                    foreach (var group in groups)
                    {
                        var product =
                            db.Products.Find(group.Key);

                        int quantity = group.Count();

                        // Проверка остатков
                        if (product == null ||
                            !product.IsActive ||
                            product.StockQuantity < quantity)
                        {
                            throw new Exception(
                                $"Товар {group.First().Name} недоступен.");
                        }

                        // Расчёт скидки
                        decimal price = Math.Round(
                            product.Price *
                            (1 - product.DiscountPercent / 100m),
                            2,
                            MidpointRounding.AwayFromZero);

                        // Добавление позиции
                        order.Items.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            Quantity = quantity,
                            UnitPrice = price
                        });

                        // Расчёт суммы
                        order.TotalAmount +=
                            price * quantity;

                        // Уменьшение остатка
                        product.StockQuantity -= quantity;
                    }

                    // Сохранение заказа
                    db.Orders.Add(order);

                    db.SaveChanges();

                    orderId = order.Id;

                    total = order.TotalAmount;

                    // Подтверждение транзакции
                    transaction.Commit();
                }
                catch
                {
                    // Отмена транзакции
                    transaction.Rollback();

                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка оформления:\n" + ex.Message);

                RefreshCart();

                return;
            }

            // Вывод результата
            MessageBox.Show(
                $"Заказ №{orderId} оформлен!\n" +
                $"Покупатель: {customerName}\n" +
                $"Сумма: {total.ToString("C",
                    CultureInfo.GetCultureInfo("ru-RU"))}");

            // Очистка корзины
            MainWindow.Cart.Clear();

            Close();
        }
    }
}