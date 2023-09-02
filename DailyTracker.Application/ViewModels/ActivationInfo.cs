using System.Xml.Serialization;

namespace DailyTracker.Application.ViewModels;

public class ActivationInfo : IActivationInfo
{
    public static ActivationInfo CreateDefault() => Create<DashboardViewModel>();

    public static ActivationInfo Create<TViewModel>(object entryArgs = null) where TViewModel : ObservableObject
    {
        return new ActivationInfo
        {
            EntryViewModel = typeof(TViewModel),
            EntryArgs = entryArgs
        };
    }

    public ShellArgs GetShellArgs() =>
        new(EntryViewModel, EntryArgs);

    public Type EntryViewModel { get; set; }
    public object EntryArgs { get; set; }
}