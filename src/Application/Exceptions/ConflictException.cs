namespace Application.Exceptions;

public class ConflictException : Exception
{
    public ConflictException(string name) : base($"{name} already exists")
    {
    }
}