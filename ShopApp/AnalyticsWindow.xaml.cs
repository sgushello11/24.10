using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Windows;

namespace ShopApp
{
    public partial class AnalyticsWindow : Window
    {
        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("ru-RU");

        public AnalyticsWindow()
        {
            InitializeComponent();

            // Установка периода
            DateFrom.SelectedDate =
                DateTime.Today.AddMonths(-1);

            DateTo.SelectedDate =
                DateTime.Today;

            LoadAnalytics();
        }

        // Выполнение SQL-запроса
        private DataTable ExecuteQuery(string sql)
        {
            return SqlHelper.Query(
                sql,

                new SqlParameter("@from", SqlDbType.Date)
                {
                    Value = DateFrom.SelectedDate.Value
                },

                new SqlParameter("@to", SqlDbType.Date)
                {
                    Value = DateTo.SelectedDate.Value
                });
        }

        // Загрузка аналитики
        private void LoadAnalytics()
        {
            // Проверка периода
            if (!DateFrom.SelectedDate.HasValue ||
                !DateTo.SelectedDate.HasValue ||
                DateFrom.SelectedDate.Value >
                DateTo.SelectedDate.Value)
            {
                MessageBox.Show("Выберите правильный период.");
                return;
            }

            try
            {
                // Общая сумма продаж
                string revenueSql = @"
                    SELECT COALESCE(SUM(TotalAmount), 0)

                    FROM Orders

                    WHERE CreatedAt >= @from

                      AND CreatedAt <
                          DATEADD(day, 1, @to)";

                decimal revenue = Convert.ToDecimal(
                    ExecuteQuery(revenueSql).Rows[0][0]);

                TxtRevenue.Text =
                    "Общая сумма продаж: " +
                    revenue.ToString("C", culture);


                // Количество заказов
                string countSql = @"
                    SELECT COUNT(*)

                    FROM Orders

                    WHERE CreatedAt >= @from

                      AND CreatedAt <
                          DATEADD(day, 1, @to)";

                int count = Convert.ToInt32(
                    ExecuteQuery(countSql).Rows[0][0]);

                TxtOrders.Text =
                    $"Количество заказов: {count}";


                // Средняя стоимость заказа
                string averageSql = @"
                    SELECT COALESCE(AVG(TotalAmount), 0)

                    FROM Orders

                    WHERE CreatedAt >= @from

                      AND CreatedAt <
                          DATEADD(day, 1, @to)";

                decimal average = Convert.ToDecimal(
                    ExecuteQuery(averageSql).Rows[0][0]);

                TxtAverage.Text =
                    "Средняя стоимость заказа: " +
                    average.ToString("C", culture);


                // Топ-5 товаров
                string topSql = @"
                    SELECT TOP 5
                           p.Name AS [Товар],

                           SUM(i.Quantity) AS [Продано],

                           SUM(i.Quantity * i.UnitPrice)
                               AS [Выручка]

                    FROM OrderItems i

                    JOIN Products p
                        ON i.ProductId = p.Id

                    JOIN Orders o
                        ON i.OrderId = o.Id

                    WHERE o.CreatedAt >= @from

                      AND o.CreatedAt <
                          DATEADD(day, 1, @to)

                    GROUP BY p.Id, p.Name

                    ORDER BY SUM(i.Quantity) DESC,
                             p.Id";

                TopProductsGrid.ItemsSource =
                    ExecuteQuery(topSql).DefaultView;


                // Товар с максимальной выручкой
                string bestProductSql = @"
                    SELECT TOP 1
                           p.Name,

                           SUM(i.Quantity * i.UnitPrice)
                               AS Revenue

                    FROM OrderItems i

                    JOIN Products p
                        ON i.ProductId = p.Id

                    JOIN Orders o
                        ON i.OrderId = o.Id

                    WHERE o.CreatedAt >= @from

                      AND o.CreatedAt <
                          DATEADD(day, 1, @to)

                    GROUP BY p.Id, p.Name

                    ORDER BY Revenue DESC, p.Id";

                var bestProduct =
                    ExecuteQuery(bestProductSql);

                if (bestProduct.Rows.Count > 0)
                {
                    string name =
                        bestProduct.Rows[0]["Name"]
                            .ToString() ?? "";

                    decimal productRevenue =
                        Convert.ToDecimal(
                            bestProduct.Rows[0]["Revenue"]);

                    TxtBestProduct.Text =
                        $"{name} — " +
                        productRevenue.ToString("C", culture);
                }
                else
                {
                    TxtBestProduct.Text = "Нет данных";
                }


                // Категория с наибольшими продажами
                string categorySql = @"
                    SELECT TOP 1
                           c.Name,

                           SUM(i.Quantity) AS Quantity

                    FROM OrderItems i

                    JOIN Products p
                        ON i.ProductId = p.Id

                    JOIN Categories c
                        ON p.CategoryId = c.Id

                    JOIN Orders o
                        ON i.OrderId = o.Id

                    WHERE o.CreatedAt >= @from

                      AND o.CreatedAt <
                          DATEADD(day, 1, @to)

                    GROUP BY c.Id, c.Name

                    ORDER BY Quantity DESC, c.Id";

                var bestCategory =
                    ExecuteQuery(categorySql);

                if (bestCategory.Rows.Count > 0)
                {
                    TxtBestCategory.Text =
                        $"{bestCategory.Rows[0]["Name"]} — " +
                        $"{bestCategory.Rows[0]["Quantity"]} шт.";
                }
                else
                {
                    TxtBestCategory.Text = "Нет данных";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки аналитики:\n" +
                    ex.Message);
            }
        }

        // Обновление аналитики
        private void Load_Click(
            object sender, RoutedEventArgs e)
        {
            LoadAnalytics();
        }
    }
}