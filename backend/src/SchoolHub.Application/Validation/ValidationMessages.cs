namespace SchoolHub.Application.Validation;

public static class ValidationMessages
{
    public const string MaxLength = "{PropertyName} cannot be longer than {MaxLength}.";
    public const string MinLength = "{PropertyName} must be at least {MinLength} characters.";
    public const string Required = "{PropertyName} is required.";
    public const string Trimmed = "{PropertyName} mustn't start or end with whitespace.";
    public const string EmailFormat = "Invalid email address.";
    public const string MissingUppercaseMessage =
        "{PropertyName} must contain an uppercase letter.";
    public const string MissingLowercaseMessage = "{PropertyName} must contain a lowercase letter.";
    public const string MissingDigitMessage = "{PropertyName} must contain a digit.";
    public const string InvalidCharactersMessageLettersNumbersAndUnderscores =
        "{PropertyName} only can contain letters, numbers and underscores.";
}
