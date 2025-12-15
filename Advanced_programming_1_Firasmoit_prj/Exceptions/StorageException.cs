namespace Advanced_programming_1_Firasmoit_prj.Exceptions;

public class StorageException : Exception
{
    public StorageException(string message, Exception inner) : base(message, inner)
    {
    }
}

