using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;

namespace ShopApp.Core.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            o.order_id AS OrderId,
            o.user_id AS UserId,
            o.order_date AS OrderDate,
            o.total_amount AS TotalAmount,
            o.status AS Status,
            o.shipping_method AS ShippingMethod,
            o.shipping_cost AS ShippingCost,
            o.payment_method AS PaymentMethod,
            o.discount_amount AS DiscountAmount,
            o.tax_amount AS TaxAmount,
            u.fio AS UserName
        FROM orders o
        LEFT JOIN users u ON o.user_id = u.user_id
        ORDER BY o.order_date DESC";

            var rows = await conn.QueryAsync(sql);

            var result = new List<Order>();
            foreach (var row in rows)
            {
                // ✅ Правильная обработка DateOnly
                DateTime orderDate = DateTime.Now;
                if (row.orderdate != null)
                {
                    if (row.orderdate.GetType().Name == "DateOnly")
                    {
                        DateOnly dateOnly = row.orderdate;
                        orderDate = dateOnly.ToDateTime(TimeOnly.MinValue);
                    }
                    else
                    {
                        orderDate = Convert.ToDateTime(row.orderdate);
                    }
                }

                result.Add(new Order
                {
                    OrderId = Convert.ToInt32(row.orderid),
                    UserId = row.userid != null ? Convert.ToInt32(row.userid) : 0,
                    OrderDate = orderDate,
                    TotalAmount = row.totalamount != null ? Convert.ToDecimal(row.totalamount) : 0,
                    Status = row.status?.ToString() ?? "новый",
                    ShippingMethod = row.shippingmethod?.ToString(),
                    ShippingCost = row.shippingcost != null ? Convert.ToDecimal(row.shippingcost) : 0,
                    PaymentMethod = row.paymentmethod?.ToString(),
                    DiscountAmount = row.discountamount != null ? Convert.ToDecimal(row.discountamount) : 0,
                    TaxAmount = row.taxamount != null ? Convert.ToDecimal(row.taxamount) : 0,
                    UserName = row.username?.ToString()
                });
            }

            return result;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            o.order_id AS OrderId,
            o.user_id AS UserId,
            o.order_date AS OrderDate,
            o.total_amount AS TotalAmount,
            o.status AS Status,
            o.shipping_method AS ShippingMethod,
            o.shipping_cost AS ShippingCost,
            o.payment_method AS PaymentMethod,
            o.discount_amount AS DiscountAmount,
            o.tax_amount AS TaxAmount,
            u.fio AS UserName
        FROM orders o
        LEFT JOIN users u ON o.user_id = u.user_id
        WHERE o.user_id = @userId
        ORDER BY o.order_date DESC";

            var rows = await conn.QueryAsync(sql, new { userId });

            var result = new List<Order>();
            foreach (var row in rows)
            {
                DateTime orderDate = DateTime.Now;
                if (row.orderdate != null)
                {
                    if (row.orderdate.GetType().Name == "DateOnly")
                    {
                        DateOnly dateOnly = row.orderdate;
                        orderDate = dateOnly.ToDateTime(TimeOnly.MinValue);
                    }
                    else
                    {
                        orderDate = Convert.ToDateTime(row.orderdate);
                    }
                }

                result.Add(new Order
                {
                    OrderId = Convert.ToInt32(row.orderid),
                    UserId = row.userid != null ? Convert.ToInt32(row.userid) : 0,
                    OrderDate = orderDate,
                    TotalAmount = row.totalamount != null ? Convert.ToDecimal(row.totalamount) : 0,
                    Status = row.status?.ToString() ?? "новый",
                    ShippingMethod = row.shippingmethod?.ToString(),
                    ShippingCost = row.shippingcost != null ? Convert.ToDecimal(row.shippingcost) : 0,
                    PaymentMethod = row.paymentmethod?.ToString(),
                    DiscountAmount = row.discountamount != null ? Convert.ToDecimal(row.discountamount) : 0,
                    TaxAmount = row.taxamount != null ? Convert.ToDecimal(row.taxamount) : 0,
                    UserName = row.username?.ToString()
                });
            }

            return result;
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            o.order_id AS OrderId,
            o.user_id AS UserId,
            o.order_date AS OrderDate,
            o.total_amount AS TotalAmount,
            o.status AS Status,
            o.shipping_method AS ShippingMethod,
            o.shipping_cost AS ShippingCost,
            o.payment_method AS PaymentMethod,
            o.discount_amount AS DiscountAmount,
            o.tax_amount AS TaxAmount,
            u.fio AS UserName
        FROM orders o
        LEFT JOIN users u ON o.user_id = u.user_id
        WHERE o.order_id = @id";

            var row = await conn.QueryFirstOrDefaultAsync(sql, new { id });

            if (row == null) return null;

            DateTime orderDate = DateTime.Now;
            if (row.orderdate != null)
            {
                if (row.orderdate.GetType().Name == "DateOnly")
                {
                    DateOnly dateOnly = row.orderdate;
                    orderDate = dateOnly.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    orderDate = Convert.ToDateTime(row.orderdate);
                }
            }

            return new Order
            {
                OrderId = Convert.ToInt32(row.orderid),
                UserId = row.userid != null ? Convert.ToInt32(row.userid) : 0,
                OrderDate = orderDate,
                TotalAmount = row.totalamount != null ? Convert.ToDecimal(row.totalamount) : 0,
                Status = row.status?.ToString() ?? "новый",
                ShippingMethod = row.shippingmethod?.ToString(),
                ShippingCost = row.shippingcost != null ? Convert.ToDecimal(row.shippingcost) : 0,
                PaymentMethod = row.paymentmethod?.ToString(),
                DiscountAmount = row.discountamount != null ? Convert.ToDecimal(row.discountamount) : 0,
                TaxAmount = row.taxamount != null ? Convert.ToDecimal(row.taxamount) : 0,
                UserName = row.username?.ToString()
            };
        }

        public async Task<int> CreateOrderAsync(Order order)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                INSERT INTO orders (user_id, order_date, total_amount, status, shipping_method, shipping_cost, payment_method, discount_amount, tax_amount)
                VALUES (@UserId, @OrderDate, @TotalAmount, @Status, @ShippingMethod, @ShippingCost, @PaymentMethod, @DiscountAmount, @TaxAmount)
                RETURNING order_id";

            return await conn.ExecuteScalarAsync<int>(sql, order);
        }

        public async Task UpdateOrderAsync(Order order)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                UPDATE orders 
                SET user_id = @UserId,
                    order_date = @OrderDate,
                    total_amount = @TotalAmount,
                    status = @Status,
                    shipping_method = @ShippingMethod,
                    shipping_cost = @ShippingCost,
                    payment_method = @PaymentMethod,
                    discount_amount = @DiscountAmount,
                    tax_amount = @TaxAmount
                WHERE order_id = @OrderId";

            await conn.ExecuteAsync(sql, order);
        }

        public async Task DeleteOrderAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM orders WHERE order_id = @id", new { id });
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsAsync(int orderId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    oi.item_id AS ItemId,
                    oi.order_id AS OrderId,
                    oi.product_id AS ProductId,
                    oi.quantity AS Quantity,
                    oi.unit_price AS UnitPrice,
                    oi.discount AS Discount,
                    p.name AS ProductName
                FROM order_items oi
                LEFT JOIN products p ON oi.product_id = p.product_id
                WHERE oi.order_id = @orderId";

            return await conn.QueryAsync<OrderItem>(sql, new { orderId });
        }

        public async Task AddOrderItemAsync(OrderItem item)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                INSERT INTO order_items (order_id, product_id, quantity, unit_price, discount)
                VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @Discount)";

            await conn.ExecuteAsync(sql, item);
        }

        public async Task UpdateOrderItemAsync(OrderItem item)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                UPDATE order_items 
                SET quantity = @Quantity,
                    unit_price = @UnitPrice,
                    discount = @Discount
                WHERE item_id = @ItemId";

            await conn.ExecuteAsync(sql, item);
        }

        public async Task RemoveOrderItemAsync(int itemId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM order_items WHERE item_id = @itemId", new { itemId });
        }

        public async Task<IEnumerable<Product>> GetAvailableProductsAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    p.product_id AS ProductId,
                    p.name AS Name,
                    p.price AS Price,
                    p.category_id AS CategoryId,
                    c.category_name AS CategoryName
                FROM products p
                LEFT JOIN product_categories c ON p.category_id = c.category_id
                ORDER BY p.name";

            return await conn.QueryAsync<Product>(sql);
        }
    }
}