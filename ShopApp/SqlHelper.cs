using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace ShopApp
{
    public static class SqlHelper
    {
        // Выполнение SQL-запроса
        public static DataTable Query(
            string sql,
            params SqlParameter[] parameters)
        {
            using var db = new AppDbContext();

            // Получение строки подключения
            string connectionString =
                db.Database.GetConnectionString()
                ?? throw new Exception(
                    "Строка подключения не найдена.");

            // Подключение к базе данных
            using var connection =
                new SqlConnection(connectionString);

            connection.Open();

            // Создание SQL-команды
            using var command =
                new SqlCommand(sql, connection);

            // Добавление параметров
            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            // Получение результата
            using var adapter =
                new SqlDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }
    }
}