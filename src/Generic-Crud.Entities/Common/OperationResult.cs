namespace Generic_Crud.Entities.Common;

public class OperationResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<string> Errors { get; private set; } = new();
    public int StatusCode { get; private set; }

    private OperationResult() { }

    public static OperationResult<T> Success(T data, int statusCode = 200)
        => new() { IsSuccess = true, Data = data, StatusCode = statusCode };

    public static OperationResult<T> Created(T data)
        => new() { IsSuccess = true, Data = data, StatusCode = 201 };

    public static OperationResult<T> Failure(string error, int statusCode = 400)
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = statusCode };

    public static OperationResult<T> ValidationFailure(List<string> errors)
        => new() { IsSuccess = false, ErrorMessage = errors.FirstOrDefault(), Errors = errors, StatusCode = 422 };

    public static OperationResult<T> NotFound(string error = "Recurso no encontrado.")
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = 404 };

    public static OperationResult<T> Conflict(string error = "Conflicto de concurrencia.")
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = 409 };
}

public class OperationResult
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<string> Errors { get; private set; } = new();
    public int StatusCode { get; private set; }

    private OperationResult() { }

    public static OperationResult Success(int statusCode = 200)
        => new() { IsSuccess = true, StatusCode = statusCode };

    public static OperationResult NoContent()
        => new() { IsSuccess = true, StatusCode = 204 };

    public static OperationResult Failure(string error, int statusCode = 400)
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = statusCode };

    public static OperationResult ValidationFailure(List<string> errors)
        => new() { IsSuccess = false, ErrorMessage = errors.FirstOrDefault(), Errors = errors, StatusCode = 422 };

    public static OperationResult NotFound(string error = "Recurso no encontrado.")
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = 404 };

    public static OperationResult Conflict(string error = "Conflicto de concurrencia.")
        => new() { IsSuccess = false, ErrorMessage = error, Errors = new List<string> { error }, StatusCode = 409 };
}
