using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product Get(Guid id);
    void Add(Guid categoryId, string name, string description, int stock, decimal price, string imagePath);
    void Update(Guid id, Guid categoryId, string name, string description, int stock, decimal price, string imagePath);
    void Delete(Guid id);
    void AdjustStock(Guid productId, int quantityChange);
}

