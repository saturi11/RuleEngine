namespace RuleEngine.Domain.Entities;

public sealed class Rule
{
    public Guid Id { get; }
    public string Name { get; }
    public RuleCondition Condition { get; }
    public RuleAction Action { get; }
    public DateTimeOffset CreatedAt { get; }

    public Rule(Guid id, string name, RuleCondition condition, RuleAction action)
    {
        Id = id == Guid.Empty ? throw new ArgumentException("Id cannot be empty.") : id;
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.") : name;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Action = action ?? throw new ArgumentNullException(nameof(action));
        CreatedAt = DateTimeOffset.UtcNow;
    }
}