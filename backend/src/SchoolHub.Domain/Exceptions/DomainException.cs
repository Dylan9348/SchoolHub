
using SchoolHub.Domain.Errors;

namespace SchoolHub.Domain.Exceptions;

public class DomainException(DomainError error) : Exception(error.Message);
