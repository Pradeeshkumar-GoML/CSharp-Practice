using System.Text.Json;
using ProductManagement.Core.Models;
using ProductManagement.Core.Interfaces;
using ProductManagement.Core.Exceptions;

namespace ProductManagement.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private List<Product> _products;
    private readonly string _filePath;
    private readonly ILogger _logger;
    private int _nextId;

    public ProductRepository(string filePath, ILogger logger)
    {
        _filePath = filePath;
        _logger = logger;
        _products = new List<Product>();
        _nextId = 1;
        Load();
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
                if (_products.Count > 0)
                    _nextId = _products.Max(p => p.Id) + 1;
                _logger.Info($"Loaded {_products.Count} products");
            }
            else
            {
                _products = InitializeDefaultProducts();
                _logger.Info("Initialized with default products");
            }
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to load products", ex);
            _products = InitializeDefaultProducts();
        }
    }

    private List<Product> InitializeDefaultProducts()
    {
        return new List<Product>
        {
            new() { Id = 1, Name = "Laptop Pro", Price = 1299.99m, Category = "Electronics" },
            new() { Id = 2, Name = "Smartphone X", Price = 899.99m, Category = "Electronics" },
            new() { Id = 3, Name = "Wireless Headphones", Price = 199.99m, Category = "Electronics" },
            new() { Id = 4, Name = "Tablet", Price = 449.99m, Category = "Electronics" },
            new() { Id = 5, Name = "4K Monitor", Price = 399.99m, Category = "Electronics" },
            new() { Id = 6, Name = "Cotton T-Shirt", Price = 24.99m, Category = "Clothing" },
            new() { Id = 7, Name = "Denim Jeans", Price = 59.99m, Category = "Clothing" },
            new() { Id = 8, Name = "Leather Jacket", Price = 149.99m, Category = "Clothing" },
            new() { Id = 9, Name = "Running Shoes", Price = 99.99m, Category = "Clothing" },
            new() { Id = 10, Name = "C# Programming Book", Price = 49.99m, Category = "Books" },
            new() { Id = 11, Name = "Clean Code", Price = 54.99m, Category = "Books" },
            new() { Id = 12, Name = ".NET Developer Guide", Price = 44.99m, Category = "Books" },
            new() { Id = 13, Name = "Design Patterns", Price = 59.99m, Category = "Books" },
            new() { Id = 14, Name = "Espresso Coffee Maker", Price = 129.99m, Category = "Home" },
            new() { Id = 15, Name = "LED Desk Lamp", Price = 39.99m, Category = "Home" }
        };
    }

    public Task<List<Product>> GetAllAsync() => Task.FromResult(new List<Product>(_products));

    public Task<Product> GetByIdAsync(int id) => Task.FromResult(_products.FirstOrDefault(p => p.Id == id)!);

    public Task<List<Product>> GetByCategoryAsync(string category) =>
        Task.FromResult(_products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList());

    public Task<List<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice) =>
        Task.FromResult(_products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList());

    public Task AddAsync(Product product)
    {
        if (_products.Any(p => p.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateProductException($"Product '{product.Name}' already exists");

        product.Id = _nextId++;
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null)
            throw new ProductNotFoundException($"Product {product.Id} not found");

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Category = product.Category;
        existing.UpdatedAt = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ProductNotFoundException($"Product {id} not found");
        _products.Remove(product);
        return Task.CompletedTask;
    }

    public async Task SaveAsync()
    {
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_products, options);
            await File.WriteAllTextAsync(_filePath, json);
            _logger.Info($"Saved {_products.Count} products to {_filePath}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to save products to {_filePath}", ex);
            throw;
        }
    }
}
