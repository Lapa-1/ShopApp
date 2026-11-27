using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "новый";
        public string? ShippingMethod { get; set; }
        public decimal ShippingCost { get; set; } = 0;
        public string? PaymentMethod { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal TaxAmount { get; set; } = 0;

        // Для отображения
        public string? UserName { get; set; }

        // Навигационные
        public User? User { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}