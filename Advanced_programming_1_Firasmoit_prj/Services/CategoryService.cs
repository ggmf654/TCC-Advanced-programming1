using Advanced_programming_1_Firasmoit_prj.Exceptions;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;
using Advanced_programming_1_Firasmoit_prj.Utilities;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public class CategoryService : ICategoryService
{
    private readonly string _filePath;

    public CategoryService(string filePath)
    {
        ValidateFile(filePath);
        _filePath = filePath;
        FileStorageHelper.EnsureFile(_filePath);
    }

    public IEnumerable<Category> GetAll() => LoadCategories();

    public Category Get(Guid id)
    {
        var category = LoadCategories().FirstOrDefault(c => c.Id == id);
        return category ?? throw new EntityNotFoundException("Category not found.");
    }

    public void Add(string name, string description)
    {
        InputValidator.EnsureValidName(name);
        var categories = LoadCategories();
        if (categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException("Category with the same name already exists.");
        }

        categories.Add(new Category
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description
        });

        SaveCategories(categories);
    }

    public void Update(Guid id, string name, string description)
    {
        InputValidator.EnsureValidName(name);
        var categories = LoadCategories();
        var category = categories.FirstOrDefault(c => c.Id == id);
        if (category is null)
        {
            throw new EntityNotFoundException("Category not found.");
        }

        if (categories.Any(c => c.Id != id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException("Another category with the same name exists.");
        }

        category.Name = name;
        category.Description = description;
        SaveCategories(categories);
    }

    public void Delete(Guid id)
    {
        var categories = LoadCategories();
        var removed = categories.RemoveAll(c => c.Id == id);
        if (removed == 0)
        {
            throw new EntityNotFoundException("Category not found.");
        }

        SaveCategories(categories);
    }

    private static void ValidateFile(string filePath)
    {
        InputValidator.EnsureTxtFileName(Path.GetFileName(filePath));
    }

    private List<Category> LoadCategories()
    {
        return FileStorageHelper.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseCategory)
            .ToList();
    }

    private void SaveCategories(IEnumerable<Category> categories)
    {
        var lines = categories.Select(FormatCategory);
        FileStorageHelper.WriteAllLines(_filePath, lines);
    }

    private static Category ParseCategory(string line)
    {
        var parts = line.Split('|');
        return new Category
        {
            Id = Guid.Parse(parts[0]),
            Name = parts[1],
            Description = parts.Length > 2 ? parts[2] : string.Empty
        };
    }

    private static string FormatCategory(Category category) => $"{category.Id}|{category.Name}|{category.Description}";
}

