
using SchoolHub.Domain.Errors;

namespace SchoolHub.Domain.Exceptions;

public class BusinessRuleValidationException(DomainError error) : DomainException(error);
