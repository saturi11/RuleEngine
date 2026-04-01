using System.Collections.Concurrent;
using RuleEngine.Domain.Entities;
using RuleEngine.Domain.Interfaces;

namespace RuleEngine.Application.Cache;

public sealed class CompiledRuleCache : IRuleCache
{
    private readonly ConcurrentDictionary<Guid, Rule> _cache = new();
    private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();

    public bool TryGet(Guid ruleId, out Rule? rule)
    {
        var found = _cache.TryGetValue(ruleId, out var cached);
        rule = cached;
        return found;
    }

    public void Set(Rule rule)
        => _cache[rule.Id] = rule;

    public void Invalidate(Guid ruleId)
    {
        _cache.TryRemove(ruleId, out _);
        if (_locks.TryRemove(ruleId, out var sem))
            sem.Dispose();
    }

    public SemaphoreSlim GetLock(Guid ruleId)
        => _locks.GetOrAdd(ruleId, _ => new SemaphoreSlim(1, 1));

    public int Count => _cache.Count;
}