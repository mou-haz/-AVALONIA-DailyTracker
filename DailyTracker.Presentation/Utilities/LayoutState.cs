namespace DailyTracker;

public class LayoutState : INotifyPropertyChanged
{
    public Size LastSize { get; private set; }
    public bool IsMini
    {
        get;
        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsMini)));
        }
    }

    public void UpdateSize(Size size)
    {
        LastSize = size;
        IsMini = size.Width < 1000;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}