using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;

namespace DailyTracker.Controls;

public class TreeDataGridDateTimeCell : TreeDataGridWrapperForCellWithPropertyPath<DateTimeCell, DateTime?>
{
    public static readonly DirectProperty<TreeDataGridDateTimeCell, string?> NullTextProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, string?>(
            nameof(NullText),
            o => o.NullText,
            (o, v) => o.NullText = v);

    public string? NullText
    {
        get;
        set => SetAndRaise(NullTextProperty, ref field, value);
    }

    protected override void LoadFromCell(DateTimeCell cell)
    {
        NullText = cell.NullText;
        base.LoadFromCell(cell);
    }
}

/*
public class TreeDataGridDateTimeCell : TreeDataGridCell
{
    public static readonly DirectProperty<TreeDataGridDateTimeCell, bool> IsReadOnlyProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, bool>(
            nameof(IsReadOnly),
            o => o.IsReadOnly,
            (o, v) => o.IsReadOnly = v);

    public static readonly DirectProperty<TreeDataGridDateTimeCell, bool> AllowNullInputProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, bool>(
            nameof(AllowNullInput),
            o => o.AllowNullInput,
            (o, v) => o.AllowNullInput = v);

    public static readonly DirectProperty<TreeDataGridDateTimeCell, DateTime?> ValueProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, DateTime?>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v);

    public static readonly DirectProperty<TreeDataGridDateTimeCell, string?> DisplayFormatProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, string?>(
            nameof(DisplayFormat),
            o => o.DisplayFormat,
            (o, v) => o.DisplayFormat = v);

    private bool _isReadOnly;
    private bool _allowNullInput;
    private DateTime? _value;

    public bool IsReadOnly
    {
        get => _isReadOnly;
        set => SetAndRaise(IsReadOnlyProperty, ref _isReadOnly, value);
    }

    public bool AllowNullInput
    {
        get => _allowNullInput;
        set => SetAndRaise(AllowNullInputProperty, ref _allowNullInput, value);
    }

    private string? _displayFormat;

    public string? DisplayFormat
    {
        get => _displayFormat;
        set => SetAndRaise(DisplayFormatProperty, ref _displayFormat, value);
    }

    private string? _nullText;

    public DateTime? Value
    {
        get => _value;
        set
        {
            if (SetAndRaise(ValueProperty, ref _value, value) && Model is DateTimeCell cell && !_modelValueChanging)
                cell.Value = value;
        }
    }

    public override void Realize(
        TreeDataGridElementFactory factory,
        ITreeDataGridSelectionInteraction? selection,
        ICell model,
        int columnIndex,
        int rowIndex)
    {
        if (model is DateTimeCell cell)
        {
            IsReadOnly = cell.IsReadOnly;
            AllowNullInput = cell.AllowNullInput;
            DisplayFormat = cell.DisplayFormat;
            NullText = cell.NullText;
            Value = cell.Value;
        }
        else
        {
            throw new InvalidOperationException("Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
        SubscribeToModelChanges();
    }

    public override void Unrealize()
    {
        UnsubscribeFromModelChanges();
        base.Unrealize();
    }

    private bool _modelValueChanging;

    protected override void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        base.OnModelPropertyChanged(sender, e);

        if (e.PropertyName is not nameof(ITextCell.Value) || Model is not DateTimeCell modelCell)
        {
            return;
        }

        try
        {
            _modelValueChanging = true;
            Value = modelCell.Value;
        }
        finally
        {
            _modelValueChanging = false;
        }
    }
}*/