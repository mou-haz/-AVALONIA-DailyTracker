namespace DailyTracker.Base.Domain.Helpers;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class HasOneAttribute : Attribute
{
    public HasOneAttribute(string oneIdPropName)
    {
        OneIdPropName = oneIdPropName;
    }

    public string OneIdPropName { get; }
}

//[AttributeUsage(AttributeTargets.Class, AllowMultiple = true,Inherited =false)]
//public sealed class HasOneAttribute<TOne> : HasOneAttribute
//{
//    public HasOneAttribute(string oneIdPropName) : base(oneIdPropName)
//    {
//    }
//}
