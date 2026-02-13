using Avalonia.Controls.Utils;
using Avalonia.VisualTree;
using Visual = Avalonia.Visual;

namespace DailyTracker.Controls;

public sealed class CustomAutoCompleteBox : AutoCompleteBox
{
    internal static readonly string CustomClassName = "CustomAutoCompleteBox";

    public CustomAutoCompleteBox()
    {
        Classes.Add(CustomClassName);
    }

    protected override Type StyleKeyOverride { get; } = typeof(AutoCompleteBox);

    public event EventHandler<SuggestionChoosenArgs>? SuggestionChoosen;

    protected override ISelectionAdapter? GetSelectionAdapterPart(INameScope nameScope)
    {
        if (SelectionAdapter is not null)
        {
            SelectionAdapter.SelectionChanged -= OnSelectionAdapterItemSelected;
        }

        var result = base.GetSelectionAdapterPart(nameScope);
        if (result is not null)
        {
            result.SelectionChanged += OnSelectionAdapterItemSelected;
        }

        return result;
    }

    private void OnSelectionAdapterItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        SuggestionChoosen?.Invoke(this, new(SelectionAdapter?.SelectedItem));
    }

    private static readonly CornerRadius DefaultCornerRadius = new(8);
    private static readonly CornerRadius TopCornerRadius = new(8, 0);
    private static readonly CornerRadius BottomCornerRadius = new(0, 8);

    public static readonly FuncMultiValueConverter<Control, CornerRadius>
        CustomCornerRadiusForSuggestionsContainerConverter = new(
            args =>
            {
                var argArr = args.AsArray();
                if (argArr.Length < 2)
                {
                    return DefaultCornerRadius;
                }

                var popup = argArr[0];
                var completeBox = argArr[1];

                var root = completeBox?.GetPresentationSource()?.RootVisual as Visual;

                var popupTranslatePoint = popup.TranslatePoint(new Point(0, 0), root);
                var completeBoxTranslatePoint = popup.TranslatePoint(new Point(0, 0), root);

                var isAbove = popupTranslatePoint.Value.Y < completeBoxTranslatePoint.Value.Y;

                return isAbove ? TopCornerRadius : BottomCornerRadius;
            });
}