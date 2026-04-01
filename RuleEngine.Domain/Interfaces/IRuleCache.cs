using RuleEngine.Domain.Entities;

namespace RuleEngine.Domain.Interfaces;

public interface IRuleCache
{
    bool TryGet(Guid ruleId, out Rule? rule);
    void Set(Rule rule);
    void Invalidate(Guid ruleId);
}