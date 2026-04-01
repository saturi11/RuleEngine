namespace RuleEngine.Domain.Entities;

public sealed class RuleAction
{
    public string Type { get; }
    public object Value { get; }

    public RuleAction(string type, object value)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Action type cannot be empty.");
        Type = type;
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }
}