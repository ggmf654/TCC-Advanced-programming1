using Advanced_programming_1_Firasmoit_prj.Exceptions;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;
using Advanced_programming_1_Firasmoit_prj.Utilities;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public class OrderService : IOrderService
{
    private readonly string _filePath;
    private readonly IProductService _productService;

    public OrderService(string filePath, IProductService productService)
    {
        InputValidator.EnsureTxtFileName(Path.GetFileName(filePath));
        _filePath = filePath;
        _productService = productService;
        FileStorageHelper.EnsureFile(_filePath);
    }

    public Order CreateOrder(string customerName, Cart cart)
    {
        InputValidator.EnsureValidName(customerName);
        if (!cart.Items.Any())
        {
            throw new InvalidOperationException("Cart is empty.");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = GenerateInvoiceNumber(),
            CustomerName = customerName.Trim(),
            CreatedOn = DateTime.Now,
            Items = cart.Items.ToList(),
            TotalAmount = cart.ComputeTotal()
        };

        foreach (var item in order.Items)
        {
            _productService.AdjustStock(item.ProductId, -item.Quantity);
        }

        AppendOrder(order);
        cart.Clear();
        return order;
    }

    public IEnumerable<Order> GetAll() => LoadOrders();

    public IEnumerable<Order> GetOrdersByMonth(int year, int month)
    {
        return LoadOrders().Where(o => o.CreatedOn.Year == year && o.CreatedOn.Month == month);
    }

    public IEnumerable<Order> FindOrdersByCustomer(string customerName)
    {
        return LoadOrders().Where(o => o.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase));
    }

    private void AppendOrder(Order order)
    {
        FileStorageHelper.AppendLine(_filePath, FormatOrder(order));
    }

    private List<Order> LoadOrders()
    {
        return FileStorageHelper.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseOrder)
            .OrderByDescending(o => o.CreatedOn)
            .ToList();
    }

    private static string GenerateInvoiceNumber() => $"INV-{DateTime.Now:yyyyMMddHHmmss}";

    private static Order ParseOrder(string line)
    {
        var parts = line.Split('|');
        return new Order
        {
            Id = Guid.Parse(parts[0]),
            InvoiceNumber = parts[1],
            CustomerName = parts[2],
            CreatedOn = DateTime.Parse(parts[3]),
            TotalAmount = decimal.Parse(parts[4]),
            Items = ParseItems(parts[5]).ToList()
        };
    }

    private static IEnumerable<OrderItem> ParseItems(string serialized)
    {
        if (string.IsNullOrWhiteSpace(serialized))
        {
            return Enumerable.Empty<OrderItem>();
        }

        return serialized.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(item =>
            {
                var tokens = item.Split(',');
                var productId = Guid.Parse(tokens[0]);
                var name = tokens.Length > 1 ? tokens[1] : string.Empty;
                var description = tokens.Length > 2 ? tokens[2] : string.Empty;
                var quantityIndex = tokens.Length > 3 ? 3 : 2;
                var priceIndex = tokens.Length > 4 ? 4 : 3;
                var quantity = int.Parse(tokens[quantityIndex]);
                var price = decimal.Parse(tokens[priceIndex]);
                var imagePath = tokens.Length > 5 ? tokens[5] : string.Empty;
                return new OrderItem(productId, name, description, quantity, price, imagePath);
            });
    }

    private static string FormatOrder(Order order)
    {
        var items = string.Join(';', order.Items.Select(i => $"{i.ProductId},{i.ProductName},{i.ProductDescription},{i.Quantity},{i.UnitPrice},{i.ImagePath}"));
        return $"{order.Id}|{order.InvoiceNumber}|{order.CustomerName}|{order.CreatedOn:o}|{order.TotalAmount}|{items}";
    }
}

