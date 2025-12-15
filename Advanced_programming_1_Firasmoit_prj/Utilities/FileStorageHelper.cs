using Advanced_programming_1_Firasmoit_prj.Exceptions;

namespace Advanced_programming_1_Firasmoit_prj.Utilities;

public static class FileStorageHelper
{
    private static readonly object FileLock = new();

    public static void EnsureFile(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(path))
        {
            using var _ = File.Create(path);
        }
    }

    public static List<string> ReadAllLines(string path)
    {
        try
        {
            EnsureFile(path);
            lock (FileLock)
            {
                return File.ReadAllLines(path).ToList();
            }
        }
        catch (Exception ex)
        {
            throw new StorageException($"Failed to read file {path}", ex);
        }
    }

    public static void WriteAllLines(string path, IEnumerable<string> lines)
    {
        try
        {
            EnsureFile(path);
            lock (FileLock)
            {
                File.WriteAllLines(path, lines);
            }
        }
        catch (Exception ex)
        {
            throw new StorageException($"Failed to write file {path}", ex);
        }
    }

    public static void AppendLine(string path, string line)
    {
        try
        {
            EnsureFile(path);
            lock (FileLock)
            {
                File.AppendAllLines(path, new[] { line });
            }
        }
        catch (Exception ex)
        {
            throw new StorageException($"Failed to append file {path}", ex);
        }
    }
}

