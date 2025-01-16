using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SettingsControlsExperiment.Samples;

namespace DailyTracker.Controls;
public partial class SampleSettingsControlPage : UserControl
{
    public SampleSettingsControlPage()
    {
        InitializeComponent();
    }

    int counter = 0;
    private List<Type> PagesTypes = new List<Type>()
    {
        typeof(ClickableSettingsCardSample),
        typeof(SettingsCardSample),
        typeof(SettingsPageExample),
        typeof(SettingsExpanderSample),
        typeof(SettingsExpanderItemsSourceSample),
    };

    private void OnNext(object sender, RoutedEventArgs e)
    {
        myFrame.Navigate(PagesTypes[counter++ % PagesTypes.Count]);

    }
}
