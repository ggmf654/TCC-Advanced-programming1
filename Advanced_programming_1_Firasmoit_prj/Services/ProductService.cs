using Advanced_programming_1_Firasmoit_prj.Exceptions;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;
using Advanced_programming_1_Firasmoit_prj.Utilities;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public class ProductService : IProductService
{
    private readonly string _filePath;
    private readonly ICategoryService _categoryService;

    public ProductService(string filePath, ICategoryService categoryService)
    {
        InputValidator.EnsureTxtFileName(Path.GetFileName(filePath));
        _filePath = filePath;
        _categoryService = categoryService;
        FileStorageHelper.EnsureFile(_filePath);
    }

    public IEnumerable<Product> GetAll() => LoadProducts();

    public Product Get(Guid id)
    {
        var product = LoadProducts().FirstOrDefault(p => p.Id == id);
        return product ?? throw new EntityNotFoundException("Product not found.");
    }

    public void Add(Guid categoryId, string name, string description, int stock, decimal price, string imagePath)
    {
        InputValidator.EnsureValidName(name);
        InputValidator.EnsureNonNegativeStock(stock);
        InputValidator.EnsurePositivePrice(price);
        InputValidator.EnsureValidImagePath(imagePath);
        _categoryService.Get(categoryId);

        var products = LoadProducts();
        if (products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException("Product with the same name exists.");
        }

        products.Add(new Product
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            Name = name,
            Description = description,
            QuantityInStock = stock,
            UnitPrice = price,
            ImagePath = imagePath
        });

        SaveProducts(products);
    }

    public void Update(Guid id, Guid categoryId, string name, string description, int stock, decimal price, string imagePath)
    {
        InputValidator.EnsureValidName(name);
        InputValidator.EnsureNonNegativeStock(stock);
        InputValidator.EnsurePositivePrice(price);
        InputValidator.EnsureValidImagePath(imagePath);
        _categoryService.Get(categoryId);

        var products = LoadProducts();
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            throw new EntityNotFoundException("Product not found.");
        }

        if (products.Any(p => p.Id != id && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException("Another product with the same name exists.");
        }

        product.CategoryId = categoryId;
        product.Name = name;
        product.Description = description;
        product.QuantityInStock = stock;
        product.UnitPrice = price;
        product.ImagePath = imagePath;
        SaveProducts(products);
    }

    public void Delete(Guid id)
    {
        var products = LoadProducts();
        var removed = products.RemoveAll(p => p.Id == id);
        if (removed == 0)
        {
            throw new EntityNotFoundException("Product not found.");
        }

        SaveProducts(products);
    }

    public void AdjustStock(Guid productId, int quantityChange)
    {
        var products = LoadProducts();
        var product = products.FirstOrDefault(p => p.Id == productId);
        if (product is null)
        {
            throw new EntityNotFoundException("Product not found.");
        }

        var newStock = product.QuantityInStock + quantityChange;
        if (newStock < 0)
        {
            throw new InvalidOperationException("Insufficient stock for the requested quantity.");
        }

        product.QuantityInStock = newStock;
        SaveProducts(products);
    }

    private List<Product> LoadProducts()
    {
        return FileStorageHelper.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseProduct)
            .ToList();
    }

    private void SaveProducts(IEnumerable<Product> products)
    {
        var lines = products.Select(FormatProduct);
        FileStorageHelper.WriteAllLines(_filePath, lines);
    }

    private static Product ParseProduct(string line)
    {
        var parts = line.Split('|');
        return new Product
        {
            Id = Guid.Parse(parts[0]),
            CategoryId = Guid.Parse(parts[1]),
            Name = parts[2],
            Description = parts[3],
            QuantityInStock = int.Parse(parts[4]),
            UnitPrice = decimal.Parse(parts[5]),
            ImagePath = parts.Length > 6 ? parts[6] : string.Empty
        };
    }

    private static string FormatProduct(Product product) =>
        $"{product.Id}|{product.CategoryId}|{product.Name}|{product.Description}|{product.QuantityInStock}|{product.UnitPrice}|{product.ImagePath}";
}

