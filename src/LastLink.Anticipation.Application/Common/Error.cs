namespace LastLink.Anticipation.Application.Common;

public record Error(string Code, string Message)
{
    public static Error Validation(string message) => new("VALIDATION_ERROR", message);
    public static Error NotFound(string message) => new("NOT_FOUND", message);
    public static Error Conflict(string message) => new("CONFLICT", message);
}
