using DailyTracker.MVVM.Finances.Messages;
using FluentAvalonia.UI.Controls;

namespace DailyTracker.Views;

public sealed partial class FinanceMarkingDialog : StackPanel
{
    public FinanceMarkingDialog()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<FinanceMarking> DataProperty =
        AvaloniaProperty.Register<FinanceMarkingDialog, FinanceMarking>(
            nameof(Data));

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DataProperty)
        {
            OnDataChanged(change.NewValue);
        }

        base.OnPropertyChanged(change);
    }

    private void OnDataChanged(object? NewValue)
    {
        if (NewValue is not FinanceMarking newValue)
        {
            return;
        }

        paidBox.Value = (double)newValue.Paid;
    }

    public FinanceMarking Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    private void OnPaidChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        Data?.Paid = (decimal)paidBox.Value;
    }
}