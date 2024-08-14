using Avalonia.Controls.Templates;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Base.Application.UtilityRecords.Enums;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView.Drawing;

namespace DailyTracker.Controls;

internal sealed class ChartFlyoutTemplateSelector : IDataTemplate
{
    public IDataTemplate? PieTemplate
    {
        get; set;
    }
    public IDataTemplate? DoughnutTemplate
    {
        get; set;
    }
    public IDataTemplate? ColumnTemplate
    {
        get; set;
    }
    public IDataTemplate? SpLineTemplate
    {
        get; set;
    }
    public IDataTemplate? LineTemplate
    {
        get; set;
    }
    public IDataTemplate? StackedTemplate
    {
        get; set;
    }
    public IDataTemplate? Stacked100Template
    {
        get; set;
    }

    public bool Match(object? item) => item is IChartTypeItem chartItem;

    public Control? Build(object? item)
    {
        var chartItem = item as IChartTypeItem;

        var toSelectTemplate = chartItem!.ChartType switch
        {
            ChartType.Pie => PieTemplate,
            ChartType.Dounghut => DoughnutTemplate,
            ChartType.Column => ColumnTemplate,
            ChartType.Line => LineTemplate,
            ChartType.SPline => SpLineTemplate,
            ChartType.Stacked => StackedTemplate,
            ChartType.Stacked100 => Stacked100Template,
            _ => ColumnTemplate
        };

        return toSelectTemplate?.Build(chartItem);
    }
}

internal sealed class LiveChartFlyoutTemplateSelector
{
    public Func<object, IPieSeries<SkiaSharpDrawingContext>>? PieTemplate { get; set; }

    // public Func<object,IPie<SkiaSharpDrawingContext>>? DoughnutTemplate
    // {
    //     get; set;
    // }

    public Func<object, IBarSeries<SkiaSharpDrawingContext>>? ColumnTemplate { get; set; }

    public Func<object, ILineSeries<SkiaSharpDrawingContext>>? SpLineTemplate { get; set; }

    public Func<object, ILineSeries<SkiaSharpDrawingContext>>? LineTemplate { get; set; }

    public Func<object, ISeries?>? SeriesGetter => item =>
    {
        if (item is not IChartTypeItem chartItem)
        {
            return null;
        }

        Func<object, ISeries>? func = chartItem.ChartType switch
        {
            ChartType.Pie => PieTemplate,
            ChartType.Dounghut => PieTemplate,
            ChartType.Column => ColumnTemplate,
            ChartType.Line => LineTemplate,
            ChartType.SPline => SpLineTemplate,
            //ChartType.Stacked => StackedTemplate,
            //ChartType.Stacked100 => Stacked100Template,
            _ => ColumnTemplate
        };

        return func?.Invoke(item);
    };
}