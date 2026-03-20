namespace Generic_Crud.Entities.Common;

/// <summary>
/// Envelope estándar para todas las respuestas de la API.
/// Garantiza un formato consistente sin importar el endpoint o el resultado.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    // ── Respuestas exitosas ────────────────────────────────────────

    public static ApiResponse<T> Ok(T data, string? message = null)
        => new() { Success = true, StatusCode = 200, Data = data, Message = message ?? "Operación exitosa." };

    public static ApiResponse<T> CreatedResponse(T data, string? message = null)
        => new() { Success = true, StatusCode = 201, Data = data, Message = message ?? "Recurso creado exitosamente." };

    public static ApiResponse<T> NoContentResponse(string? message = null)
        => new() { Success = true, StatusCode = 204, Message = message ?? "Operación completada." };

    // ── Respuestas de error ────────────────────────────────────────

    public static ApiResponse<T> BadRequest(string message, List<string>? errors = null)
        => new() { Success = false, StatusCode = 400, Message = message, Errors = errors };

    public static ApiResponse<T> NotFound(string message)
        => new() { Success = false, StatusCode = 404, Message = message };

    public static ApiResponse<T> Conflict(string message)
        => new() { Success = false, StatusCode = 409, Message = message };

    public static ApiResponse<T> UnprocessableEntity(string message, List<string> errors)
        => new() { Success = false, StatusCode = 422, Message = message, Errors = errors };

    public static ApiResponse<T> InternalError(string message, List<string>? errors = null)
        => new() { Success = false, StatusCode = 500, Message = message, Errors = errors };

    // ── Factory desde OperationResult ──────────────────────────────

    public static ApiResponse<T> FromResult(OperationResult<T> result)
    {
        if (result.IsSuccess)
        {
            return result.StatusCode switch
            {
                201 => CreatedResponse(result.Data!),
                _ => Ok(result.Data!)
            };
        }

        return new ApiResponse<T>
        {
            Success = false,
            StatusCode = result.StatusCode,
            Message = result.ErrorMessage,
            Errors = result.Errors.Count > 0 ? result.Errors : null
        };
    }
}

/// <summary>
/// Envelope sin datos (para operaciones que no devuelven body como DELETE, PUT).
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse FromResult(OperationResult result)
    {
        if (result.IsSuccess)
        {
            return new ApiResponse
            {
                Success = true,
                StatusCode = result.StatusCode,
                Message = result.StatusCode == 204 ? "Operación completada." : "Operación exitosa."
            };
        }

        return new ApiResponse
        {
            Success = false,
            StatusCode = result.StatusCode,
            Message = result.ErrorMessage,
            Errors = result.Errors.Count > 0 ? result.Errors : null
        };
    }

    public new static ApiResponse BadRequest(string message, List<string>? errors = null)
        => new() { Success = false, StatusCode = 400, Message = message, Errors = errors };

    public new static ApiResponse NotFound(string message)
        => new() { Success = false, StatusCode = 404, Message = message };

    public new static ApiResponse UnprocessableEntity(string message, List<string> errors)
        => new() { Success = false, StatusCode = 422, Message = message, Errors = errors };

    public new static ApiResponse InternalError(string message, List<string>? errors = null)
        => new() { Success = false, StatusCode = 500, Message = message, Errors = errors };
}
