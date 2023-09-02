namespace DailyTracker.Base.Application;

public partial class LoadingItem : ObservableObject
{
    [ObservableProperty]
    private string message = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Percent))]
    private double progress = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Percent))]
    [NotifyPropertyChangedFor(nameof(Indeterminate))]
    private double maximum = 0;

    public string Percent => (Progress / Maximum).ToString("P");
    public bool Indeterminate => Maximum == 0;

    [ObservableProperty]
    private System.Windows.Input.ICommand cancellationCommand;

    public void Merge(LoadingItem source)
    {
        if (source == null)
            return;

        Message = source.Message;
        Progress = source.Progress;
        Maximum = source.Maximum;
        CancellationCommand = source.CancellationCommand;
    }

    public override bool Equals(object obj)
    {
        if (obj is not LoadingItem _toCompare)
        {
            return base.Equals(obj);
        }

        return _toCompare.Message == Message
            && _toCompare.Maximum == Maximum
            && _toCompare.Progress == Progress
            && _toCompare.CancellationCommand == CancellationCommand;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Message,
            Progress,
            Maximum,
            CancellationCommand.GetHashCode());
    }
}