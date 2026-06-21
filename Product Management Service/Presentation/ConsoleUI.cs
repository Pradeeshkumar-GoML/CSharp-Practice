using ProductManagement.Core.Interfaces;

namespace ProductManagement.Presentation;

public class ConsoleUI
{
    private readonly IProductService _productService;
    private readonly IAnalyticsService _analyticsService;
    private readonly ILogger _logger;

    public ConsoleUI(IProductService productService, IAnalyticsService analyticsService, ILogger logger)
    {
        _productService = productService;
        _analyticsService = analyticsService;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        Console.Clear();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("   PRODUCT MANAGEMENT SYSTEM");
        Console.WriteLine(new string('=', 70));

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. View All Products");
            Console.WriteLine("2. Add New Product");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Search by Category");
            Console.WriteLine("6. Search by Price Range");
            Console.WriteLine("7. View Analytics");
            Console.WriteLine("8. Exit");
            Console.Write("\nSelect option: ");

            var choice = Console.ReadLine() ?? "";

            try
            {
                switch (choice)
                {
                    case "1": await ViewAllProducts(); break;
                    case "2": await AddProduct(); break;
                    case "3": await UpdateProduct(); break;
                    case "4": await DeleteProduct(); break;
                    case "5": await SearchByCategory(); break;
                    case "6": await SearchByPrice(); break;
                    case "7": await ViewAnalytics(); break;
                    case "8": running = false; break;
                    default: Console.WriteLine("Invalid option"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                _logger.Error(ex.Message, ex);
            }

            if (running)
            {
                Console.Write("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        Console.WriteLine("\nThank you for using Product Management System!");
    }

    private async Task ViewAllProducts()
    {
        Console.Clear();
        var products = await _productService.GetAllProductsAsync();

        if (products.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }

        Console.WriteLine(new string('=', 100));
        Console.WriteLine($"{"ID",-5} {"Name",-25} {"Price",-12} {"Category",-20} {"Created",-25}");
        Console.WriteLine(new string('=', 100));

        foreach (var p in products)
        {
            Console.WriteLine($"{p.Id,-5} {p.Name,-25} ${p.Price,-11:F2} {p.Category,-20} {p.CreatedAt:yyyy-MM-dd HH:mm:ss,-25}");
        }
    }

    private async Task AddProduct()
    {
        Console.Clear();
        Console.Write("Enter product name: ");
        var name = Console.ReadLine() ?? "";
        
        Console.Write("Enter price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter category: ");
        var category = Console.ReadLine() ?? "";

        await _productService.AddProductAsync(name, price, category);
        Console.WriteLine("Product added successfully!");
    }

    private async Task UpdateProduct()
    {
        Console.Clear();
        Console.Write("Enter product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var product = await _productService.GetProductByIdAsync(id);
        Console.WriteLine($"Current: {product.Name} - ${product.Price} ({product.Category})");

        Console.Write("New name (Enter to skip): ");
        var newName = Console.ReadLine();
        var nameToUpdate = string.IsNullOrWhiteSpace(newName) ? product.Name : newName;

        Console.Write("New price (Enter to skip): ");
        var priceInput = Console.ReadLine();
        var priceToUpdate = string.IsNullOrWhiteSpace(priceInput) ? product.Price : decimal.Parse(priceInput);

        Console.Write("New category (Enter to skip): ");
        var categoryInput = Console.ReadLine();
        var categoryToUpdate = string.IsNullOrWhiteSpace(categoryInput) ? product.Category : categoryInput;

        await _productService.UpdateProductAsync(id, nameToUpdate, priceToUpdate, categoryToUpdate);
        Console.WriteLine("Product updated!");
    }

    private async Task DeleteProduct()
    {
        Console.Clear();
        Console.Write("Enter product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var product = await _productService.GetProductByIdAsync(id);
        Console.Write($"Delete {product.Name}? (yes/no): ");
        if (Console.ReadLine()?.ToLower() == "yes")
        {
            await _productService.DeleteProductAsync(id);
            Console.WriteLine("Deleted!");
        }
    }

    private async Task SearchByCategory()
    {
        Console.Clear();
        Console.Write("Enter category: ");
        var category = Console.ReadLine() ?? "";
        var results = await _productService.GetProductsByCategoryAsync(category);

        if (results.Count == 0)
            Console.WriteLine("No products found.");
        else
        {
            foreach (var p in results)
                Console.WriteLine($"  {p.Id}. {p.Name} - ${p.Price:F2}");
        }
    }

    private async Task SearchByPrice()
    {
        Console.Clear();
        Console.Write("Enter minimum price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal minPrice))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter maximum price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal maxPrice))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        var results = await _productService.GetProductsByPriceAsync(minPrice, maxPrice);

        if (results.Count == 0)
            Console.WriteLine("No products found.");
        else
        {
            foreach (var p in results)
                Console.WriteLine($"  {p.Id}. {p.Name} - ${p.Price:F2} ({p.Category})");
        }
    }

    private async Task ViewAnalytics()
    {
        Console.Clear();
        await _analyticsService.ShowProductAnalyticsAsync();
    }
}
