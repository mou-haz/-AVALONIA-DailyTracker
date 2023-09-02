using DailyTracker.Base.Application;

namespace DailyTracker.Application.ViewModels;

public interface IPageViewModel
{
    public string ViewName { get; }

    public IconSource Icon { get; }
    public object NavigationArgs { get; }
}
