using System;

namespace NeTracker.Data;

public class RepositoryException : Exception
{
    public RepositoryException(string message) : base(message) { }
}

public sealed class NotFoundException : RepositoryException
{
    public NotFoundException(string message) : base(message) { }
}

public sealed class ConflictException : RepositoryException
{
    public ConflictException(string message) : base(message) { }
}

public sealed class ValidationException : RepositoryException
{
    public ValidationException(string message) : base(message) { }
}
