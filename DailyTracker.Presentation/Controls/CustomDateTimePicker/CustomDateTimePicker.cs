using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using DateTimeOffset = System.DateTimeOffset;

namespace DailyTracker.Controls;

public sealed partial class CustomDateTimePicker : TemplatedControl
{
    protected override Type StyleKeyOverride => typeof(CustomDateTimePicker);
    
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<HeaderedContentControl, object?>(nameof(Header));

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<HeaderedContentControl, IDataTemplate?>(nameof(HeaderTemplate));
    
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }
    
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public CustomDateTimePicker()
    {
        //InitializeComponent();
        //PrepareKeyboadAccelerator();

        if (!AllowNullInput && SelectedValue is null)
        {
            SelectedValue = DateTime.Now;
        }
    }

    public bool InternalChanging { get; set; }
    public bool ValueChanging { get; set; }

    #region ContentOrientition
    public Orientation ContentOrientation
    {
        get => GetValue(ContentOrientationProperty);
        set => SetValue(ContentOrientationProperty, value);
    }
    
    public static readonly StyledProperty<Orientation> ContentOrientationProperty = AvaloniaProperty
        .Register<CustomDateTimePicker, Orientation>(nameof(ContentOrientation));
    #endregion

    #region AllowNullInput
    public bool AllowNullInput
    {
        get => GetValue(AllowNullInputProperty);
        set => SetValue(AllowNullInputProperty, value);
    }

    public static readonly StyledProperty<bool> AllowNullInputProperty = AvaloniaProperty
        .Register<CustomDateTimePicker, bool>(nameof(AllowNullInput));
    #endregion

    #region InternalValues
    public DateTimeOffset? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }
    
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty = AvaloniaProperty
        .Register<CustomDateTimePicker, DateTimeOffset?>(nameof(SelectedDate),
            defaultValue: DateTimeOffset.Now);
    
    private void OnDateChanged(DateTimeOffset? NewValue)
    {
        if (ValueChanging)
        {
            return;
        }

        InternalChanging = true;

        if (NewValue is { } dateTime)
        {
            var newValue = new DateTime(dateTime.Ticks + (SelectedTime?.Ticks ?? 0));
            SelectedValue = newValue;
        }
        else
        {
            SelectedValue = null;
        }

        InternalChanging = false;
    }

    public TimeSpan? SelectedTime
    {
        get => GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }
    
    public static readonly StyledProperty<TimeSpan?> SelectedTimeProperty = AvaloniaProperty
        .Register<CustomDateTimePicker, TimeSpan?>(nameof(SelectedTime),
            defaultValue:DateTime.Now.TimeOfDay);
    
    private void OnTimeChanged(TimeSpan? NewValue)
    {
        if (ValueChanging)
        {
            return;
        }

        InternalChanging = true;

        if (NewValue is { } time)
        {
            SelectedDate ??= DateTime.Now.Date;
            var newValue = new DateTime(time.Ticks + (SelectedDate?.Ticks) ?? 0);
            SelectedValue = newValue;
        }
        else
        {
            SelectedValue = null;
        }

        InternalChanging = false;
    }

    #endregion

    #region Value
    public DateTime? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }
   
    public static readonly StyledProperty<DateTime?> SelectedValueProperty = AvaloniaProperty
        .Register<CustomDateTimePicker, DateTime?>(nameof(SelectedValue),
            defaultValue: null);
    
    private void OnValueChanged(DateTime? NewValue)
    {
        if (InternalChanging)
        {
            return;
        }

        ValueChanging = true;

        HandleNewValue();

        ValueChanging = false;

        void HandleNewValue()
        {
            switch (NewValue)
            {
                case null:
                    if (AllowNullInput)
                    {
                        SelectedDate = null;
                        SelectedTime = null;
                    }
                    break;

                case { } dateTime:
                    SelectedDate = dateTime.Date;
                    SelectedTime = dateTime.TimeOfDay;
                    break;
            }
        }
    }

    #endregion

    /*
    private void PrepareKeyboadAccelerator()
    {
        var _timePicker = PART_timePicker;
        var _datePicker = PART_timePicker;

        var _timePickerWeakKeyboardAcceleratorHandler = new WeakEventListener<CustomDateTimePicker, UIElement, ProcessKeyboardAcceleratorEventArgs>(this)
        {
            OnEventAction = (listener, control, args) => listener.HandlerTimePickerKeyboardAccelerator(args),
            OnDetachAction = eventListener => _timePicker.ProcessKeyboardAccelerators -= eventListener.OnEvent
        };

        _timePicker.ProcessKeyboardAccelerators += _timePickerWeakKeyboardAcceleratorHandler.OnEvent;

        var _datePickerWeakKeyboardAcceleratorHandler = new WeakEventListener<CustomDateTimePicker, UIElement, ProcessKeyboardAcceleratorEventArgs>(this)
        {
            OnEventAction = (listener, control, args) => listener.HandlerDatePickerKeyboardAccelerator(args),
            OnDetachAction = eventListener => _datePicker.ProcessKeyboardAccelerators -= eventListener.OnEvent
        };

        _datePicker.ProcessKeyboardAccelerators += _datePickerWeakKeyboardAcceleratorHandler.OnEvent;

        var _WeakKeyboardAcceleratorHandler = new WeakEventListener<CustomDateTimePicker, UIElement, ProcessKeyboardAcceleratorEventArgs>(this)
        {
            OnEventAction = (listener, control, args) => listener.HandleAcceleratorInternal(args.Modifiers, args.Key),
            OnDetachAction = eventListener => ProcessKeyboardAccelerators -= eventListener.OnEvent
        };

        ProcessKeyboardAccelerators += _WeakKeyboardAcceleratorHandler.OnEvent;
    }

    private void HandlerTimePickerKeyboardAccelerator(ProcessKeyboardAcceleratorEventArgs eventArgs)
    {
        HandleAcceleratorInternal(eventArgs.Modifiers, eventArgs.Key);
    }

    private void HandlerDatePickerKeyboardAccelerator(ProcessKeyboardAcceleratorEventArgs eventArgs)
    {
        HandleAcceleratorInternal(eventArgs.Modifiers, eventArgs.Key);
    }

    protected override void OnKeyboardAcceleratorInvoked(KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = HandleAcceleratorInternal(args.KeyboardAccelerator.Modifiers, args.KeyboardAccelerator.Key);

        base.OnKeyboardAcceleratorInvoked(args);
    }

    private bool HandleAcceleratorInternal(VirtualKeyModifiers Modifiers, VirtualKey Key)
    {
        switch (Modifiers)
        {
            case VirtualKeyModifiers.Control when Key == VirtualKey.N:
                SelectedValue = DateTime.Now;
                return true;
            case VirtualKeyModifiers.Control when Key == VirtualKey.E:
                if (AllowNullInput)
                {
                    SelectedValue = null;
                }
                return true;
            default:
                return false;
        }
    }
    */

    [RelayCommand]
    private void NullifyDatetime()
    {
        SelectedValue = null;
    }

    [RelayCommand]
    private void SelectNow()
    {
        SelectedValue = DateTime.Now;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == SelectedDateProperty)
        {
            OnDateChanged(change.NewValue as DateTimeOffset?);
        }
        else if (change.Property == SelectedTimeProperty)
        {
            OnTimeChanged(change.NewValue as TimeSpan?);
        }
        else if (change.Property == SelectedValueProperty)
        {
            OnValueChanged(change.NewValue as DateTime?);
        }
        
        base.OnPropertyChanged(change);
    }
}
