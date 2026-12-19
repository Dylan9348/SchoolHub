namespace SchoolHub.Domain.Errors;

public enum ErrorType
{
    TooLong,
    TooShort,
    InvalidFormat,
    InvalidCharacters,
    Required,
    AlreadyTaken,
    InvalidCredentials,
}
