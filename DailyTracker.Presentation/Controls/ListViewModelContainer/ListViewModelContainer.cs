using Avalonia.Controls.Templates;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;

namespace DailyTracker.Controls;

public class ListViewModelContainer : ContentControl
{
    #region ViewModel
    public ListViewModelBase ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<ListViewModelBase> ViewModelProperty =
        AvaloniaProperty.Register<ListViewModelContainer, ListViewModelBase>(
            nameof(ViewModel));
    #endregion

    #region HeaderFootTemplate
    public IDataTemplate HeaderFootTemplate
    {
        get => GetValue(HeaderFootTemplateProperty);
        set => SetValue(HeaderFootTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> HeaderFootTemplateProperty = AvaloniaProperty.Register<ListViewModelContainer, IDataTemplate>(
        nameof(HeaderFootTemplate));
    #endregion

    #region HeaderFoot
    public object HeaderFoot
    {
        get => GetValue(HeaderFootProperty);
        set => SetValue(HeaderFootProperty, value);
    }

    public static readonly StyledProperty<object> HeaderFootProperty =
        AvaloniaProperty.Register<ListViewModelContainer, object>(
            nameof(HeaderFoot));
    #endregion
    
    #region HeaderContentTemplate
    public IDataTemplate HeaderContentTemplate
    {
        get => GetValue(HeaderContentTemplateProperty);
        set => SetValue(HeaderContentTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> HeaderContentTemplateProperty = AvaloniaProperty.Register<ListViewModelContainer,IDataTemplate>(
        nameof(HeaderContentTemplate));
    #endregion

    #region HeaderContent
    public object HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    public static readonly StyledProperty<object> HeaderContentProperty = AvaloniaProperty.Register<ListViewModelContainer, object>(
        nameof(HeaderContent));
    #endregion

    #region CountLabel
    public string CountLabel
    {
        get => GetValue(CountLabelProperty);
        set => SetValue(CountLabelProperty, value);
    }

    public static readonly StyledProperty<string> CountLabelProperty = AvaloniaProperty.Register<ListViewModelContainer,string>(
        nameof(CountLabel));
    #endregion
}