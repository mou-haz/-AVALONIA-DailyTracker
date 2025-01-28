using System.Reactive.Subjects;
using Avalonia.Controls.Models;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Data;

namespace DailyTracker.Controls;

public sealed class DateTimeCell(
    string propertyPath,
    string? displayFormat,
    string? nullText = null,
    bool isReadOnly = false,
    bool allowNullInput = false)
    : TypedCell<DateTime?>(propertyPath, displayFormat, isReadOnly, allowNullInput), IDisposable
{
    private readonly IDisposable? _subscription;

    public string? NullText { get; } = nullText;

    public DateTimeCell(DateTime? value, string? nullText)
        : this(null, null, nullText, true, false)
    {
        ValueImpl = value;
    }

    public DateTimeCell(
        ISubject<BindingValue<DateTime?>> binding,
        string? nullText,
        bool isReadOnly,
        bool allowNullInput,
        string displayFormat)
        : this(null, displayFormat, nullText, isReadOnly, allowNullInput)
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

/*
public class DateTimeCell : NotifyingBase, ICell, IDisposable
{
    private readonly ISubject<BindingValue<DateTime?>>? _binding;
    private readonly IDisposable? _subscription;
    private DateTime? _value;
    public string? DisplayFormat { get; }
    public string? NullText { get; }

    public DateTimeCell(DateTime? value)
    {
        _value = value;
        IsReadOnly = true;
    }

    public DateTimeCell(
        ISubject<BindingValue<DateTime?>> binding,
        bool isReadOnly,
        bool allowNullInput,
        string? displayFormat,
        string? nullText)
    {
        _binding = binding;
        IsReadOnly = isReadOnly;
        AllowNullInput = allowNullInput;
        DisplayFormat = displayFormat;
        NullText = nullText;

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

    public DateTime? Value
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
}*/