namespace DailyTracker.Base.Application;

public enum ValueType
{
    Comparison,
    Absolute
}

public sealed record DashboardLabelValue(
    string Label,
    int LabelBrush = 0,
    string Value =default,
    ValueType CommentValueType = default,
    double CommentValue = default,
    int ValueBrush = 0,
    string SecValue = default,
    int SecValueBrush = 0,
    ObservableCollection<DashboardLabelValue> Nodes = null);
