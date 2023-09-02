using System.Reflection;
using DailyTracker.Application.ViewModels;

namespace DailyTracker.Infrastructure.AutofacModules.Helpers;

internal static class ExternalAssemblies
{
    public static readonly Assembly ApplicationLayer = typeof(MainShellViewModel).Assembly;
}