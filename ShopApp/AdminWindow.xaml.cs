using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace ShopApp
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            LoadProducts();
        }

        // Загрузка товаров
        private void LoadProducts()
        {
            using var db = new AppDbContext();

            var products = db.Products
                .Include(p => p.Category)
                .ToList();

            MainWindow.LoadProductInfo(products);

            ProductsList.ItemsSource = products;
        }

        // Добавление товара
        private void Add_Click(
            object sender, RoutedEventArgs e)
        {
            var window = new ProductEditWindow();

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        // Редактирование товара
        private void Edit_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product product)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            var window = new ProductEditWindow(product);

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        // Изменение активности
        private void ToggleActive_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product selected)
                return;

            using var db = new AppDbContext();

            var product = db.Products.Find(selected.Id);

            if (product == null)
                return;

            product.IsActive = !product.IsActive;

            db.SaveChanges();

            LoadProducts();
        }

        // Удаление товара
        private void Delete_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product selected)
                return;

            using var db = new AppDbContext();

            // Проверка заказов
            if (db.OrderItems.Any(i =>
                i.ProductId == selected.Id))
            {
                MessageBox.Show(
                    "Товар есть в заказах. Его можно только скрыть.");

                return;
            }

            if (MessageBox.Show(
                "Удалить выбранный товар?",
                "Подтверждение",
                MessageBoxButton.YesNo)
                != MessageBoxResult.Yes)
            {
                return;
            }

            var product = db.Products.Find(selected.Id);

            if (product == null)
                return;

            try
            {
                db.Products.Remove(product);

                db.SaveChanges();

                MainWindow.Cart.RemoveAll(
                    p => p.Id == selected.Id);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Изменение скидки
        private void Discount_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product selected)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            string value =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите скидку от 0 до 100:",
                    "Изменение скидки",
                    selected.DiscountPercent.ToString());

            if (string.IsNullOrWhiteSpace(value))
                return;

            if (!decimal.TryParse(value, out decimal discount)
                || discount < 0 || discount > 100)
            {
                MessageBox.Show("Некорректная скидка.");
                return;
            }

            using var db = new AppDbContext();

            var product = db.Products.Find(selected.Id);

            if (product == null)
                return;

            product.DiscountPercent =
                Math.Round(discount, 2);

            db.SaveChanges();

            LoadProducts();
        }

        // Открытие истории
        private void History_Click(
            object sender, RoutedEventArgs e)
        {
            new OrderHistoryWindow().ShowDialog();
        }

        // Открытие аналитики
        private void Analytics_Click(
            object sender, RoutedEventArgs e)
        {
            new AnalyticsWindow().ShowDialog();
        }
    }
}