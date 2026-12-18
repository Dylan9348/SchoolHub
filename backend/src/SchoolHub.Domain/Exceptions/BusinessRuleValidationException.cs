
using SchoolHub.Domain.Errors;

namespace SchoolHub.Domain.Exceptions;

/// <summary>
/// Thrown when a validation rule is broken.
/// </summary>
public class BusinessRuleValidationException(DomainError error) : DomainException(error);
