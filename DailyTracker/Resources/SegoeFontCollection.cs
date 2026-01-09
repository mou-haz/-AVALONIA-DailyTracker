using Avalonia.Media.Fonts;

namespace DailyTracker.Infrastructure;

public sealed class SegoeFontCollection() : EmbeddedFontCollection(
    new Uri("fonts:Segoe Fluent Icons", UriKind.Absolute),
    new Uri("avares://DailyTracker/Assets/Fonts", UriKind.Absolute));

public sealed class CairoFontCollection() : EmbeddedFontCollection(
    new Uri("fonts:Cairo", UriKind.Absolute),
    new Uri("avares://DailyTracker/Assets/Fonts", UriKind.Absolute));