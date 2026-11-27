using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;

namespace ShopApp.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            p.product_id AS ProductId,
            p.name AS Name,
            p.description AS Description,
            p.price AS Price,
            p.discounted_price AS DiscountedPrice,
            p.weight AS Weight,
            p.guarantee AS Guarantee,
            p.category_id AS CategoryId,
            p.supplier_id AS SupplierId,
            c.category_name AS CategoryName,
            s.name AS SupplierName
        FROM products p
        LEFT JOIN product_categories c ON p.category_id = c.category_id
        LEFT JOIN suppliers s ON p.supplier_id = s.supplier_id
        ORDER BY p.product_id";
            return await conn.QueryAsync<Product>(sql);
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            p.product_id AS ProductId,
            p.name AS Name,
            p.description AS Description,
            p.price AS Price,
            p.discounted_price AS DiscountedPrice,
            p.weight AS Weight,
            p.guarantee AS Guarantee,
            p.category_id AS CategoryId,
            p.supplier_id AS SupplierId,
            c.category_name AS CategoryName,
            s.name AS SupplierName
        FROM products p
        LEFT JOIN product_categories c ON p.category_id = c.category_id
        LEFT JOIN suppliers s ON p.supplier_id = s.supplier_id
        WHERE p.product_id = @id";
            return await conn.QueryFirstOrDefaultAsync<Product>(sql, new { id });
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            SELECT p.*, 
                   c.category_name AS CategoryName, 
                   s.name AS SupplierName
            FROM products p
            LEFT JOIN product_categories c ON p.category_id = c.category_id
            LEFT JOIN suppliers s ON p.supplier_id = s.supplier_id
            WHERE p.category_id = @categoryId
            ORDER BY p.product_id";
            return await conn.QueryAsync<Product>(sql, new { categoryId });
        }

        public async Task<int> CreateProductAsync(Product product)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            INSERT INTO products (name, description, price, discounted_price, weight, guarantee, category_id, supplier_id)
            VALUES (@Name, @Description, @Price, @DiscountedPrice, @Weight, @Guarantee, @CategoryId, @SupplierId)
            RETURNING product_id";
            return await conn.ExecuteScalarAsync<int>(sql, product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            UPDATE products 
            SET name = @Name,
                description = @Description,
                price = @Price,
                discounted_price = @DiscountedPrice,
                weight = @Weight,
                guarantee = @Guarantee,
                category_id = @CategoryId,
                supplier_id = @SupplierId
            WHERE product_id = @ProductId";
            await conn.ExecuteAsync(sql, product);
        }

        public async Task DeleteProductAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM products WHERE product_id = @id", new { id });
        }

        public async Task<IEnumerable<ProductCategory>> GetAllCategoriesAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = "SELECT category_id AS CategoryId, category_name AS CategoryName FROM product_categories ORDER BY category_name";
            return await conn.QueryAsync<ProductCategory>(sql);
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.QueryAsync<Supplier>("SELECT supplier_id, name FROM suppliers ORDER BY name");
        }

        public async Task<Stock?> GetStockByProductIdAsync(int productId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Stock>("SELECT * FROM stock WHERE product_id = @productId", new { productId });
        }

        public async Task UpdateStockAsync(Stock stock)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            INSERT INTO stock (product_id, quantity, last_updated) 
            VALUES (@ProductId, @Quantity, CURRENT_DATE)
            ON CONFLICT (product_id) 
            DO UPDATE SET quantity = @Quantity, last_updated = CURRENT_DATE";
            await conn.ExecuteAsync(sql, stock);
        }
        public async Task<ProductCategory?> GetCategoryByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = "SELECT category_id, category_name, description FROM product_categories WHERE category_id = @id";
            return await conn.QueryFirstOrDefaultAsync<ProductCategory>(sql, new { id });
        }
    }
}
