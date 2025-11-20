using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class DependancyPropVsNotify : UserControl,INotifyPropertyChanged
{
    private PropertyChangedEventHandler? propertyChanged;

    event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged
    {
        add => propertyChanged += value;
        remove => propertyChanged -= value;
    }

    public DependancyPropVsNotify()
    {
        InitializeComponent();
        Loaded += DependancyPropVsNotify_Loaded;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        propertyChanged?.Invoke(change.Sender, new PropertyChangedEventArgs(change.Property.Name));
    }

    private const double Counter = 10_000;
    private readonly string[] fakeString = Enumerable.Range(0, 10_001)
        .Select(i => $"Int-{i}")
        .ToArray();

    /// <summary>
    /// NotifyChanged took 19 ms , (0 ms / op)
    /// DependancyProperty took 181 ms , (0.02 ms / op)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void DependancyPropVsNotify_Loaded(object? sender, RoutedEventArgs e)
    {
        CheckDiff();
    }

    private string testProperty;
    public string TestProperty
    {
        get => testProperty;
        set
        {
            if (value == testProperty)
            {
                return;
            }
            testProperty = value;
            propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TestProperty)));
        }
    }

    #region TestDependancyProperty
    public string TestDependancyProperty
    {
        get => GetValue(TestDependancyPropertyProperty);
        set => SetValue(TestDependancyPropertyProperty, value);
    }

    public static readonly StyledProperty<string> TestDependancyPropertyProperty = AvaloniaProperty.Register<DependancyPropVsNotify, string>(nameof(TestDependancyProperty), null);
    #endregion

    private void OnCall(object sender, RoutedEventArgs e)
    {
        CheckDiff();
    }

    private void CheckDiff()
    {
        var stopWatch = Stopwatch.StartNew();
        for (var i = 0; i < Counter; i++)
        {
            TestProperty = fakeString[i];
        }

        stopWatch.Stop();
        var msg = $"NotifyChanged took {stopWatch.ElapsedMilliseconds} ms , ({Math.Round(stopWatch.ElapsedMilliseconds / Counter, 2)} ms / op)";
        TestProperty = msg;
        Debug.WriteLine(msg);

        stopWatch = Stopwatch.StartNew();
        for (var i = 0; i < Counter; i++)
        {
            TestDependancyProperty = fakeString[i];
        }

        stopWatch.Stop();
        var msg2 = $"DependancyProperty took {stopWatch.ElapsedMilliseconds} ms , ({Math.Round(stopWatch.ElapsedMilliseconds / Counter, 2)} ms / op)";
        TestDependancyProperty = msg2;
        Debug.WriteLine(msg2);
    }
}
