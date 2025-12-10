using System;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Application.Services;
using DailyTracker.Base.Application.Services.Navigation;
using DailyTracker.Infrastructure.Services;
using DailyTracker.MVVM.Base.Navigation;
using DailyTracker.MVVM.ViewHolders.CompactView;
using FluentAvalonia.UI.Controls;

namespace DailyTracker;

public sealed partial class CompactWindow : Window
{
    private readonly INavigationInstance _navigationService = new NavigationService(PageService.Instance);
    public int WindowWidth => 660;
    public int WindowHeight => 450;
    public const int WindowMargin = 11;

    public Point? FlyoutAppearPosition { get; private set; }

    public void SetFlyoutAppearPosition(Point position) => FlyoutAppearPosition = position;

    public CompactWindow(Point? initialPosition)
    {
        InitializeComponent();
        NavView.DataContext = Ioc.Default.GetRequiredService<CompactViewModel>();
        _navigationService.Initialize(Frame);
        Activated += OnActivated;
        Deactivated += OnDeactivated;
        FlyoutAppearPosition = initialPosition;
    }

    void AlignVertically()
    {
        if (!FlyoutAppearPosition.HasValue)
        {
            var screen = Screens.ScreenFromWindow(this);
            if (screen is null)
            {
                return;
            }

            var dpiScale = screen.Scaling;

            var x = screen.WorkingArea.Width - (int)(dpiScale * (WindowWidth + WindowMargin));
            var y = screen.WorkingArea.Height - (int)(dpiScale * (WindowHeight + WindowMargin));
            Position = new PixelPoint(x, y);
        }
        else
        {
            var screen = Screens.ScreenFromPoint(new(FlyoutAppearPosition.Value.X, FlyoutAppearPosition.Value.Y));
            if (screen is null)
            {
                return;
            }

            // Position the window so that it's inside the display are closest to the point.
            var newX = (int)Math.Max(screen.WorkingArea.X,
                Math.Min(FlyoutAppearPosition.Value.X - WindowWidth * screen.Scaling / 2,
                    screen.WorkingArea.Width - WindowWidth * screen.Scaling));
            var newY = (int)Math.Max(screen.WorkingArea.Y, screen.WorkingArea.Height - WindowHeight * screen.Scaling);

            Position = new PixelPoint(newX, newY);
        }
    }

    private void OnActivated(object sender, EventArgs args)
    {
        AlignVertically();
    }

    private void OnDeactivated(object? sender, EventArgs e)
    {
        Hide();
    }

    private async void OnSelectionChanged(object? sender, NavigationViewSelectionChangedEventArgs e)
    {
        if (NavView.SelectedItem is BaseNavigationItem navigationItem)
        {
            await navigationItem.TryExecuteNavigationAsync(_navigationService, null, null).ConfigureAwait(false);
        }
    }
}