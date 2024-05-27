//using Bogus;

namespace DailyTracker;

public sealed partial class DecoyWindow : UserControl, IStartupControl
{
    //private readonly int _counter = 0;
    private readonly List<Type> PagesTypes = new()
    {
    };
    public DecoyWindow()
    {
        InitializeComponent();
    }

    public ValueTask PrepareForDisplay() => ValueTask.CompletedTask;
    public ValueTask<object> GetMainNavigationFrame() => ValueTask.FromResult<object>(null);
    ValueTask IStartupControl.Activate()
    {
        //Activate();
        //myFrame.Content = new LoadingControlTest();
        return ValueTask.CompletedTask;
    }
}