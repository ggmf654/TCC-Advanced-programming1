using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface IOrderService
{
    Order CreateOrder(string customerName, Cart cart);
    IEnumerable<Order> GetAll();
    IEnumerable<Order> GetOrdersByMonth(int year, int month);
    IEnumerable<Order> FindOrdersByCustomer(string customerName);
}

