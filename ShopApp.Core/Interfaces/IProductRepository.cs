using ShopApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<int> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<IEnumerable<ProductCategory>> GetAllCategoriesAsync();
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync();
        Task<Stock?> GetStockByProductIdAsync(int productId);
        Task UpdateStockAsync(Stock stock);
        Task<ProductCategory?> GetCategoryByIdAsync(int id);
    }
}
