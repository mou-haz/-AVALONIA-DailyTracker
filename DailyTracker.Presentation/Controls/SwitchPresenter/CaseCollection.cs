using Avalonia.Collections;

namespace DailyTracker.Controls;

/// <summary>
/// An collection of <see cref="Case"/> to help with XAML interop.
/// </summary>
public class CaseCollection : AvaloniaList<Case>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CaseCollection"/> class.
    /// </summary>
    public CaseCollection()
    {
    }
}