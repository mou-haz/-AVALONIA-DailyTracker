namespace DailyTracker.Presentation.Utilities.Extensions;

public static class GridExtensions
{
    static GridExtensions()
    {
        AttachedColumnsProperty.Changed.AddClassHandler<Grid>(HandleAttachedColumnsChanged);
        AttachedRowsProperty.Changed.AddClassHandler<Grid>(HandleAttachedRowsChanged);

        AttachedColumnProperty.Changed.AddClassHandler<Control>(HandleAttachedColumnChanged);
        AttachedRowProperty.Changed.AddClassHandler<Control>(HandleAttachedRowChanged);
    }

    public static readonly StyledProperty<int> AttachedColumnProperty =
        AvaloniaProperty.RegisterAttached<Control, int>(
            "AttachedColumn",
            typeof(GridExtensions));

    public static int GetAttachedColumn(Control control) => control.GetValue(AttachedColumnProperty);

    public static void SetAttachedColumn(Control control, int value) =>
        control.SetValue(AttachedColumnProperty, value);

    private static void HandleAttachedColumnChanged(Control arg1, AvaloniaPropertyChangedEventArgs arg2)
    {
        if (arg2.NewValue is not int newColumn)
        {
            return;
        }

        Grid.SetColumn(arg1, newColumn);
    }

    public static readonly StyledProperty<ColumnDefinitions> AttachedColumnsProperty =
        AvaloniaProperty.RegisterAttached<Grid, ColumnDefinitions>(
            "AttachedColumns",
            typeof(GridExtensions) /*,
            coerce: (owner, value) =>
            {
                var grid = (Grid)owner;
                if (grid.ColumnDefinitions is { Count: > 0 } &&
                     owner.GetValue((AvaloniaProperty)AttachedColumnsProperty) is null)
                {
                    grid.SetValue(grid.ColumnDefinitions);
                }

                return value;
            }*/);

    public static ColumnDefinitions GetAttachedColumns(Grid grid) => grid.GetValue(AttachedColumnsProperty);

    public static void SetAttachedColumns(Grid grid, ColumnDefinitions value) =>
        grid.SetValue(AttachedColumnsProperty, value);

    private static void HandleAttachedColumnsChanged(Grid arg1, AvaloniaPropertyChangedEventArgs arg2)
    {
        if (arg2.NewValue is not ColumnDefinitions newColumns)
        {
            return;
        }

        arg1.ColumnDefinitions = newColumns;
    }

    public static readonly StyledProperty<RowDefinitions> AttachedRowsProperty =
        AvaloniaProperty.RegisterAttached<Grid, RowDefinitions>(
            "AttachedRows",
            typeof(GridExtensions) /*,
            coerce: (owner, value) =>
            {
                var grid = (Grid)owner;
                if (grid.RowDefinitions is { Count: > 0 } &&
                    grid.GetValue((AvaloniaProperty)AttachedRowsProperty) is null)
                {
                    SetAttachedRows(grid, grid.RowDefinitions);
                }

                return value;
            }*/);

    public static RowDefinitions GetAttachedRows(Grid grid) => grid.GetValue(AttachedRowsProperty);

    public static void SetAttachedRows(Grid grid, RowDefinitions value) => grid.SetValue(AttachedRowsProperty, value);

    private static void HandleAttachedRowsChanged(Grid arg1, AvaloniaPropertyChangedEventArgs arg2)
    {
        if (arg2.NewValue is not RowDefinitions newRows)
        {
            return;
        }

        arg1.RowDefinitions = newRows;
    }

    public static readonly StyledProperty<int> AttachedRowProperty =
        AvaloniaProperty.RegisterAttached<Control, int>(
            "AttachedRow",
            typeof(GridExtensions));

    public static int GetAttachedRow(Control control) => control.GetValue(AttachedRowProperty);

    public static void SetAttachedRow(Control control, int value) =>
        control.SetValue(AttachedRowProperty, value);

    private static void HandleAttachedRowChanged(Control arg1, AvaloniaPropertyChangedEventArgs arg2)
    {
        if (arg2.NewValue is not int newRow)
        {
            return;
        }

        Grid.SetRow(arg1, newRow);
    }
}