using System.Reactive.Subjects;
using Avalonia.Controls.Models;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Data;
using DailyTracker.Base.Application.BaseModels.BaseModel;

namespace DailyTracker.Controls;

public class IndicatorCell : NotifyingBase, ICell, IDisposable
{
    private readonly ISubject<BindingValue<BaseModel?>>? _binding;
    private readonly IDisposable? _subscription;
    private BaseModel? _value;

    public IndicatorCell(BaseModel? value)
    {
        _value = value;
    }

    public IndicatorCell(ISubject<BindingValue<BaseModel?>> binding)
    {
        _binding = binding;
        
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
                _binding!.OnNext(value);
        }
    }

    object? ICell.Value => Value;

    public void Dispose()
    {
        _subscription?.Dispose();
        GC.SuppressFinalize(this);
    }
}