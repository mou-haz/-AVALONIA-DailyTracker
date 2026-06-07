namespace DailyTracker.Controls;

public class TreeDataGridDateTimeCell : TreeDataGridWrapperForCellWithPropertyPath<DateTimeCell, DateTime?>
{
    public static readonly DirectProperty<TreeDataGridDateTimeCell, string?> NullTextProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridDateTimeCell, string?>(
            nameof(NullText),
            o => o.NullText,
            (o, v) => o.NullText = v);

    public string? NullText
    {
        get;
        set => SetAndRaise(NullTextProperty, ref field, value);
    }

    protected override void LoadFromCell(DateTimeCell cell)
    {
        NullText = cell.NullText;
        base.LoadFromCell(cell);
    }
}