using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using Avalonia.LogicalTree;
using DailyTracker.Base.Application.BaseModels;
using DailyTracker.Base.Domain.Entities.BaseEntity;
using FluentAvalonia.Core;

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

    public override void Realize(
        TreeDataGridElementFactory factory,
        ITreeDataGridSelectionInteraction? selection,
        ICell model,
        int columnIndex,
        int rowIndex)
    {
        // var grid = FindTreeDataGrid(this);
        // if (grid is not null)
        // {
        //     grid.LayoutUpdated += OnLayoutUpdated;
        // }
        
        if (model is IndicatorCell cell)
        {
            Value = cell.Value;
        }
        else
        {
            throw new InvalidOperationException("Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
    }

    // private void OnLayoutUpdated(object? sender, EventArgs e)
    // {
    //     var grid = FindTreeDataGrid(this);
    //     //RowIndex = grid.Source.Items.IndexOf(DataContext);
    // }

    private static TreeDataGrid FindTreeDataGrid(Visual visual)
    {
        var parent = visual.GetLogicalParent();
        while (parent is not null)
        {
            if (parent is TreeDataGrid grid)
            {
                return grid;
            }

            parent = parent.GetLogicalParent();
        }

        return null;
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