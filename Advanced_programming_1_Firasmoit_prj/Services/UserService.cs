using Advanced_programming_1_Firasmoit_prj.Exceptions;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;
using Advanced_programming_1_Firasmoit_prj.Utilities;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public class UserService : IAuthenticationService
{
    private readonly string _filePath;

    public UserService(string filePath)
    {
        ValidateFile(filePath);
        _filePath = filePath;
        FileStorageHelper.EnsureFile(_filePath);
    }

    public void EnsureDefaultAdmin()
    {
        var users = LoadUsers();
        if (users.Any(u => u.Role == UserRole.Admin))
        {
            return;
        }

        var defaultUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = HashingUtility.ComputeSha256("admin123"),
            Role = UserRole.Admin
        };

        users.Add(defaultUser);
        SaveUsers(users);
    }

    public User Login(string username, string password)
    {
        InputValidator.EnsureValidUsername(username);
        var passwordHash = HashingUtility.ComputeSha256(password);
        var user = LoadUsers().FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user is null || user.PasswordHash != passwordHash)
        {
            throw new InvalidCredentialsException("Invalid username or password.");
        }

        return user;
    }

    public void CreateUser(string username, string password, UserRole role)
    {
        InputValidator.EnsureValidUsername(username);
        if (password.Length < 6)
        {
            throw new ArgumentException("Password must have at least 6 characters.");
        }

        var users = LoadUsers();
        if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException("Username already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = HashingUtility.ComputeSha256(password),
            Role = role
        };

        users.Add(user);
        SaveUsers(users);
    }

    public IEnumerable<User> GetAllUsers() => LoadUsers();

    public void DeleteUser(Guid id)
    {
        var users = LoadUsers();
        var removed = users.RemoveAll(u => u.Id == id);
        if (removed == 0)
        {
            throw new EntityNotFoundException("User not found.");
        }

        if (!users.Any(u => u.Role == UserRole.Admin))
        {
            throw new InvalidOperationException("At least one admin is required.");
        }

        SaveUsers(users);
    }

    private static void ValidateFile(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        InputValidator.EnsureTxtFileName(fileName);
    }

    private List<User> LoadUsers()
    {
        return FileStorageHelper.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseUser)
            .ToList();
    }

    private void SaveUsers(IEnumerable<User> users)
    {
        var lines = users.Select(FormatUser);
        FileStorageHelper.WriteAllLines(_filePath, lines);
    }

    private static User ParseUser(string line)
    {
        var parts = line.Split('|');
        return new User
        {
            Id = Guid.Parse(parts[0]),
            Username = parts[1],
            PasswordHash = parts[2],
            Role = Enum.Parse<UserRole>(parts[3])
        };
    }

    private static string FormatUser(User user) => $"{user.Id}|{user.Username}|{user.PasswordHash}|{user.Role}";
}

