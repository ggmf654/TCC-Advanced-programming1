namespace Advanced_programming_1_Firasmoit_prj.Models;

public readonly struct OrderItem
{
    public OrderItem(Guid productId, string productName, string productDescription, int quantity, decimal unitPrice, string imagePath)
    {
        ProductId = productId;
        ProductName = productName;
        ProductDescription = productDescription;
        Quantity = quantity;
        UnitPrice = unitPrice;
        ImagePath = imagePath;
    }

    public Guid ProductId { get; }
    public string ProductName { get; }
    public string ProductDescription { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public string ImagePath { get; }

    public decimal LineTotal => UnitPrice * Quantity;
}

