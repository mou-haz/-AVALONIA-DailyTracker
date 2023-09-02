namespace DailyTracker.Persistance.DbSource;

internal static class ArdalisSmartEnumTypeUtil
{
    public static bool IsDerived(Type objectType, Type mainType)
    {
        var currentType = objectType.BaseType;

        if (currentType == null)
        {
            return false;
        }

        while (currentType != typeof(object))
        {
            if (currentType.IsGenericType && currentType.GetGenericTypeDefinition() == mainType)
                return true;

            currentType = currentType.BaseType;
        }

        return false;
    }

    public static Type GetEnumType(Type objectType, Type mainType)
    {
        return GetEnumAndValueTypes(objectType, mainType).EnumType;
    }

    public static Type GetValueType(Type objectType, Type mainType)
    {
        return GetEnumAndValueTypes(objectType, mainType).ValueType;
    }

    public static (Type EnumType, Type ValueType) GetEnumAndValueTypes(Type objectType, Type mainType)
    {
        var currentType = objectType.BaseType;

        if (currentType == null)
        {
            return (null, null);
        }

        while (currentType != typeof(object))
        {
            if (currentType.IsGenericType && currentType.GetGenericTypeDefinition() == mainType)
                return (currentType.GenericTypeArguments[0], currentType.GenericTypeArguments[1]);

            currentType = currentType.BaseType;
        }

        return (null, null);
    }

    // from ArdalisSmartEnums open source for next version, requieres .net7
    internal static void ConfigureArdalisSmartEnums(this ModelConfigurationBuilder configurationBuilder)
    {
        var modelBuilder = configurationBuilder.CreateModelBuilder(null);
        var propertyTypes = modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.ClrType.GetProperties())
            .Where(p => IsDerived(p.PropertyType, typeof(SmartEnum<,>)))
            .Select(p => p.PropertyType)
            .Distinct();

        foreach (var propertyType in propertyTypes)
        {
            var (enumType, keyType) = GetEnumAndValueTypes(propertyType, typeof(SmartEnum<,>));
            if (enumType != propertyType)
            {
                // Only enum types 'TEnum' which extend SmartEnum<TEnum, TValue> are currently supported.
                continue;
            }

            var converterType = typeof(SmartEnumConverter<,>).MakeGenericType(propertyType, keyType);

            configurationBuilder.Properties(propertyType)
                .HaveConversion(converterType);

            configurationBuilder.DefaultTypeMapping(propertyType, _ => _.HasConversion(converterType));
        }
    }
}