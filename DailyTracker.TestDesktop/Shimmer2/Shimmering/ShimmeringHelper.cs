using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace SimpleShimmer;

public sealed class ShimmeringHelper
{
    private readonly Control _associatedObject;
    private readonly RelativePointTransition _originTransition;
    private readonly RelativePointTransition _centerTransition;
    
    private readonly LinearGradientBrush _linearBrush = new()
    {
        StartPoint = new RelativePoint(new (0, 0.5), RelativeUnit.Relative),
        EndPoint = new RelativePoint(new (1, 0.5), RelativeUnit.Relative),

        GradientStops =
        [
            new GradientStop(Avalonia.Media.Color.FromArgb(0, 0, 0, 0), 0),
            new GradientStop(Avalonia.Media.Color.FromArgb(80, 0, 0, 0), 0.25),
            new GradientStop(Avalonia.Media.Color.FromArgb(150, 0, 0, 0), 0.35),
            new GradientStop(Avalonia.Media.Color.FromArgb(255, 0, 0, 0), 0.5),
        ]
    };

    private readonly RadialGradientBrush _radialBrush = new RadialGradientBrush()
    {
        Center = new(new(0, 0), RelativeUnit.Relative),
        GradientOrigin = new(new(0, 0), RelativeUnit.Relative),

        RadiusX = new(0.43, RelativeUnit.Relative),
        RadiusY = new (2, RelativeUnit.Relative),

        GradientStops =
        [
            new GradientStop(Avalonia.Media.Color.FromArgb(20, 0, 0, 0), 0),
            new GradientStop(Avalonia.Media.Color.FromArgb(60, 0, 0, 0), 0.5),
            new GradientStop(Colors.Black, 1),
        ]
    };

    public ShimmeringHelper(Control associatedObject)
    {
        _associatedObject = associatedObject;

        // _originTransition = new()
        // {
        //     Duration = TimeSpan.FromSeconds(5),
        //     Property = RadialGradientBrush.GradientOriginProperty
        // };
        //
        // _centerTransition = new()
        // {
        //     Duration = TimeSpan.FromSeconds(5),
        //     Property = RadialGradientBrush.CenterProperty
        // };

        /*
        _centerAnimation = new()
        {
            PlaybackDirection = PlaybackDirection.Alternate,
            //IterationCount = IterationCount.Infinite,
            IterationCount = new IterationCount(1000),
            Duration = Duration
        };

        var centerBeginnngKeyFrame = new KeyFrame
        {
            Cue = new Cue(0),
        };
        
        centerBeginnngKeyFrame.Setters.Add(new Setter(RadialGradientBrush.CenterProperty, -1));
        centerBeginnngKeyFrame.Setters.Add(new Setter(RadialGradientBrush.CenterProperty, 0.5));

        _centerAnimation.Children.Add(centerBeginnngKeyFrame);
        
        var centerEndKeyFrame = new KeyFrame
        {
            Cue = new Cue(1),
        };
        
        centerEndKeyFrame.Setters.Add(new Setter(RadialGradientBrush.CenterProperty, 1));
        centerEndKeyFrame.Setters.Add(new Setter(RadialGradientBrush.CenterProperty, 0.5));

        _centerAnimation.Children.Add(centerEndKeyFrame);
        
        _originAnimation = new()
        {
            PlaybackDirection = PlaybackDirection.Alternate,
            IterationCount = new IterationCount(1000),
            //IterationCount = IterationCount.Infinite,
            Duration = Duration
        };

        var originBeginnngKeyFrame = new KeyFrame
        {
            Cue = new Cue(0),
        };
        
        originBeginnngKeyFrame.Setters.Add(new Setter(RadialGradientBrush.GradientOriginProperty, -1));
        originBeginnngKeyFrame.Setters.Add(new Setter(RadialGradientBrush.GradientOriginProperty, 0.5));

        _originAnimation.Children.Add(originBeginnngKeyFrame);
        
        var originEndKeyFrame = new KeyFrame
        {
            Cue = new Cue(1),
        };
        
        originEndKeyFrame.Setters.Add(new Setter(RadialGradientBrush.GradientOriginProperty, 1));
        originEndKeyFrame.Setters.Add(new Setter(RadialGradientBrush.GradientOriginProperty, 0.5));

        _originAnimation.Children.Add(originEndKeyFrame);
        */

        _associatedObject.Unloaded += OnUnLoaded;
    }

    ~ShimmeringHelper()
    {
        _associatedObject.Unloaded -= OnUnLoaded;
        OnUnLoaded(null, null);
    }

    private void OnUnLoaded(object sender, RoutedEventArgs e)
    {
        DisposeResources();
    }

    private void DisposeResources()
    {
        StopAnimation();
    }

    private async void StartAnimation()
    {
        if (_associatedObject is Avalonia.Controls.Shapes.Shape shape)
        {
            shape.Fill = _linearBrush;
            shape.Stroke = _linearBrush;
        }
        else if (_associatedObject is TemplatedControl templatedControl)
        {
            templatedControl.Background = _linearBrush;
        }
        
        var _dismissTimer = new DispatcherTimer();
        _dismissTimer.Tick += OnTimerTick;
        
        _dismissTimer.Interval = progressBarUpdateInterval;
        _dismissTimer.Start();

        // _radialBrush.Transitions =
        // [
        //     _centerTransition,
        //     _originTransition
        // ];

        //await _centerAnimation.RunAsync(_radialBrush);
        //await _originAnimation.RunAsync(_radialBrush);

        /*
        ResetRadialBrush();

        const int fps = 24;
        const double frame_interval = 1.0 / fps;
        TimeSpan total = TimeSpan.Zero;

        var modifier = 2 / (fps * Duration.TotalSeconds);

        var timer = new DispatcherTimer();
        
        //timer.Interval = TimeSpan.FromSeconds(frame_interval);
        timer.Interval = Duration;

        bool begin = true;
        
        _radialBrush.Center = new(new(-1, 0.5), RelativeUnit.Relative);
        _radialBrush.GradientOrigin = new(new(-1, 0.5), RelativeUnit.Relative);
        
        _radialBrush.Center = new(new(1, 0.5), RelativeUnit.Relative);
        _radialBrush.GradientOrigin = new(new(1, 0.5), RelativeUnit.Relative);
        */

        /*timer.Tick += (_, _) =>
        {
            if (begin)
            {
                _radialBrush.Center = new(new(1, 0.5), RelativeUnit.Relative);
                _radialBrush.GradientOrigin = new(new(1, 0.5), RelativeUnit.Relative);
                
                begin = false;
            }
            else
            {
                _radialBrush.Center = new(new(-1, 0.5), RelativeUnit.Relative);
                _radialBrush.GradientOrigin = new(new(-1, 0.5), RelativeUnit.Relative);
                
                begin = true;
            }
            
            /*_radialBrush.Center = new(new(_radialBrush.Center.Point.X + modifier, 0.5), RelativeUnit.Relative);
            _radialBrush.GradientOrigin = new(new(_radialBrush.GradientOrigin.Point.X + modifier, 0.5),
                RelativeUnit.Relative);

            _associatedObject.OpacityMask = _radialBrush;
            
            total += timer.Interval;

            if (total >= Duration)
            {
                ResetRadialBrush();
                total = TimeSpan.Zero;
            }
            
            _associatedObject.UpdateLayout();#1#
        };
        
        timer.Start();*/
    }
   
    private const int animationFrames = 60;
    private static readonly TimeSpan progressBarUpdateInterval = TimeSpan.FromSeconds(1.0 / animationFrames);

    private TimeSpan _tempElapsed;
    private void OnTimerTick(object? sender, EventArgs e)
    {
        _tempElapsed += progressBarUpdateInterval;

        _linearBrush.StartPoint = new RelativePoint(new(_tempElapsed / Duration, 0.5), RelativeUnit.Relative);
        
        if (_tempElapsed >= Duration)
        {
            _linearBrush.StartPoint = new RelativePoint(new(0, 0.5), RelativeUnit.Relative);
            _tempElapsed = TimeSpan.Zero;
        }
    }

    private void ResetRadialBrush()
    {
        _radialBrush.Center = new(new(-1, 0.5), RelativeUnit.Relative);
        _radialBrush.GradientOrigin = new(new(-1, 0.5), RelativeUnit.Relative);
    }

    private void StopAnimation()
    {
        _associatedObject.OpacityMask = null;
    }

    #region IsActive

    private bool _isActive = false;

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value)
            {
                return;
            }

            _isActive = value;
            if (_isActive)
            {
                StartAnimation();
            }
            else
            {
                StopAnimation();
            }
        }
    }

    #endregion

    #region Color

    private Color? _color = null;

    /// <summary>
    /// you can use either color or brush but not both, priority for brush
    /// </summary>
    public Color? Color
    {
        get => _color;
        set
        {
            if (_color == value)
            {
                return;
            }

            _color = value;
            //CheckMaskBrushSource();
        }
    }

    #endregion

    #region Brush

    private Brush? _brush = null;

    public Brush? Brush
    {
        get => _brush;
        set
        {
            if (_brush == value)
            {
                return;
            }

            _brush = value;
            //CheckMaskBrushSource();
        }
    }

    #endregion

    #region Duration

    private TimeSpan _duration = TimeSpan.FromSeconds(3);

    public TimeSpan Duration
    {
        get => _duration;
        set
        {
            //timeSpan limitaion of animation Duration by winui
            if (_duration == value || value < TimeSpan.FromMilliseconds(1) || value > TimeSpan.FromDays(24))
            {
                return;
            }

            _duration = value;
            /*
                        if (_animation is not null)
                        {
                            _animation.Duration = value;
                        }*/
        }
    }

    #endregion
}