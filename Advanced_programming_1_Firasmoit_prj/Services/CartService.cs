using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;
using Advanced_programming_1_Firasmoit_prj.Utilities;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public sealed class CartService : ICartService
{
    private readonly Cart _cart = new();

    public Cart GetActiveCart() => _cart;

    public void AddToCart(Product product, int quantity)
    {
        InputValidator.EnsurePositiveQuantity(quantity);
        if (quantity > product.QuantityInStock)
        {
            throw new ArgumentException("Requested quantity exceeds available stock.");
        }

        var existingQuantity = _cart.GetQuantity(product.Id);
        if (existingQuantity + quantity > product.QuantityInStock)
        {
            throw new ArgumentException("Cart quantity exceeds available stock.");
        }

        _cart.AddItem(new OrderItem(product.Id, product.Name, product.Description, quantity, product.UnitPrice, product.ImagePath));
    }

    public void RemoveFromCart(Guid productId) => _cart.RemoveItem(productId);

    public void ClearCart() => _cart.Clear();

    public decimal GetCartTotal() => _cart.ComputeTotal();
}

