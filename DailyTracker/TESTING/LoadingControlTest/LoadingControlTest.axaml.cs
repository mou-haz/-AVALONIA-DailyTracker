using System.ComponentModel;
using Avalonia;
using Avalonia.Interactivity;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class LoadingControlTest : UserControl, INotifyPropertyChanged
{
    public LoadingControlTest()
    {
        InitializeComponent();
    }
}