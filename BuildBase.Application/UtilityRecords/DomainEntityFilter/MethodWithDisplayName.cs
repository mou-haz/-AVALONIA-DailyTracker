using System.Diagnostics.CodeAnalysis;

namespace DailyTracker.Base.Application;

public sealed record MethodWithDisplayName(string DisplayName, [DisallowNull] MemberInfo Member)
{
    public override string ToString() => DisplayName;
}
