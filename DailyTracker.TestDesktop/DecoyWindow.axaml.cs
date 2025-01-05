//using Bogus;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Application.Todos.ViewModels.ListViewModels;
using DailyTracker.Base.Application.Services.Activation;
using OxyPlot;
using OxyPlot.Avalonia.Converters;
using OxyPlot.Series;

namespace DailyTracker;

public sealed partial class DecoyWindow : UserControl, IStartupControl
{
    public static readonly OxyColorConverter OxyColorConverter = new OxyColorConverter();

    public static TodoGridListViewModel TestVM = Ioc.Default.GetService<TodoGridListViewModel>();
    
    //private readonly int _counter = 0;
    private readonly List<Type> PagesTypes = new()
    {
    };
    public DecoyWindow()
    {
        InitializeComponent();
        DataContext = new Context();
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

public class Context
{
    public PlotModel Model
    {
        get
        {
            var model = new PlotModel();
            model.Series.Add(new LineSeries { Title = "Series 1", TrackerKey = "Tracker1", ItemsSource = new List<DataPoint> { new DataPoint(0, 0), new DataPoint(10, 20), new DataPoint(20, 18) } });
            model.Series.Add(new LineSeries { Title = "Series 2", TrackerKey = "Tracker2", ItemsSource = new List<DataPoint> { new DataPoint(0, 10), new DataPoint(10, 10), new DataPoint(20, 16) } });
            return model;
        }
    }
}
