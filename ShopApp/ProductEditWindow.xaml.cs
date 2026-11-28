using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShopApp
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product? _product;

        public ProductEditWindow(
            Product? productToEdit = null)
        {
            InitializeComponent();

            _product = productToEdit;

            using var db = new AppDbContext();

            // Загрузка категорий
            CmbCategory.ItemsSource =
                db.Categories.ToList();

            CmbCategory.SelectedIndex = 0;

            // Заполнение полей
            if (_product != null)
            {
                TxtTitle.Text = "Редактирование товара";

                TxtName.Text = _product.Name;

                TxtDescription.Text =
                    _product.Description;

                TxtPrice.Text =
                    _product.Price.ToString();

                TxtStock.Text =
                    _product.StockQuantity.ToString();

                TxtDiscount.Text =
                    _product.DiscountPercent.ToString();

                TxtImagePath.Text =
                    _product.ImagePath;

                ChkActive.IsChecked =
                    _product.IsActive;

                CmbCategory.SelectedItem =
                    CmbCategory.Items
                    .Cast<Category>()
                    .FirstOrDefault(c =>
                        c.Id == _product.CategoryId);
            }

            UpdatePreview();
        }

        // Загрузка изображения
        private void UpdatePreview()
        {
            if (ImgPreview == null ||
                TxtImagePath == null)
                return;

            ImgPreview.Source =
                ImageHelper.Load(TxtImagePath.Text);
        }

        private void TxtImagePath_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            UpdatePreview();
        }

        // Выбор изображения
        private void BrowseImage_Click(
            object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string directory = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images");

                Directory.CreateDirectory(directory);

                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(dialog.FileName);

                string destination =
                    Path.Combine(directory, fileName);

                File.Copy(
                    dialog.FileName,
                    destination,
                    true);

                TxtImagePath.Text =
                    Path.Combine("Images", fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Сохранение товара
        private void Save_Click(
            object sender, RoutedEventArgs e)
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите название.");
                return;
            }

            // Проверка цены
            if (!decimal.TryParse(
                TxtPrice.Text, out decimal price)
                || price < 0)
            {
                MessageBox.Show("Введите правильную цену.");
                return;
            }

            // Проверка количества
            if (!int.TryParse(
                TxtStock.Text, out int stock)
                || stock < 0)
            {
                MessageBox.Show("Введите количество.");
                return;
            }

            // Проверка скидки
            if (!decimal.TryParse(
                TxtDiscount.Text, out decimal discount)
                || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100.");
                return;
            }

            if (CmbCategory.SelectedItem is not Category category)
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                Product product;

                if (_product == null)
                {
                    product = new Product();

                    db.Products.Add(product);
                }
                else
                {
                    var existing =
                        db.Products.Find(_product.Id);

                    if (existing == null)
                    {
                        MessageBox.Show("Товар не найден.");
                        return;
                    }

                    product = existing;
                }

                // Заполнение данных
                product.Name =
                    TxtName.Text.Trim();

                product.Description =
                    TxtDescription.Text.Trim();

                product.Price =
                    Math.Round(price, 2);

                product.StockQuantity = stock;

                product.DiscountPercent =
                    Math.Round(discount, 2);

                product.CategoryId = category.Id;

                product.ImagePath =
                    TxtImagePath.Text.Trim();

                product.IsActive =
                    ChkActive.IsChecked == true;

                // Сохранение
                db.SaveChanges();

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения:\n" + ex.Message);
            }
        }
    }
}