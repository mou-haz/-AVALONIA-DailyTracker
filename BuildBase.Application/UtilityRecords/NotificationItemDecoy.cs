namespace DailyTracker.Base.Application;

public partial class TooltipItemDecoy : NodeStringDecoy
{
    [ObservableProperty]
    private string tooltipText;

    [ObservableProperty]
    private bool isSelected;
    
    public bool Equals(TooltipItemDecoy obj)
    {
        return TooltipText == obj.TooltipText
            && base.Equals(obj);
    }

    public override void Merge(NodeStringDecoy other)
    {
        if (other is TooltipItemDecoy otherTooltip)
        {
            TooltipText = otherTooltip.TooltipText;
            IsSelected = otherTooltip.IsSelected;
        }

        base.Merge(other);
    }
}
