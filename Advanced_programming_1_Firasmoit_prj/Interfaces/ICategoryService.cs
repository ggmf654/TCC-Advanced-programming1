using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface ICategoryService
{
    IEnumerable<Category> GetAll();
    Category Get(Guid id);
    void Add(string name, string description);
    void Update(Guid id, string name, string description);
    void Delete(Guid id);
}

