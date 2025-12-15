using System.Security.Cryptography;
using System.Text;

namespace Advanced_programming_1_Firasmoit_prj.Utilities;

public static class HashingUtility
{
    public static string ComputeSha256(string raw)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        var builder = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }
}

