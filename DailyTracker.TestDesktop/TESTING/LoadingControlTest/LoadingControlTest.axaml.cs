using System.ComponentModel;
using Avalonia.Controls;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class LoadingControlTest : UserControl, INotifyPropertyChanged
{
    public LoadingControlTest()
    {
        InitializeComponent();
    }
}