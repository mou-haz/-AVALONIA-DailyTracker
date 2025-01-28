using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using Avalonia.Data;

namespace DailyTracker.Controls;

public class TreeDataGridWrapperForCellWithPropertyPath<TCell,TValue> : TreeDataGridWrapperForCellWithPropertyPath 
    where TCell : TypedCell<TValue>
{
    public static readonly DirectProperty<TreeDataGridWrapperForCellWithPropertyPath<TCell,TValue>, TValue?> ValueProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridWrapperForCellWithPropertyPath<TCell,TValue>, TValue?>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v);

    public TValue? Value
    {
        get;
        set
        {
            if (SetAndRaise(ValueProperty, ref field, value) && Model is TCell cell && !_modelValueChanging)
                cell.ValueImpl = value;
        }
    }

    public override void Realize(
        TreeDataGridElementFactory factory,
        ITreeDataGridSelectionInteraction? selection,
        ICell model,
        int columnIndex,
        int rowIndex)
    {
        if (model is TCell cell)
        {
            LoadFromCell(cell);
        }
        else
        {
            throw new InvalidOperationException("Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
        SubscribeToModelChanges();
    }

    protected virtual void LoadFromCell(TCell cell)
    {
        IsReadOnly = cell.IsReadOnly;
        AllowNullInput = cell.AllowNullInput;
        DisplayFormat = cell.DisplayFormat;

        if (string.IsNullOrWhiteSpace(cell.PropertyPath))
        {
            Value = cell.ValueImpl;
        }
        else
        {
            PropertyPath = cell.PropertyPath;
            UpdateValueBinding();
        }
    }

    protected override BindingExpressionBase BindToValue(Binding binding) => this.Bind(
        ValueProperty,
        binding);

    private bool _modelValueChanging;

    protected override void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        base.OnModelPropertyChanged(sender, e);

        if (e.PropertyName is not nameof(ICell.Value) || Model is not TCell modelCell)
        {
            return;
        }

        try
        {
            _modelValueChanging = true;
            Value = modelCell.ValueImpl;
        }
        finally
        {
            _modelValueChanging = false;
        }
    }
}

public abstract class TreeDataGridWrapperForCellWithPropertyPath : TreeDataGridCell
{
    ~TreeDataGridWrapperForCellWithPropertyPath()
    {
        _valueBinding?.Dispose();
    }

    public static readonly DirectProperty<TreeDataGridWrapperForCellWithPropertyPath, bool> IsReadOnlyProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridWrapperForCellWithPropertyPath, bool>(
            nameof(IsReadOnly),
            o => o.IsReadOnly,
            (o, v) => o.IsReadOnly = v);

    public static readonly DirectProperty<TreeDataGridWrapperForCellWithPropertyPath, bool> AllowNullInputProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridWrapperForCellWithPropertyPath, bool>(
            nameof(AllowNullInput),
            o => o.AllowNullInput,
            (o, v) => o.AllowNullInput = v);

    public static readonly DirectProperty<TreeDataGridWrapperForCellWithPropertyPath, string?> DisplayFormatProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridWrapperForCellWithPropertyPath, string?>(
            nameof(DisplayFormat),
            o => o.DisplayFormat,
            (o, v) => o.DisplayFormat = v);

    public bool IsReadOnly
    {
        get;
        set => SetAndRaise(IsReadOnlyProperty, ref field, value);
    }

    public bool AllowNullInput
    {
        get;
        set => SetAndRaise(AllowNullInputProperty, ref field, value);
    }

    public string? DisplayFormat
    {
        get;
        set => SetAndRaise(DisplayFormatProperty, ref field, value);
    }

    protected string? PropertyPath { get; set; }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        _valueBinding?.Dispose();

        if (!string.IsNullOrEmpty(PropertyPath))
        {
            UpdateValueBinding();
        }
    }

    protected IDisposable? _valueBinding;

    protected void UpdateValueBinding()
    {
        BindingMode mode = IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay;

        var binding = new Binding
        {
            Source = DataContext,
            Path = PropertyPath,
            Mode = mode,
        };

        _valueBinding = BindToValue(binding);
    }

    protected abstract BindingExpressionBase BindToValue(Binding binding);

    public override void Unrealize()
    {
        UnsubscribeFromModelChanges();
        base.Unrealize();
    }
}