using System.Text.RegularExpressions;
using Advanced_programming_1_Firasmoit_prj.Exceptions;

namespace Advanced_programming_1_Firasmoit_prj.Utilities;

public static class InputValidator
{
    private static readonly Regex NameRegex = new("^[A-Za-z0-9\\s]{3,50}$");
    private static readonly Regex UsernameRegex = new("^[A-Za-z][A-Za-z0-9_]{3,19}$");
    private static readonly Regex InvoiceRegex = new("^[A-Z0-9\\-]{6,20}$");
    private static readonly Regex FileRegex = new("^([A-Za-z0-9_\\-]+)\\.txt$", RegexOptions.IgnoreCase);
    private static readonly Regex ImageRegex = new("\\.(jpg|jpeg|png)$", RegexOptions.IgnoreCase);

    public static void EnsureValidName(string value)
    {
        if (!NameRegex.IsMatch(value))
        {
            throw new ArgumentException("Name must be 3-50 characters (letters, digits, spaces).");
        }
    }

    public static void EnsureValidUsername(string value)
    {
        if (!UsernameRegex.IsMatch(value))
        {
            throw new ArgumentException("Username must start with a letter and contain 4-20 alphanumeric characters or underscores.");
        }
    }

    public static void EnsureValidInvoice(string value)
    {
        if (!InvoiceRegex.IsMatch(value))
        {
            throw new ArgumentException("Invoice number must be uppercase letters, digits, or '-'.");
        }
    }

    public static void EnsureTxtFileName(string fileName)
    {
        if (!FileRegex.IsMatch(fileName))
        {
            throw new ArgumentException("Only .txt storage files are permitted.");
        }
    }

    public static void EnsureValidImagePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        if (!ImageRegex.IsMatch(filePath))
        {
            throw new ArgumentException("Only .jpg, .jpeg, or .png images are allowed.");
        }
    }

    public static void EnsurePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
    }

    public static void EnsureNonNegativeStock(int stock)
    {
        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }
    }

    public static void EnsurePositivePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentException("Price must be greater than zero.");
        }
    }
}

