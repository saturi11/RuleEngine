namespace RuleEngine.Application.Exceptions;

public sealed class RuleParsingException : Exception
{
    public RuleParsingException(string message) : base(message) { }
    public RuleParsingException(string message, Exception inner) : base(message, inner) { }
}