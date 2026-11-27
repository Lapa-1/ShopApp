using ShopApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<int> CreateOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(int id);
        Task<IEnumerable<OrderItem>> GetOrderItemsAsync(int orderId);
        Task AddOrderItemAsync(OrderItem item);
        Task UpdateOrderItemAsync(OrderItem item);
        Task RemoveOrderItemAsync(int itemId);
        Task<IEnumerable<Product>> GetAvailableProductsAsync();
    }
}
