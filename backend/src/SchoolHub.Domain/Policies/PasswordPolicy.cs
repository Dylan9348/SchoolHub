namespace SchoolHub.Domain.Policies;

public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int MaxLength = 100;

    public static bool HasUppercase(string value) => value.Any(char.IsUpper);

    public static bool HasLowercase(string value) => value.Any(char.IsLower);

    public static bool HasDigit(string value) => value.Any(char.IsDigit);
}
