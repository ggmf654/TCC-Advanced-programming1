using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface ICartService
{
    Cart GetActiveCart();
    void AddToCart(Product product, int quantity);
    void RemoveFromCart(Guid productId);
    void ClearCart();
    decimal GetCartTotal();
}

