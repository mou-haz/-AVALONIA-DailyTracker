using System;
using System.Collections.Concurrent;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Base.Application.Utilities.Navigation.NavigableInterfaces;
using DailyTracker.Base.Domain.Common.Extensions;

//using DailyTracker.Presentation.Views;

namespace DailyTracker.Infrastructure.Services;

public sealed class PageService : IPageService, IDataTemplate
{
    private sealed record ViewModelResolveDetails(Type PageType, bool ResolveForDerived);
    private static readonly ConcurrentDictionary<Type, ViewModelResolveDetails> _viewModelPagesMap = new();

    public Control Build(object data)
    {
        var _viewModelType = data.GetType();
        var _viewType = GetPageType(_viewModelType);

        if (_viewType is null)
        {
            return new TextBlock() { Text = "[PageService] ViewModel Couldn't be found" };
        }
        var _view = Ioc.Default.GetService(_viewType) as Control;

        if (_view is null)
        {
            return new TextBlock { Text = "Not View Found For ViewModel: " + data.GetType() };
        }

        return _view;
    }

    public bool Match(object data) => data is ObservableObject;

    public Type GetPageType<TViewModel>() => GetPageType(typeof(TViewModel));

    public Type GetPageType(string key)
    {
        var _result = _viewModelPagesMap.Where(_ => _.Key.FullName == key)?.SingleOrDefault().Value;

        return _result is not null
            ? _result.PageType
            : throw new InvalidOperationException($"View not registered for ViewModel '{key}'");
    }

    public Type GetPageType(Type viewModelType)
    {
        if (_viewModelPagesMap.TryGetValue(viewModelType, out var pageType))
        {
            return pageType.PageType;
        }

        var altResult = _viewModelPagesMap.FirstOrDefault(_ => viewModelType.IsDerivedFromTypeOrNullableType(_.Key) && _.Value.ResolveForDerived).Value;
        if (altResult is not null)
        {
            return altResult.PageType;
        }

        return null;
        throw new InvalidOperationException($"View not registered for ViewModel '{viewModelType.FullName}'");
    }

    public Type GetViewModelType(Type pageType)
    {
        var type = _viewModelPagesMap.Where(r => r.Value.PageType == pageType).Select(r => r.Key).FirstOrDefault();
        if (type is null)
        {
            throw new InvalidOperationException($"Page not registered for ViewModel '{pageType.FullName}'");
        }
        return type;
    }

    public Type GetViewModelType(string Key)
    {
        if (!_viewModelPagesMap.TryGetValue(Type.GetType(Key), out var pageType))
        {
            throw new ArgumentException($"Page not found: {Key}. Did you forget to call PageService.Configure?");
        }
        return pageType.PageType;
    }

    public static void Configure<TViewModel, TView>(bool resolveForDerived = false)
        where TViewModel : ObservableObject
        where TView : IDataContextProvider
    {
        var key = typeof(TViewModel);
        var type = typeof(TView);
        if (!_viewModelPagesMap.TryAdd(key, new ViewModelResolveDetails(type, resolveForDerived)))
        {
            throw new InvalidOperationException($"ViewModel already registered '{key.FullName}'");
        }
    }
}
