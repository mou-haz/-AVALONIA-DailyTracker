using System.Reactive.Subjects;
using Avalonia.Controls.Models;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Data;

namespace DailyTracker.Controls;

public class NumericCell : NotifyingBase, ICell, IDisposable
{
    private readonly ISubject<BindingValue<double?>>? _binding;
    private readonly IDisposable? _subscription;
    private double? _value;

    public NumericCell(double? value)
    {
        _value = value;
        IsReadOnly = true;
    }

    public NumericCell(
        ISubject<BindingValue<double?>> binding,
        bool isReadOnly,
        bool allowNullInput,
        string displayFormat)
    {
        _binding = binding;
        IsReadOnly = isReadOnly;
        AllowNullInput = allowNullInput;
        DisplayFormat = displayFormat;

        _subscription = binding.Subscribe(x =>
        {
            if (x.HasValue)
                Value = x.Value;
        });
    }

    public bool CanEdit => false;
    public BeginEditGestures EditGestures => BeginEditGestures.None;
    public bool SingleTapEdit => false;
    public bool IsReadOnly { get; }
    public bool AllowNullInput { get; }
    public string? DisplayFormat { get; }

    public double? Value
    {
        get => _value;
        set
        {
            if (RaiseAndSetIfChanged(ref _value, value) && !IsReadOnly)
                _binding!.OnNext(value);
        }
    }

    object? ICell.Value => Value;

    public void Dispose()
    {
        _subscription?.Dispose();
        GC.SuppressFinalize(this);
    }
}