using System.Globalization;

namespace DailyTracker.Base.Application;

public class DecoyMethod : MethodInfo
{
    public override ICustomAttributeProvider ReturnTypeCustomAttributes => throw new NotImplementedException();

    public override MethodAttributes Attributes => MethodAttributes.Public;

    public override RuntimeMethodHandle MethodHandle => throw new NotImplementedException();

    public override Type DeclaringType => typeof(object);

    public override string Name => throw new NotImplementedException();

    public override Type ReflectedType => typeof(object);

    public override MethodInfo GetBaseDefinition() => throw new NotImplementedException();
    public override object[] GetCustomAttributes(bool inherit) => throw new NotImplementedException();
    public override object[] GetCustomAttributes(Type attributeType, bool inherit) => throw new NotImplementedException();
    public override MethodImplAttributes GetMethodImplementationFlags() => throw new NotImplementedException();
    public override ParameterInfo[] GetParameters() => typeof(object).GetMethods().Single(_ => _.Name == nameof(object.Equals) && _.GetParameters().Length == 1).GetParameters();
    public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) => throw new NotImplementedException();
    public override bool IsDefined(Type attributeType, bool inherit) => throw new NotImplementedException();
}