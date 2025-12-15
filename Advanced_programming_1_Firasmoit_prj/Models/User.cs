namespace Advanced_programming_1_Firasmoit_prj.Models;

public enum UserRole
{
    Admin,
    Clerk
}

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}

