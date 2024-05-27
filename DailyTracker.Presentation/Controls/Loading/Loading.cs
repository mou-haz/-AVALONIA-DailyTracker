using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

/// <summary>
/// Loading control allows to show an loading animation with some xaml in it.
/// </summary>
[PseudoClasses(":loadingin",":loadingout")]
public partial class Loading : ContentControl
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Update();
    }

    private void Update()
    {
        PseudoClasses.Set(":loadingin", IsLoading);
        PseudoClasses.Set(":loadingout", !IsLoading);
    }
}