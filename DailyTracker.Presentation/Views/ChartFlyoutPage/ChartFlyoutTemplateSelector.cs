using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Base.Application.UtilityRecords.Enums;

namespace DailyTracker.Controls;

internal sealed class ChartFlyoutTemplateSelector : DataTemplateSelector
{
    public DataTemplate PieTemplate
    {
        get; set;
    }
    public DataTemplate DoughnutTemplate
    {
        get; set;
    }
    public DataTemplate ColumnTemplate
    {
        get; set;
    }
    public DataTemplate SpLineTemplate
    {
        get; set;
    }
    public DataTemplate LineTemplate
    {
        get; set;
    }
    public DataTemplate StackedTemplate
    {
        get; set;
    }
    public DataTemplate Stacked100Template
    {
        get; set;
    }

    protected override DataTemplate SelectTemplateCore(object item)
    {
        if (item is IChartTypeItem chartItem)
        {
            return chartItem.ChartType switch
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
        }
        else
        {
            return base.SelectTemplateCore(item);
        }
    }
}
