using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface IAuthenticationService
{
    User Login(string username, string password);
    void CreateUser(string username, string password, UserRole role);
    IEnumerable<User> GetAllUsers();
    void DeleteUser(Guid id);
    void EnsureDefaultAdmin();
}

