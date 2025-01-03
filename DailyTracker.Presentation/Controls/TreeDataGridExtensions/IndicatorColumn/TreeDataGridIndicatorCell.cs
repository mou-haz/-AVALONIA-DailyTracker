using System.ComponentModel.DataAnnotations;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using DailyTracker.Base.Application.BaseModels;
using DailyTracker.Base.Domain.Entities.BaseEntity;

namespace DailyTracker.Controls;

public class TreeDataGridIndicatorCell : TreeDataGridCell
{
    public static readonly DirectProperty<TreeDataGridIndicatorCell, BaseModel?> ValueProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridIndicatorCell, BaseModel?>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v);

    private BaseModel? _value;

    public BaseModel? Value
    {
        get => _value;
        set
        {
            if (SetAndRaise(ValueProperty, ref _value, value) && Model is IndicatorCell cell)
                cell.Value = value;
        }
    }
    
    private int _index;
    public int Index
    {
        get => _index;
        set => SetAndRaise(IndexProperty, ref _index, value);
    }

    public static readonly DirectProperty<TreeDataGridIndicatorCell, int> IndexProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridIndicatorCell, int>(
            nameof(Value),
            o => o.Index,
            (o, v) => o.Index = v);

    public override void Realize(
        TreeDataGridElementFactory factory,
        ITreeDataGridSelectionInteraction? selection,
        ICell model,
        int columnIndex,
        int rowIndex)
    {
        if (model is IndicatorCell cell)
        {
            Value = cell.Value;
            Index = rowIndex + 1;
        }
        else
        {
            throw new InvalidOperationException("Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
    }

    public static FuncValueConverter<ModelValidationResult, bool> IsInErrorState = new(
        result => result is ModelValidationResult.NotValid);

    public static FuncValueConverter<ModelValidationResult, Brush> ResultToBackgroundConverter = new(
        result => new SolidColorBrush(result switch
        {
            ModelValidationResult.NotValid => Colors.IndianRed,
            ModelValidationResult.Valid => Colors.LimeGreen,
            _ => Colors.Gray
        }));
}