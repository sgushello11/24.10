using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ShopApp
{
    public partial class OrderHistoryWindow : Window
    {
        public OrderHistoryWindow()
        {
            InitializeComponent();

            LoadOrders();
        }

        // Загрузка заказов
        private void LoadOrders()
        {
            int? orderId = null;

            // Проверка номера заказа
            if (!string.IsNullOrWhiteSpace(TxtOrderId.Text))
            {
                if (!int.TryParse(
                    TxtOrderId.Text, out int id)
                    || id <= 0)
                {
                    MessageBox.Show("Введите номер заказа.");
                    return;
                }

                orderId = id;
            }

            // Проверка периода
            if (DateFrom.SelectedDate.HasValue &&
                DateTo.SelectedDate.HasValue &&
                DateFrom.SelectedDate.Value >
                DateTo.SelectedDate.Value)
            {
                MessageBox.Show("Неверный период.");
                return;
            }

            try
            {
                // Выполнение SQL-запроса
                string sql = @"
                    SELECT o.Id AS [Номер],
                           o.CustomerName AS [Покупатель],
                           o.CreatedAt AS [Дата],
                           o.Status AS [Статус],

                           COALESCE(
                               SUM(i.Quantity * i.UnitPrice),
                               0
                           ) AS [Сумма]

                    FROM Orders o

                    LEFT JOIN OrderItems i
                        ON o.Id = i.OrderId

                    WHERE (@id IS NULL OR o.Id = @id)

                      AND (@from IS NULL OR
                           o.CreatedAt >= @from)

                      AND (@to IS NULL OR
                           o.CreatedAt <
                           DATEADD(day, 1, @to))

                    GROUP BY o.Id,
                             o.CustomerName,
                             o.CreatedAt,
                             o.Status

                    ORDER BY o.CreatedAt DESC";

                // Добавление параметров
                var table = SqlHelper.Query(
                    sql,

                    new SqlParameter("@id", SqlDbType.Int)
                    {
                        Value = (object?)orderId
                                ?? DBNull.Value
                    },

                    new SqlParameter("@from", SqlDbType.Date)
                    {
                        Value = (object?)DateFrom.SelectedDate
                                ?? DBNull.Value
                    },

                    new SqlParameter("@to", SqlDbType.Date)
                    {
                        Value = (object?)DateTo.SelectedDate
                                ?? DBNull.Value
                    });

                // Вывод заказов
                OrdersGrid.ItemsSource =
                    table.DefaultView;

                ItemsGrid.ItemsSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Поиск заказов
        private void Search_Click(
            object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        // Сброс фильтров
        private void Reset_Click(
            object sender, RoutedEventArgs e)
        {
            TxtOrderId.Clear();

            DateFrom.SelectedDate = null;

            DateTo.SelectedDate = null;

            LoadOrders();
        }

        // Вывод состава заказа
        private void OrdersGrid_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (ItemsGrid == null)
                return;

            if (OrdersGrid.SelectedItem is not DataRowView row)
            {
                ItemsGrid.ItemsSource = null;
                return;
            }

            int orderId =
                Convert.ToInt32(row["Номер"]);

            try
            {
                // Получение товаров заказа
                string sql = @"
                    SELECT p.Name AS [Товар],

                           i.Quantity AS [Количество],

                           i.UnitPrice AS [Цена],

                           i.Quantity * i.UnitPrice
                               AS [Стоимость]

                    FROM OrderItems i

                    JOIN Products p
                        ON i.ProductId = p.Id

                    WHERE i.OrderId = @id

                    ORDER BY i.Id";

                var table = SqlHelper.Query(
                    sql,
                    new SqlParameter("@id", orderId));

                ItemsGrid.ItemsSource =
                    table.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}