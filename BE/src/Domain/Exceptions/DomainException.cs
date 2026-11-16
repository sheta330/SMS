namespace SMS.Domain.Exceptions;
using System.Collections.Generic;

public class DomainException : Exception
{
    public string Code { get; }
    public IDictionary<string, string>? Details { get; }
    public DomainException(string code, string message, IDictionary<string, string>? details = null) : base(message)
    {
        Code = code;
        Details = details;
    }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string code, string message, IDictionary<string, string>? details = null) : base(code, message, details) { }
}

public class ForbiddenException : DomainException
{
    public ForbiddenException(string code, string message, IDictionary<string, string>? details = null) : base(code, message, details) { }
}

public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string code, string message, IDictionary<string, string>? details = null) : base(code, message, details) { }
}

public class BadRequestException : DomainException
{
    public BadRequestException(string code, string message, IDictionary<string, string>? details = null) : base(code, message, details) { }
}

public class ConflictException : DomainException
{
    public ConflictException(string code, string message, IDictionary<string, string>? details = null) : base(code, message, details) { }
}


