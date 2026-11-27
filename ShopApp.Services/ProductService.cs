using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;


namespace ShopApp.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepo;

        public ProductService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync() => await _productRepo.GetAllProductsAsync();
        public async Task<Product?> GetProductByIdAsync(int id) => await _productRepo.GetProductByIdAsync(id);
        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId) => await _productRepo.GetProductsByCategoryAsync(categoryId);
        public async Task<int> CreateProductAsync(Product product) => await _productRepo.CreateProductAsync(product);
        public async Task UpdateProductAsync(Product product) => await _productRepo.UpdateProductAsync(product);
        public async Task DeleteProductAsync(int id) => await _productRepo.DeleteProductAsync(id);
        public async Task<IEnumerable<ProductCategory>> GetAllCategoriesAsync()
     => await _productRepo.GetAllCategoriesAsync();
        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync() => await _productRepo.GetAllSuppliersAsync();
        public async Task<Stock?> GetStockByProductIdAsync(int productId) => await _productRepo.GetStockByProductIdAsync(productId);
        public async Task UpdateStockAsync(Stock stock) => await _productRepo.UpdateStockAsync(stock);
        public async Task<ProductCategory?> GetCategoryByIdAsync(int id)
    => await _productRepo.GetCategoryByIdAsync(id);

    }
}