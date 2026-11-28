using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using System.Windows;

namespace ShopApp
{
    public partial class ReviewWindow : Window
    {
        private readonly Product _product;

        public ReviewWindow(Product product)
        {
            InitializeComponent();

            _product = product;

            TxtProductName.Text = product.Name;

            LoadReviews();
        }

        // Загрузка отзывов
        private void LoadReviews()
        {
            try
            {
                using var db = new AppDbContext();

                ReviewsList.ItemsSource = db.Reviews
                    .Where(r => r.ProductId == _product.Id)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();

                // Расчёт среднего рейтинга
                string sql = @"
                    SELECT COALESCE(
                        AVG(CAST(Rating AS FLOAT)), 0
                    ) AS AverageRating

                    FROM Reviews

                    WHERE ProductId = @id";

                var table = SqlHelper.Query(
                    sql,
                    new SqlParameter("@id", _product.Id));

                double rating = Convert.ToDouble(
                    table.Rows[0]["AverageRating"]);

                _product.AverageRating = rating;

                TxtAverageRating.Text =
                    $"★ Средний рейтинг: {rating:F1} / 5";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Добавление отзыва
        private void AddReview_Click(
            object sender, RoutedEventArgs e)
        {
            // Проверка полей
            if (string.IsNullOrWhiteSpace(TxtCustomer.Text) ||
                string.IsNullOrWhiteSpace(TxtComment.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            // Проверка оценки
            if (RatingBox.SelectedIndex < 0 ||
                RatingBox.SelectedIndex > 4)
            {
                MessageBox.Show("Выберите оценку.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (!db.Products.Any(
                    p => p.Id == _product.Id))
                {
                    MessageBox.Show("Товар не найден.");
                    return;
                }

                // Создание отзыва
                var review = new Review
                {
                    ProductId = _product.Id,

                    CustomerName =
                        TxtCustomer.Text.Trim(),

                    Comment =
                        TxtComment.Text.Trim(),

                    Rating =
                        RatingBox.SelectedIndex + 1,

                    CreatedAt = DateTime.Now
                };

                // Сохранение отзыва
                db.Reviews.Add(review);

                db.SaveChanges();

                TxtComment.Clear();

                RatingBox.SelectedIndex = 4;

                LoadReviews();

                MessageBox.Show("Отзыв добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}