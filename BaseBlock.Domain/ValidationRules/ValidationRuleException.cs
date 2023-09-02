namespace DailyTracker.Base.Domain.ValidationRules;

/// <summary>
/// Domain exception on invalid business rule.
/// </summary>
public class ValidationRuleException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationRuleException"/> class.
    /// </summary>
    /// <param name="brokenRule">Rule, that had broken the validation.</param>
    public ValidationRuleException(IValidationRule brokenRule)
        : base(brokenRule.Message)
    {
        BrokenRule = brokenRule;
        Details = brokenRule.Message;
    }

    /// <summary>
    /// Rule, that had broken the validation.
    /// </summary>
    public IValidationRule BrokenRule { get; }

    /// <summary>
    /// Stores broken rule message.
    /// </summary>
    public string Details { get; }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"{BrokenRule.GetType().FullName}: {BrokenRule.Message}";
    }
}