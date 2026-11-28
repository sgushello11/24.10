using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShopApp
{
    public partial class MainWindow : Window
    {
        public static List<Product> Cart = new();

        private bool _isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();

            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            using var db = new AppDbContext();

            db.Database.EnsureCreated();

            // Добавление скидки в существующую базу
            db.Database.ExecuteSqlRaw(@"
                IF COL_LENGTH('dbo.Products',
                              'DiscountPercent') IS NULL
                BEGIN
                    ALTER TABLE dbo.Products
                    ADD DiscountPercent DECIMAL(5,2)
                    NOT NULL DEFAULT 0;
                END");

            // Добавление таблицы отзывов
            db.Database.ExecuteSqlRaw(@"
                IF OBJECT_ID('dbo.Reviews', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Reviews
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ProductId INT NOT NULL,
                        CustomerName NVARCHAR(MAX) NOT NULL,
                        Comment NVARCHAR(MAX) NOT NULL,
                        Rating INT NOT NULL
                            CHECK (Rating BETWEEN 1 AND 5),
                        CreatedAt DATETIME2 NOT NULL,

                        FOREIGN KEY (ProductId)
                        REFERENCES dbo.Products(Id)
                        ON DELETE CASCADE
                    );

                    CREATE INDEX IX_Reviews_ProductId
                    ON dbo.Reviews(ProductId);
                END");

            // Добавление начальных товаров
            if (!db.Categories.Any())
            {
                var phones = new Category
                {
                    Name = "Смартфоны"
                };

                var laptops = new Category
                {
                    Name = "Ноутбуки"
                };

                var audio = new Category
                {
                    Name = "Наушники"
                };

                db.Categories.AddRange(
                    phones, laptops, audio);

                db.Products.AddRange(

                    new Product
                    {
                        Name = "iPhone 15",
                        Price = 90000,
                        StockQuantity = 10,
                        Category = phones,
                        Description = "Флагман Apple",
                        ImagePath = "pack://application:,,,/Images/iphone_15.jpg"
                    },

                    new Product
                    {
                        Name = "Samsung S24",
                        Price = 80000,
                        StockQuantity = 8,
                        Category = phones,
                        Description = "Флагман Samsung",
                        ImagePath = "pack://application:,,,/Images/samsung_s24.jpg"
                    },

                    new Product
                    {
                        Name = "Xiaomi 14",
                        Price = 50000,
                        StockQuantity = 15,
                        Category = phones,
                        Description = "Флагман Xiaomi",
                        ImagePath = "pack://application:,,,/Images/xiaomi_14.jpg"
                    },

                    new Product
                    {
                        Name = "Pixel 8",
                        Price = 65000,
                        StockQuantity = 5,
                        Category = phones,
                        Description = "Google Pixel",
                        ImagePath = "pack://application:,,,/Images/pixel_8.jpg"
                    },

                    new Product
                    {
                        Name = "MacBook Air M3",
                        Price = 120000,
                        StockQuantity = 7,
                        Category = laptops,
                        Description = "Ноутбук Apple",
                        ImagePath = "pack://application:,,,/Images/macbook_air_m3.jpg"
                    },

                    new Product
                    {
                        Name = "Lenovo IdeaPad",
                        Price = 55000,
                        StockQuantity = 12,
                        Category = laptops,
                        Description = "Рабочий ноутбук",
                        ImagePath = "pack://application:,,,/Images/lenovo_ideapad.jpg"
                    },

                    new Product
                    {
                        Name = "ASUS ROG",
                        Price = 150000,
                        StockQuantity = 3,
                        Category = laptops,
                        Description = "Игровой ноутбук",
                        ImagePath = "pack://application:,,,/Images/asus_rog.jpg"
                    },

                    new Product
                    {
                        Name = "HP Pavilion",
                        Price = 60000,
                        StockQuantity = 9,
                        Category = laptops,
                        Description = "Офисный ноутбук",
                        ImagePath = "pack://application:,,,/Images/hp_pavilion.jpg"
                    },

                    new Product
                    {
                        Name = "AirPods Pro",
                        Price = 25000,
                        StockQuantity = 20,
                        Category = audio,
                        Description = "Беспроводные наушники",
                        ImagePath = "pack://application:,,,/Images/airpods_pro.jpg"
                    },

                    new Product
                    {
                        Name = "Sony WH-1000XM5",
                        Price = 35000,
                        StockQuantity = 6,
                        Category = audio,
                        Description = "Накладные наушники",
                        ImagePath = "pack://application:,,,/Images/sony_wh_1000xm5.jpg"
                    },

                    new Product
                    {
                        Name = "JBL Tune",
                        Price = 5000,
                        StockQuantity = 30,
                        Category = audio,
                        Description = "Бюджетные наушники",
                        ImagePath = "pack://application:,,,/Images/jbl_tune.jpg"
                    },

                    new Product
                    {
                        Name = "Bose QC45",
                        Price = 30000,
                        StockQuantity = 4,
                        Category = audio,
                        Description = "Шумоподавление",
                        ImagePath = "pack://application:,,,/Images/bose_qc45.jpg"
                    }
                );

                db.SaveChanges();
            }

            // Загрузка категорий
            var categories = db.Categories.ToList();

            categories.Insert(0, new Category
            {
                Id = 0,
                Name = "Все категории"
            });

            CategoryFilter.ItemsSource = categories;

            CategoryFilter.SelectedIndex = 0;

            _isInitialized = true;

            UpdateCatalog();
        }

        // Расчёт скидок и рейтингов
        public static void LoadProductInfo(
            List<Product> products)
        {
            string sql = @"
                SELECT p.Id,
                       p.Price,
                       p.DiscountPercent,

                       ROUND(
                           p.Price *
                           (1 - p.DiscountPercent / 100.0),
                           2
                       ) AS FinalPrice,

                       COALESCE(
                           AVG(CAST(r.Rating AS FLOAT)), 0
                       ) AS AverageRating

                FROM Products p

                LEFT JOIN Reviews r
                    ON p.Id = r.ProductId

                GROUP BY p.Id,
                         p.Price,
                         p.DiscountPercent";

            var table = SqlHelper.Query(sql);

            foreach (DataRow row in table.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);

                var product = products
                    .FirstOrDefault(p => p.Id == id);

                if (product == null)
                    continue;

                product.Price =
                    Convert.ToDecimal(row["Price"]);

                product.DiscountPercent =
                    Convert.ToDecimal(row["DiscountPercent"]);

                product.FinalPrice =
                    Convert.ToDecimal(row["FinalPrice"]);

                product.AverageRating =
                    Convert.ToDouble(row["AverageRating"]);
            }
        }

        // Обновление каталога
        private void UpdateCatalog()
        {
            if (!_isInitialized)
                return;

            using var db = new AppDbContext();

            var query = db.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .AsQueryable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(search));
            }

            // Фильтрация категорий
            if (CategoryFilter.SelectedItem is Category category
                && category.Id != 0)
            {
                query = query.Where(p =>
                    p.CategoryId == category.Id);
            }

            // Фильтрация скидок
            if (DiscountFilter.IsChecked == true)
            {
                query = query.Where(p =>
                    p.DiscountPercent > 0);
            }

            var products = query.ToList();

            LoadProductInfo(products);

            // Сортировка
            switch (SortBox.SelectedIndex)
            {
                case 1:
                    products = products
                        .OrderBy(p => p.FinalPrice)
                        .ToList();
                    break;

                case 2:
                    products = products
                        .OrderByDescending(p => p.FinalPrice)
                        .ToList();
                    break;

                case 3:
                    products = products
                        .OrderByDescending(p => p.AverageRating)
                        .ToList();
                    break;
            }

            ProductsList.ItemsSource = products;
        }

        private void SearchBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            UpdateCatalog();
        }

        private void CategoryFilter_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            UpdateCatalog();
        }

        private void SortBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            UpdateCatalog();
        }

        private void DiscountFilter_Changed(
            object sender, RoutedEventArgs e)
        {
            UpdateCatalog();
        }

        // Просмотр товара
        private void Details_Click(
            object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Product product)
            {
                new DetailsWindow(product).ShowDialog();

                UpdateCatalog();
            }
        }

        // Просмотр отзывов
        private void Reviews_Click(
            object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Product product)
            {
                new ReviewWindow(product).ShowDialog();

                UpdateCatalog();
            }
        }

        // Добавление в корзину
        private void AddToCart_Click(
            object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not Product product)
                return;

            if (Cart.Any(p => p.Id == product.Id))
            {
                MessageBox.Show("Товар уже в корзине!");
                return;
            }

            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Товара нет в наличии!");
                return;
            }

            Cart.Add(product);

            MessageBox.Show("Товар добавлен в корзину!");
        }

        // Открытие корзины
        private void OpenCart_Click(
            object sender, RoutedEventArgs e)
        {
            new CartWindow().ShowDialog();

            UpdateCatalog();
        }

        // Открытие администратора
        private void OpenAdmin_Click(
            object sender, RoutedEventArgs e)
        {
            new AdminWindow().ShowDialog();

            UpdateCatalog();
        }
    }
}