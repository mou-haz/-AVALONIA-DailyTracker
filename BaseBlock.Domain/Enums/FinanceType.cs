namespace DailyTracker.Base.Domain.Enums;

public sealed class FinanceType : SmartEnum<FinanceType>
{
    public static readonly FinanceType Income = new("دخل", 0);
    public static readonly FinanceType Expense = new("مدفوعات", 1);
    public static readonly FinanceType Transfer = new("( شحن شخصي) تحويل أرصدة بدون مدفوعات فعلية", 2);

    public FinanceType(string name, int value) : base(name, value)
    {
    }
}