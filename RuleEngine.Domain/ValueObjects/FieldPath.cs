namespace RuleEngine.Domain.ValueObjects
{
    public sealed record FieldPath
    {
        public string[] Segments { get; }

        public FieldPath(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                throw new ArgumentException("Field path cannot be empty.");
            Segments = raw.Split('.', StringSplitOptions.RemoveEmptyEntries);
        }

        public override string ToString() => string.Join('.', Segments);
    }
}
