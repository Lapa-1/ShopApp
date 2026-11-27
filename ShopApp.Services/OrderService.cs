using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;


namespace ShopApp.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepo;

        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
            => await _orderRepo.GetAllOrdersAsync();

        public async Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
            => await _orderRepo.GetOrdersByUserAsync(userId);

        public async Task<Order?> GetOrderByIdAsync(int id)
            => await _orderRepo.GetOrderByIdAsync(id);

        public async Task<int> CreateOrderAsync(Order order)
            => await _orderRepo.CreateOrderAsync(order);

        public async Task UpdateOrderAsync(Order order)
            => await _orderRepo.UpdateOrderAsync(order);

        public async Task DeleteOrderAsync(int id)
            => await _orderRepo.DeleteOrderAsync(id);

        public async Task<IEnumerable<OrderItem>> GetOrderItemsAsync(int orderId)
            => await _orderRepo.GetOrderItemsAsync(orderId);

        public async Task AddOrderItemAsync(OrderItem item)
            => await _orderRepo.AddOrderItemAsync(item);

        public async Task UpdateOrderItemAsync(OrderItem item)
            => await _orderRepo.UpdateOrderItemAsync(item);

        public async Task RemoveOrderItemAsync(int itemId)
            => await _orderRepo.RemoveOrderItemAsync(itemId);

        public async Task<IEnumerable<Product>> GetAvailableProductsAsync()
            => await _orderRepo.GetAvailableProductsAsync();

        public decimal CalculateTotal(IEnumerable<OrderItem> items, decimal shippingCost = 0, decimal discount = 0)
        {
            decimal total = 0;
            foreach (var item in items)
            {
                total += (item.UnitPrice * item.Quantity) - item.Discount;
            }
            total += shippingCost - discount;
            return total > 0 ? total : 0;
        }
    }
}