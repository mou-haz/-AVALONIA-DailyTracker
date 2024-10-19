using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;

namespace DailyTracker.Controls;

public class TreeDataGridNumericCell : TreeDataGridCell
{
    public static readonly DirectProperty<TreeDataGridNumericCell, bool> IsReadOnlyProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridNumericCell, bool>(
            nameof(IsReadOnly),
            o => o.IsReadOnly,
            (o, v) => o.IsReadOnly = v);

    public static readonly DirectProperty<TreeDataGridNumericCell, bool> AllowNullInputProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridNumericCell, bool>(
            nameof(AllowNullInput),
            o => o.AllowNullInput,
            (o, v) => o.AllowNullInput = v);

    public static readonly DirectProperty<TreeDataGridNumericCell, string> DisplayFormatProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridNumericCell, string>(
            nameof(DisplayFormat),
            o => o.DisplayFormat,
            (o, v) => o.DisplayFormat = v);

    public static readonly DirectProperty<TreeDataGridNumericCell, double?> ValueProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridNumericCell, double?>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v);

    private bool _isReadOnly;
    private bool _allowNullInput;
    private string _displayFormat;
    private double? _value;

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

    public string DisplayFormat
    {
        get => _displayFormat;
        set => SetAndRaise(DisplayFormatProperty, ref _displayFormat, value);
    }

    public double? Value
    {
        get => _value;
        set
        {
            if (SetAndRaise(ValueProperty, ref _value, value) && Model is NumericCell cell)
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
        if (model is NumericCell cell)
        {
            IsReadOnly = cell.IsReadOnly;
            AllowNullInput = cell.AllowNullInput;
            DisplayFormat = cell.DisplayFormat;
            Value = cell.Value;
        }
        else
        {
            throw new InvalidOperationException("Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
    }
}