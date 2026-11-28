using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApp
{
    // Модель категории
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    // Модель товара
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = "";
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; } = true;

        // Добавление скидки
        public decimal DiscountPercent { get; set; }

        // Конечная стоимость
        [NotMapped]
        public decimal FinalPrice { get; set; }

        // Средний рейтинг
        [NotMapped]
        public double AverageRating { get; set; }

        // Список отзывов
        public List<Review> Reviews { get; set; } = new();
    }

    // Модель заказа
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Новый";

        public List<OrderItem> Items { get; set; } = new();
    }

    // Модель позиции заказа
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // Модель отзыва
    public class Review
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string CustomerName { get; set; } = "";
        public string Comment { get; set; } = "";

        [Range(1, 5)]
        public int Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}