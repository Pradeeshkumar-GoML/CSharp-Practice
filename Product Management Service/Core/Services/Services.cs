namespace ProductManagement.Core.Services;

using ProductManagement.Core.Models;
using ProductManagement.Core.Interfaces;
using ProductManagement.Core.Exceptions;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger _logger;

    public ProductService(IProductRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    private void ValidatePrice(decimal price)
    {
        if (price <= 0)
            throw new InvalidPriceException("Price must be greater than 0");
    }

    private void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            throw new ArgumentException("Name must be at least 2 characters long");
    }

    private void ValidateCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category) || category.Length < 2)
            throw new ArgumentException("Category must be at least 2 characters long");
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        try
        {
            var products = await _repository.GetAllAsync();
            _logger.Info($"Retrieved {products.Count} products");
            return products;
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to retrieve products", ex);
            throw;
        }
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        try
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                throw new ProductNotFoundException($"Product with ID {id} not found");
            return product;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to retrieve product {id}", ex);
            throw;
        }
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(string category)
    {
        try
        {
            var products = await _repository.GetByCategoryAsync(category);
            _logger.Info($"Found {products.Count} products in category: {category}");
            return products;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to retrieve products by category: {category}", ex);
            throw;
        }
    }

    public async Task<List<Product>> GetProductsByPriceAsync(decimal minPrice, decimal maxPrice)
    {
        try
        {
            if (minPrice > maxPrice)
                throw new ArgumentException("Minimum price cannot be greater than maximum price");

            var products = await _repository.GetByPriceRangeAsync(minPrice, maxPrice);
            _logger.Info($"Found {products.Count} products in price range: ${minPrice} - ${maxPrice}");
            return products;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to retrieve products by price", ex);
            throw;
        }
    }

    public async Task AddProductAsync(string name, decimal price, string category)
    {
        try
        {
            ValidateName(name);
            ValidatePrice(price);
            ValidateCategory(category);

            var product = new Product { Name = name, Price = price, Category = category };
            await _repository.AddAsync(product);
            await _repository.SaveAsync();
            _logger.Info($"Product added: {name} (Price: ${price}, Category: {category})");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to add product: {name}", ex);
            throw;
        }
    }

    public async Task UpdateProductAsync(int id, string name, decimal price, string category)
    {
        try
        {
            ValidateName(name);
            ValidatePrice(price);
            ValidateCategory(category);

            var product = await GetProductByIdAsync(id);
            product.Name = name;
            product.Price = price;
            product.Category = category;
            product.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(product);
            await _repository.SaveAsync();
            _logger.Info($"Product updated: ID {id}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to update product {id}", ex);
            throw;
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        try
        {
            var product = await GetProductByIdAsync(id);
            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
            _logger.Info($"Product deleted: {product.Name} (ID: {id})");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to delete product {id}", ex);
            throw;
        }
    }
}

public class AnalyticsService : IAnalyticsService
{
    private readonly IProductRepository _repository;
    private readonly ILogger _logger;

    public AnalyticsService(IProductRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task ShowProductAnalyticsAsync()
    {
        try
        {
            var products = await _repository.GetAllAsync();

            if (products.Count == 0)
            {
                Console.WriteLine("\nNo products for analytics.");
                return;
            }

            Console.WriteLine("\n" + new string('=', 70));
            Console.WriteLine("PRODUCT ANALYTICS");
            Console.WriteLine(new string('=', 70));

            Console.WriteLine($"\nTotal Products: {products.Count}");
            Console.WriteLine($"Total Value: ${products.Sum(p => p.Price):F2}");
            Console.WriteLine($"Average Price: ${products.Average(p => p.Price):F2}");
            Console.WriteLine($"Most Expensive: ${products.Max(p => p.Price):F2}");
            Console.WriteLine($"Least Expensive: ${products.Min(p => p.Price):F2}");

            var byCategory = products.GroupBy(p => p.Category).OrderBy(g => g.Key).ToList();
            Console.WriteLine($"\nTotal Categories: {byCategory.Count}");

            Console.WriteLine("\nCategory Summary:");
            foreach (var category in byCategory)
            {
                var categoryProducts = category.ToList();
                var totalPrice = categoryProducts.Sum(p => p.Price);
                var avgPrice = categoryProducts.Average(p => p.Price);
                var maxPrice = categoryProducts.Max(p => p.Price);
                var minPrice = categoryProducts.Min(p => p.Price);

                Console.WriteLine($"\n  {category.Key}:");
                Console.WriteLine($"    Products: {categoryProducts.Count}");
                Console.WriteLine($"    Total: ${totalPrice:F2}");
                Console.WriteLine($"    Average: ${avgPrice:F2}");
                Console.WriteLine($"    Range: ${minPrice:F2} - ${maxPrice:F2}");
            }

            var sortedByPrice = products.OrderByDescending(p => p.Price).ToList();
            Console.WriteLine("\nTop 5 Most Expensive Products:");
            int rank = 1;
            foreach (var product in sortedByPrice.Take(5))
            {
                Console.WriteLine($"  {rank}. {product.Name} - ${product.Price:F2} ({product.Category})");
                rank++;
            }

            var cheapestByCategory = products
                .GroupBy(p => p.Category)
                .Select(g => g.OrderBy(p => p.Price).First())
                .ToList();

            Console.WriteLine("\nCheapest Product in Each Category:");
            foreach (var product in cheapestByCategory.OrderBy(p => p.Category))
            {
                Console.WriteLine($"  {product.Category}: {product.Name} - ${product.Price:F2}");
            }

            Console.WriteLine("\nPrice Distribution:");
            var under50 = products.Count(p => p.Price < 50);
            var range50to200 = products.Count(p => p.Price >= 50 && p.Price < 200);
            var range200to500 = products.Count(p => p.Price >= 200 && p.Price < 500);
            var over500 = products.Count(p => p.Price >= 500);

            Console.WriteLine($"  Under $50: {under50} products");
            Console.WriteLine($"  $50 - $199: {range50to200} products");
            Console.WriteLine($"  $200 - $499: {range200to500} products");
            Console.WriteLine($"  $500+: {over500} products");

            _logger.Info("Product analytics displayed");
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to show product analytics", ex);
            throw;
        }
    }
}
