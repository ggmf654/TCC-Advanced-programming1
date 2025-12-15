using System.Linq;

namespace Advanced_programming_1_Firasmoit_prj.Models;

public class Cart
{
    private readonly List<OrderItem> _items = new();

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void AddItem(OrderItem item)
    {
        var existingIndex = _items.FindIndex(i => i.ProductId == item.ProductId);
        if (existingIndex >= 0)
        {
            var existing = _items[existingIndex];
            var combined = new OrderItem(existing.ProductId, existing.ProductName, existing.ProductDescription, existing.Quantity + item.Quantity, item.UnitPrice, existing.ImagePath);
            _items[existingIndex] = combined;
        }
        else
        {
            _items.Add(item);
        }
    }

    public void RemoveItem(Guid productId)
    {
        _items.RemoveAll(i => i.ProductId == productId);
    }

    public void Clear() => _items.Clear();

    public decimal ComputeTotal() => _items.Sum(i => i.LineTotal);

    public int GetQuantity(Guid productId) => _items.Where(i => i.ProductId == productId).Sum(i => i.Quantity);
}

