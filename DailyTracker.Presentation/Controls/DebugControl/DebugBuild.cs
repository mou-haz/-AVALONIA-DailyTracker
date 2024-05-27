using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

public class DebugBuild : ContentControl
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
#if !DEBUG
        this.Content = null;
#endif

        base.OnApplyTemplate(e);
    }
}