namespace SchoolHub.Domain.Errors;

/// <summary>
/// Represents a broken domain rule. Its message is sent to the API clients
/// </summary>
public sealed record DomainError(ErrorType Type, string? Field, string Message)
{
    public static DomainError Required(string field) =>
        new(ErrorType.Required, field, $"{field} is required");

    public static DomainError TooLong(string field, object maxValue) =>
        new(ErrorType.TooLong, field, $"{field} cannot be longer than {maxValue}");

    public static DomainError TooShort(string field, object minValue) =>
        new(ErrorType.TooShort, field, $"{field} cannot be shorter than {minValue}");

    public static DomainError InvalidFormat(string field, string message) =>
        new(ErrorType.InvalidFormat, field, message);

    public static DomainError InvalidCharacters(string field, string message) =>
        new(ErrorType.InvalidCharacters, field, message);

    public static DomainError AlreadyTaken(string field) =>
        new(ErrorType.AlreadyTaken, field, $"{field} already taken.");
    
    public static DomainError InvalidCredentials() =>
        new(ErrorType.InvalidCharacters, null, "Invalid Credentials");
}
