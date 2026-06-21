namespace ProductManagement.Core.Interfaces;

using ProductManagement.Core.Models;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product> GetByIdAsync(int id);
    Task<List<Product>> GetByCategoryAsync(string category);
    Task<List<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task SaveAsync();
}

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(int id);
    Task<List<Product>> GetProductsByCategoryAsync(string category);
    Task<List<Product>> GetProductsByPriceAsync(decimal minPrice, decimal maxPrice);
    Task AddProductAsync(string name, decimal price, string category);
    Task UpdateProductAsync(int id, string name, decimal price, string category);
    Task DeleteProductAsync(int id);
}

public interface IAnalyticsService
{
    Task ShowProductAnalyticsAsync();
}

public interface ILogger
{
    void Info(string message);
    void Error(string message, Exception? ex = null);
    void Warning(string message);
}
