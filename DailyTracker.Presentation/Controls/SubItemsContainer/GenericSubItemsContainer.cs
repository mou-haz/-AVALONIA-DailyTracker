using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.Base.Domain.Common.Extensions.ObjectExtensions;
using DailyTracker.SharedUI;

namespace DailyTracker.Controls;

public partial class GenericSubItemsContainer<T> : SubItemsContainerBase
{
    public GenericSubItemsContainer()
    {
        ValueChangedMonitor = new(this);
    }

    public GenericSubItemsContainer(IEnumerable<IHaveDisplayName> sortOptions) : this()
    {
        SortOptions = sortOptions;
    }
    
    protected ControlValueChangedMonitor ValueChangedMonitor { get; }

    protected override void UpdateStateHolder(SubItemsContainerStateHolder stateHolder)
    {
        base.UpdateStateHolder(stateHolder);
        stateHolder.ValueChangedMonitor = ValueChangedMonitor;
    }

    public ObservableRangedCollection<T> SubItemsImpl =>  (ObservableRangedCollection<T>)GetValue(SubItemsProperty);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _sortOptions?.SelectionChanged += OnSortPropertyChanged;
    }

    protected virtual ISortingOption<T>? SelectedOption
    {
        get;
        set
        {
            field = value;
            ValueChangedMonitor.UpdateSelectedOption(field);
        }
    }

    protected virtual void OnSortPropertyChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is not ComboBox { SelectedItem: ISortingOption<T> option })
        {
            SelectedOption = null;
            return;
        }

        SelectedOption = option;
        ResetSorting();
    }

    protected void ResetSorting()
    {
        if (SelectedOption is null)
        {
            return;
        }

        SubItemsImpl.Sort(Compare);
    }

    protected int Compare(T a, T b) =>
        SelectedOption!.Extractor(b).CompareTo(SelectedOption.Extractor(a)) * (IsSortDescending ? 1 : -1);

    private void UpdatePositionForProduct(T product)
    {
        var products = SubItemsImpl;

        var targetIndex = -1;
        var currentIndex = -1;

        var needTarget = true;
        var needCurrent = true;

        for (var index = 0; index < products.Count; index++)
        {
            var current = products[index];

            if (needTarget && Compare(product, current) <= 0)
            {
                targetIndex = index;
                needTarget = false;
            }

            if (needCurrent && ReferenceEquals(current, product))
            {
                currentIndex = index;
                needCurrent = false;
            }

            if (!needCurrent && !needTarget)
            {
                break;
            }
        }

        if (needTarget)
        {
            targetIndex = products.Count - 1;
        }

        if (currentIndex < targetIndex)
        {
            targetIndex--;
        }

        if (currentIndex != targetIndex &&
            //if they are the same, then maybe it doesn't need to move 'if all in between are the same'
            (SelectedOption?.Extractor(products[currentIndex])
                 .CompareTo(SelectedOption?.Extractor(products[targetIndex])) != 0 ||
             //there is one in between that's different, which means, this needs to be moved, so all similar follow each other.
             currentIndex.RangeTo(targetIndex, true)
                 .Any(index => SelectedOption?.Extractor(products[index])
                     .CompareTo(SelectedOption?.Extractor(products[targetIndex])) != 0)))
        {
            products.Move(currentIndex, targetIndex);
        }
    }

    public sealed partial class ControlValueChangedMonitor(GenericSubItemsContainer<T> container) : IValueChangedMonitor
    {
        private ISortingOption<T>? SelectedOption { get; set; }

        public void UpdateSelectedOption(ISortingOption<T>? option)
        {
            SelectedOption = option;
        }
        
        ICommand IValueChangedMonitor.RegisterCommand => RegisterCommand;
        
        //private ConditionalWeakTable<FrameworkElement, BoolValueHolder>
        [RelayCommand]
        private void Register(Control? element)
        {
            if (element is null)
            {
                return;
            }
            
            _ = ControlsExtensions.GetValueChangeTag(element) ??
                throw new NullReferenceException(
                    "Can't use ControlValueChangedMonitor if ValueChangeTag is null.");

            AvaloniaProperty targetProperty = element switch
            {
                TextBox => TextBox.TextProperty,
                NumericUpDown => NumericUpDown.ValueProperty,
                AutoCompleteBox => AutoCompleteBox.TextProperty,
                DateTimePicker => DateTimePicker.SelectedValueProperty,
                _ => throw new Exception($"Not supported type for {nameof(ControlValueChangedMonitor)}.")
            };

            element.PropertyChanged += OnValueChanged;
            element.Unloaded += OnUnloaded;

            void OnUnloaded(object? sender, RoutedEventArgs e)
            {
                var fe = sender as Control;
                
                fe?.Unloaded -= OnUnloaded;
                fe?.PropertyChanged -= OnValueChanged;
            }
            
            void OnValueChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
            {
                if (args.Property != targetProperty || sender is not Control control)
                {
                    return;
                }
                
                if (SelectedOption?.Tag.NullableEquals(ControlsExtensions.GetValueChangeTag(control)) is not true ||
                    control.DataContext is not T model)
                {
                    return;
                }

                container.UpdatePositionForProduct(model);
            }
        }
    }
}