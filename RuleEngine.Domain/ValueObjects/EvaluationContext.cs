namespace RuleEngine.Domain.ValueObjects
{
    public sealed class EvaluationContext
    {
        private readonly IReadOnlyDictionary<string, object> _data;

        public EvaluationContext(IReadOnlyDictionary<string, object> data)
            => _data = data ?? throw new ArgumentNullException(nameof(data));

        public bool TryGetValue(FieldPath path, out object? value)
        {
            if (_data.TryGetValue(path.ToString(), out value))
                return true;

            return TryTraverse(path.Segments, out value);
        }

        private bool TryTraverse(string[] segments, out object? value)
        {
            value = null;
            IReadOnlyDictionary<string, object>? current = _data;

            for (int i = 0; i < segments.Length; i++)
            {
                if (current is null || !current.TryGetValue(segments[i], out var next))
                    return false;

                if (i == segments.Length - 1)
                {
                    value = next;
                    return true;
                }

                current = next as IReadOnlyDictionary<string, object>;
            }

            return false;
        }

        public static EvaluationContext FromFlat(IReadOnlyDictionary<string, object> flat)
            => new(flat);
    }
}
