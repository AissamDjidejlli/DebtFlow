
namespace DebtFlow.Shared.Results;

public class NonGenericResult
{
    public bool IsSuccess { get; }

    public Error? Error { get; }

    private NonGenericResult(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static NonGenericResult Success()
    {
        return new NonGenericResult(true, null);
    }

    public static NonGenericResult Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new NonGenericResult(false, error);
    }
}
