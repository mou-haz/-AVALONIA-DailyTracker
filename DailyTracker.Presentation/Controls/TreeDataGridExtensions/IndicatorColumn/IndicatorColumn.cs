using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Experimental.Data;
using DailyTracker.Base.Application.BaseModels.BaseModel;

namespace DailyTracker.Controls;

public class IndicatorColumn<TModel>(
    Expression<Func<TModel, BaseModel?>> getter,
    object? header = null,
    GridLength? width = null,
    ColumnOptions<TModel>? options = null)
    : ColumnBase<TModel, BaseModel?>(header, getter, null, width ?? new GridLength(28),
        options ?? new())
    where TModel : class
{
    public override ICell CreateCell(IRow<TModel> row)
    {
        return new IndicatorCell(CreateBindingExpression(row.Model));
    }
}