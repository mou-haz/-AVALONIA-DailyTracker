using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.Base.Application.UtilityRecords.Navigation.NavigableInterfaces;

//using DailyTracker.Presentation.Views;

namespace DailyTracker.Infrastructure.Services;

public sealed class PageService : IPageService, IDataTemplate
{
    private static readonly ConcurrentDictionary<Type, Type> _viewModelPagesMap = new();
    public Control Build(object data)
    {
        //if (data is not Type _viewModelType)
        //{
        //    return new TextBlock { Text = "Not View Found For ViewModel: " + data.GetType() };
        //}
        var _viewModelType = data.GetType();
        var _viewType = GetPageType(_viewModelType);
        var _view = Ioc.Default.GetService(_viewType) as Control;

        if (_view is null)
        {
            return new TextBlock { Text = "Not View Found For ViewModel: " + data.GetType() };
        }

        return _view;
    }

    public bool Match(object data) => data is ObservableObject;

    public Type GetPageType<TViewModel>()
    {
        return GetPageType(typeof(TViewModel));
    }

    public Type GetPageType(string key)
    {
        var _result = _viewModelPagesMap.Where(_ => _.Key.FullName == key).Single().Value;
        if (_result is null)
        {
            throw new InvalidOperationException($"View not registered for ViewModel '{key}'");
        }
        return _result;
    }

    public Type GetPageType(Type viewModelType)
    {
        if (!_viewModelPagesMap.TryGetValue(viewModelType, out var pageType))
        {
            throw new InvalidOperationException($"View not registered for ViewModel '{viewModelType.FullName}'");
        }
        return pageType;
    }

    public Type GetViewModelType(Type pageType)
    {
        var type = _viewModelPagesMap.Where(r => r.Value == pageType).Select(r => r.Key).FirstOrDefault();
        
        return type is null 
            ? throw new InvalidOperationException($"Page not registered for ViewModel '{pageType.FullName}'") 
            : type;
    }

    public Type GetViewModelType(string Key)
    {
        return !_viewModelPagesMap.TryGetValue(Type.GetType(Key), out var pageType)
            ? throw new ArgumentException($"Page not found: {Key}. Did you forget to call PageService.Configure?")
            : pageType;
    }

    public static void Configure<TViewModel, TView>()
        where TViewModel : ObservableObject
        where TView : UserControl
    {
        var key = typeof(TViewModel);
        var type = typeof(TView);
        if (!_viewModelPagesMap.TryAdd(key, type))
        {
            throw new InvalidOperationException($"ViewModel already registered '{key.FullName}'");
        }
    }
}
