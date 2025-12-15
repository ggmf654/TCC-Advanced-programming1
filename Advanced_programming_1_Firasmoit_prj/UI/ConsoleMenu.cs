using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.UI;

public class ConsoleMenu : IConsoleMenu
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IReportService _reportService;

    private User? _currentUser;

    public ConsoleMenu(
        IAuthenticationService authenticationService,
        ICategoryService categoryService,
        IProductService productService,
        ICartService cartService,
        IOrderService orderService,
        IReportService reportService)
    {
        _authenticationService = authenticationService;
        _categoryService = categoryService;
        _productService = productService;
        _cartService = cartService;
        _orderService = orderService;
        _reportService = reportService;
    }

    public void Run()
    {
        _authenticationService.EnsureDefaultAdmin();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Warehouse Management System ===");
            _currentUser = Authenticate();
            if (_currentUser is null)
            {
                continue;
            }

            var exit = false;
            while (!exit)
            {
                exit = _currentUser.Role == UserRole.Admin ? ShowAdminMenu() : ShowClerkMenu();
            }
        }
    }

    private User? Authenticate()
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            Console.Write("Username: ");
            var username = Console.ReadLine() ?? string.Empty;
            Console.Write("Password: ");
            var password = ReadPassword();

            try
            {
                return _authenticationService.Login(username, password);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        Console.WriteLine("Too many failed attempts. Press any key to retry.");
        Console.ReadKey();
        return null;
    }

    private bool ShowAdminMenu()
    {
        Console.WriteLine($"\nWelcome {_currentUser!.Username} (Admin)");
        Console.WriteLine("1. Manage Users");
        Console.WriteLine("2. Manage Categories");
        Console.WriteLine("3. Manage Products");
        Console.WriteLine("4. POS / Shopping Cart");
        Console.WriteLine("5. Reports");
        Console.WriteLine("6. Logout");
        Console.WriteLine("7. Exit");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                Execute(ManageUsers);
                break;
            case "2":
                Execute(ManageCategories);
                break;
            case "3":
                Execute(ManageProducts);
                break;
            case "4":
                Execute(PosMenu);
                break;
            case "5":
                Execute(ReportsMenu);
                break;
            case "6":
                return true;
            case "7":
                Environment.Exit(0);
                break;
        }

        return false;
    }

    private bool ShowClerkMenu()
    {
        Console.WriteLine($"\nWelcome {_currentUser!.Username} (Clerk)");
        Console.WriteLine("1. POS / Shopping Cart");
        Console.WriteLine("2. Reports");
        Console.WriteLine("3. Logout");
        Console.WriteLine("4. Exit");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                Execute(PosMenu);
                break;
            case "2":
                Execute(ReportsMenu);
                break;
            case "3":
                return true;
            case "4":
                Environment.Exit(0);
                break;
        }

        return false;
    }

    private bool Execute(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        return false;
    }

    private void ManageUsers()
    {
        Console.WriteLine("\n--- User Management ---");
        Console.WriteLine("1. List Users");
        Console.WriteLine("2. Add User");
        Console.WriteLine("3. Delete User");
        Console.WriteLine("4. Back");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                foreach (var user in _authenticationService.GetAllUsers())
                {
                    Console.WriteLine($"{user.Id} | {user.Username} | {user.Role}");
                }

                break;
            case "2":
                Console.Write("Username: ");
                var username = Console.ReadLine() ?? string.Empty;
                Console.Write("Password: ");
                var password = ReadPassword();
                Console.Write("Role (Admin/Clerk): ");
                var roleInput = Console.ReadLine() ?? "Clerk";
                var role = Enum.TryParse<UserRole>(roleInput, true, out var parsedRole) ? parsedRole : UserRole.Clerk;
                _authenticationService.CreateUser(username, password, role);
                Console.WriteLine("User created.");
                break;
            case "3":
                Console.Write("Enter User Id: ");
                if (Guid.TryParse(Console.ReadLine(), out var userId))
                {
                    _authenticationService.DeleteUser(userId);
                    Console.WriteLine("User deleted.");
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }

                break;
        }
    }

    private void ManageCategories()
    {
        Console.WriteLine("\n--- Category Management ---");
        Console.WriteLine("1. List Categories");
        Console.WriteLine("2. Add Category");
        Console.WriteLine("3. Update Category");
        Console.WriteLine("4. Delete Category");
        Console.WriteLine("5. Back");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                foreach (var category in _categoryService.GetAll())
                {
                    Console.WriteLine($"{category.Id} | {category.Name} | {category.Description}");
                }

                break;
            case "2":
                Console.Write("Name: ");
                var name = Console.ReadLine() ?? string.Empty;
                Console.Write("Description: ");
                var description = Console.ReadLine() ?? string.Empty;
                _categoryService.Add(name, description);
                Console.WriteLine("Category added.");
                break;
            case "3":
                Console.Write("Category Id: ");
                if (Guid.TryParse(Console.ReadLine(), out var categoryId))
                {
                    Console.Write("New Name: ");
                    var newName = Console.ReadLine() ?? string.Empty;
                    Console.Write("New Description: ");
                    var newDescription = Console.ReadLine() ?? string.Empty;
                    _categoryService.Update(categoryId, newName, newDescription);
                    Console.WriteLine("Category updated.");
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }

                break;
            case "4":
                Console.Write("Category Id: ");
                if (Guid.TryParse(Console.ReadLine(), out var deleteId))
                {
                    _categoryService.Delete(deleteId);
                    Console.WriteLine("Category deleted.");
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }

                break;
        }
    }

    private void ManageProducts()
    {
        Console.WriteLine("\n--- Product Management ---");
        Console.WriteLine("1. List Products");
        Console.WriteLine("2. Add Product");
        Console.WriteLine("3. Update Product");
        Console.WriteLine("4. Delete Product");
        Console.WriteLine("5. Back");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                foreach (var product in _productService.GetAll())
                {
                    Console.WriteLine($"{product.Id} | {product.Name} | Stock: {product.QuantityInStock} | Price: {product.UnitPrice:C}");
                }

                break;
            case "2":
                Console.Write("Category Id: ");
                var categoryIdInput = Console.ReadLine();
                Console.Write("Name: ");
                var name = Console.ReadLine() ?? string.Empty;
                Console.Write("Description: ");
                var description = Console.ReadLine() ?? string.Empty;
                Console.Write("Stock: ");
                var stockInput = Console.ReadLine();
                Console.Write("Unit Price: ");
                var priceInput = Console.ReadLine();
                if (Guid.TryParse(categoryIdInput, out var categoryId) &&
                    int.TryParse(stockInput, out var stock) &&
                    decimal.TryParse(priceInput, out var price))
                {
                    _productService.Add(categoryId, name, description, stock, price, string.Empty);
                    Console.WriteLine("Product added.");
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }

                break;
            case "3":
                Console.Write("Product Id: ");
                var productIdInput = Console.ReadLine();
                Console.Write("Category Id: ");
                var productCategoryInput = Console.ReadLine();
                Console.Write("Name: ");
                var newName = Console.ReadLine() ?? string.Empty;
                Console.Write("Description: ");
                var newDescription = Console.ReadLine() ?? string.Empty;
                Console.Write("Stock: ");
                var newStockInput = Console.ReadLine();
                Console.Write("Unit Price: ");
                var newPriceInput = Console.ReadLine();
                if (Guid.TryParse(productIdInput, out var productId) &&
                    Guid.TryParse(productCategoryInput, out var newCategoryId) &&
                    int.TryParse(newStockInput, out var newStock) &&
                    decimal.TryParse(newPriceInput, out var newPrice))
                {
                    _productService.Update(productId, newCategoryId, newName, newDescription, newStock, newPrice, string.Empty);
                    Console.WriteLine("Product updated.");
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }

                break;
            case "4":
                Console.Write("Product Id: ");
                if (Guid.TryParse(Console.ReadLine(), out var deleteId))
                {
                    _productService.Delete(deleteId);
                    Console.WriteLine("Product deleted.");
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }

                break;
        }
    }

    private void PosMenu()
    {
        var exit = false;
        while (!exit)
        {
            Console.WriteLine("\n--- POS / Cart ---");
            Console.WriteLine("1. View Cart");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Remove Product");
            Console.WriteLine("4. Checkout");
            Console.WriteLine("5. Back");
            Console.Write("Choose option: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    DisplayCart();
                    break;
                case "2":
                    AddProductToCart();
                    break;
                case "3":
                    RemoveProductFromCart();
                    break;
                case "4":
                    Checkout();
                    break;
                case "5":
                    exit = true;
                    break;
            }
        }
    }

    private void DisplayCart()
    {
        var cart = _cartService.GetActiveCart();
        if (!cart.Items.Any())
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        foreach (var item in cart.Items)
        {
            Console.WriteLine($"{item.ProductName} | Qty: {item.Quantity} | Total: {item.LineTotal:C}");
        }

        Console.WriteLine($"Cart Total: {_cartService.GetCartTotal():C}");
    }

    private void AddProductToCart()
    {
        Console.Write("Product Id: ");
        var productIdInput = Console.ReadLine();
        Console.Write("Quantity: ");
        var quantityInput = Console.ReadLine();
        if (Guid.TryParse(productIdInput, out var productId) && int.TryParse(quantityInput, out var qty))
        {
            var product = _productService.Get(productId);
            _cartService.AddToCart(product, qty);
            Console.WriteLine("Product added to cart.");
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    private void RemoveProductFromCart()
    {
        Console.Write("Product Id: ");
        if (Guid.TryParse(Console.ReadLine(), out var productId))
        {
            _cartService.RemoveFromCart(productId);
            Console.WriteLine("Removed.");
        }
        else
        {
            Console.WriteLine("Invalid id.");
        }
    }

    private void Checkout()
    {
        Console.Write("Customer Name: ");
        var customerName = Console.ReadLine() ?? string.Empty;
        var cart = _cartService.GetActiveCart();
        if (!cart.Items.Any())
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        var order = _orderService.CreateOrder(customerName, cart);
        var invoice = _reportService.BuildInvoice(order);
        Console.WriteLine(invoice);
    }

    private void ReportsMenu()
    {
        Console.WriteLine("\n--- Reports ---");
        Console.WriteLine("1. Monthly Sales Report");
        Console.WriteLine("2. Search invoices by customer");
        Console.WriteLine("3. Back");
        Console.Write("Choose option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                Console.Write("Year (yyyy): ");
                var yearInput = Console.ReadLine();
                Console.Write("Month (1-12): ");
                var monthInput = Console.ReadLine();
                if (int.TryParse(yearInput, out var year) && int.TryParse(monthInput, out var month))
                {
                    Console.WriteLine(_reportService.BuildMonthlyReport(year, month));
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }

                break;
            case "2":
                Console.Write("Customer name: ");
                var customer = Console.ReadLine() ?? string.Empty;
                Console.WriteLine(_reportService.BuildCustomerInvoices(customer));
                break;
        }
    }

    private static string ReadPassword()
    {
        var password = string.Empty;
        ConsoleKey key;
        do
        {
            var keyInfo = Console.ReadKey(true);
            key = keyInfo.Key;
            if (key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                password += keyInfo.KeyChar;
                Console.Write("*");
            }
        } while (key != ConsoleKey.Enter);

        Console.WriteLine();
        return password;
    }
}

