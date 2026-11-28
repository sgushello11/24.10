using System.Collections.Generic;
using System.Globalization;
using System.Windows;

namespace ShopApp
{
    public partial class DetailsWindow : Window
    {
        private readonly Product _product;

        public DetailsWindow(Product product)
        {
            InitializeComponent();

            _product = product;

            LoadDetails();
        }

        // Загрузка информации
        private void LoadDetails()
        {
            MainWindow.LoadProductInfo(
                new List<Product> { _product });

            var culture =
                CultureInfo.GetCultureInfo("ru-RU");

            Img.Source =
                ImageHelper.Load(_product.ImagePath);

            TxtName.Text = _product.Name;

            TxtCategory.Text =
                $"Категория: {_product.Category?.Name}";

            // Отображение скидки
            if (_product.DiscountPercent > 0)
            {
                TxtOldPrice.Visibility =
                    Visibility.Visible;

                TxtDiscount.Visibility =
                    Visibility.Visible;

                TxtOldPrice.Text =
                    $"Старая цена: {_product.Price.ToString("C", culture)}";

                TxtDiscount.Text =
                    $"Скидка: {_product.DiscountPercent:0.##}%";
            }
            else
            {
                TxtOldPrice.Visibility =
                    Visibility.Collapsed;

                TxtDiscount.Visibility =
                    Visibility.Collapsed;
            }

            // Отображение цены
            TxtPrice.Text =
                $"Цена: {_product.FinalPrice.ToString("C", culture)}";

            TxtStock.Text =
                $"В наличии: {_product.StockQuantity} шт.";

            TxtDesc.Text =
                _product.Description;

            // Отображение рейтинга
            TxtRating.Text =
                $"★ Рейтинг: {_product.AverageRating:F1} / 5";
        }

        // Открытие отзывов
        private void Reviews_Click(
            object sender, RoutedEventArgs e)
        {
            new ReviewWindow(_product).ShowDialog();

            LoadDetails();
        }
    }
}