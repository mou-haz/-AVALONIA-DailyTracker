using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Controls;

public sealed class ModdedTreeViewItem : TreeViewItem
{
    protected override Type StyleKeyOverride => typeof(TreeViewItem);

    public ModdedTreeViewItem()
    {
        Loaded += OnLoaded;
    }

    #region HasChildren
    public bool HasChildren
    {
        get => GetValue(HasChildrenProperty);
        set => SetValue(HasChildrenProperty, value);
    }
    
    public static readonly StyledProperty<bool> HasChildrenProperty =
        AvaloniaProperty.Register<ModdedTreeViewItem, bool>(
            nameof(HasChildren));
    #endregion

    private LoadType PopulationMode;
    private ICommand LoadAsyncCommand;
    
    private ICommand DoubleTappedCommand
    {
        get; set;
    }
    
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (this.FindAncestorOfType<CustomTreeView>() is { } treeView)
        {
            DoubleTappedCommand = treeView.NodeTappedCommand;
        }
        
        base.OnApplyTemplate(e);
    }

    protected override void OnKeyDown(KeyEventArgs args)
    {
        if (args.Key == Key.E)
        {
            IsExpanded = true;
        }
        else if (args.Key == Key.C)
        {
            IsExpanded = false;
        }
        
        base.OnKeyDown(args);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;

        DoubleTapped += OnDoubleTapped;
        Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        Loaded += OnLoaded;

        DoubleTapped -= OnDoubleTapped;
        Unloaded -= OnUnloaded;
    }

    private void OnDoubleTapped(object sender, TappedEventArgs args)
    {
        if (args.Pointer.Type == PointerType.Mouse)
        {
            DoubleTappedCommand.TryExecute(DataContext);
        }
    }

    protected async override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ItemsSourceProperty)
        {
            
        }
        base.OnPropertyChanged(change);

        await MonitorExpandedChanged(change);
    }

    private Task MonitorExpandedChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property.Name != nameof(IsExpanded))
        {
            return Task.CompletedTask;
        }

        if (PopulationMode != LoadType.OnDemand)
        {
            return Task.CompletedTask;
        }

        if (LoadAsyncCommand is IAsyncRelayCommand asyncCommand)
        {
            return asyncCommand.TryExecuteAsync(DataContext);
        }

        LoadAsyncCommand.TryExecute(DataContext);
        return Task.CompletedTask;

    }
}