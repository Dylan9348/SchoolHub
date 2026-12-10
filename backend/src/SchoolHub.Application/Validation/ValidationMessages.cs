
namespace SchoolHub.Application.Validation;

public static class ValidationMessages
{
    public const string MaxLength = "{PropertyName} cannot be longer than {MaxLength}.";
    public const string MinLength = "{PropertyName} must be at least {MinLength} characters.";
    public const string Required = "{PropertyName} is required.";
    public const string Trimmed = "{PropertyName} mustn't start or end with whitespace.";
    public const string EmailFormat = "Invalid email address.";
}
