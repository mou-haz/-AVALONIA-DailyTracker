using FluentAvalonia.UI.Controls;

namespace DailyTracker.Presentation.Extensions;

public static class FrameExtensions
{
    public static async Task ClearHistory(this Frame frame, Func<object, Task> handleContent)
    {
        var _tempSize = frame.CacheSize;

        frame.CacheSize = 0;
        frame.BackStack.Clear();
        frame.ForwardStack.Clear();

        await handleContent(frame.Content);

        frame.CacheSize = _tempSize;
    }
}