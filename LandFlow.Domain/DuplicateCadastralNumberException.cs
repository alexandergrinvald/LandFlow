namespace LandFlow.Domain;

public sealed class DuplicateCadastralNumberException : InvalidOperationException
{
    public DuplicateCadastralNumberException(string message)
        : base(message)
    {
    }
}
