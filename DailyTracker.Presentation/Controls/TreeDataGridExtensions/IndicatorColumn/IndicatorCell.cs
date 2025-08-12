using System.Reactive.Subjects;
using Avalonia.Controls.Models;
using DailyTracker.MVVM.Base.BaseModels;

namespace DailyTracker.Controls;

#pragma warning disable TDG001
public class IndicatorCell : NotifyingBase, ICell, IDisposable
#pragma warning restore TDG001
{
    private readonly IObservable<BindingValue<BaseModel?>>? _binding;
    private readonly IObserver<BindingValue<BaseModel?>> _observer;
    private readonly IDisposable? _subscription;
    private BaseModel? _value;

    public IndicatorCell(BaseModel? value)
    {
        _value = value;
    }

    public IndicatorCell(IObservable<BindingValue<BaseModel?>> binding,IObserver<BindingValue<BaseModel?>> observer)
    {
        _binding = binding;
        _observer = observer;

        _subscription = binding.Subscribe(x =>
        {
            if (x.HasValue)
                Value = x.Value;
        });
    }

    public bool CanEdit => false;
    public BeginEditGestures EditGestures => BeginEditGestures.None;
    public bool SingleTapEdit => false;
    
    public BaseModel? Value
    {
        get => _value;
        set
        {
            if (RaiseAndSetIfChanged(ref _value, value))
                _observer.OnNext(value);
        }
    }

    object? ICell.Value => Value;

    public void Dispose()
    {
        _subscription?.Dispose();
        GC.SuppressFinalize(this);
    }
}