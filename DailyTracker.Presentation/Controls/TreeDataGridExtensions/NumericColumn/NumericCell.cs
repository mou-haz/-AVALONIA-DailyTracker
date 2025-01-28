using System.Reactive.Subjects;
using Avalonia.Data;

namespace DailyTracker.Controls;

public class NumericCell(
    string propertyPath,
    string? displayFormat,
    bool isReadOnly = false,
    bool allowNullInput = false)
    : TypedCell<double?>(propertyPath, displayFormat, isReadOnly, allowNullInput), IDisposable
{
    private readonly IDisposable? _subscription;

    public NumericCell(double? value)
        : this(null, null, true, false)
    {
        ValueImpl = value;
    }

    public NumericCell(
        ISubject<BindingValue<double?>> binding,
        bool isReadOnly,
        bool allowNullInput,
        string displayFormat)
        : this(null, displayFormat, isReadOnly, allowNullInput)
    {
        _subscription = binding.Subscribe(x =>
        {
            if (x.HasValue)
                ValueImpl = x.Value;
        });
    }

    public void Dispose()
    {
        _subscription?.Dispose();
        GC.SuppressFinalize(this);
    }
}