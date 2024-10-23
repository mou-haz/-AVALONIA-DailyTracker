using System.Numerics;
using System.Runtime.CompilerServices;
using Avalonia.Animation.Easings;
using Avalonia.Controls.Shapes;
using Avalonia.Labs.Controls.Base;
using Avalonia.Media.Immutable;
using Avalonia.Platform;
using Avalonia.Rendering.Composition.Animations;
using SkiaSharp;
using Action = System.Action;
using RelativePoint = Avalonia.RelativePoint;
using SolidColorBrush = Avalonia.Media.SolidColorBrush;

namespace DailyTracker.Styles;

public sealed class ShimmeringHelper
{
    private readonly Control? _associatedObject;

    private CompositionCustomVisual _maskBrush;

    private TestCustomGradientVisual? _gradientVisual;

    private CompositionVisual _maskVisual;

    private Vector3DKeyFrameAnimation _animation;

    private LinearEasing? _animationEasing;

    private Compositor? compositor;

    public ShimmeringHelper(Control associatedObject)
    {
        _associatedObject = associatedObject;
        _colorSourceProperty = GetColorSourceProperty();

        if (_associatedObject.IsLoaded)
        {
            OnLoaded(null, null);
        }

        _associatedObject.Loaded += OnLoaded;
        _associatedObject.SizeChanged += OnSizeChanged;
        _associatedObject.Unloaded += OnUnLoaded;
    }

    ~ShimmeringHelper()
    {
        _associatedObject.Loaded -= OnLoaded;
        _associatedObject.SizeChanged -= OnSizeChanged;
        _associatedObject.Unloaded -= OnUnLoaded;
        OnUnLoaded(null, null);
    }

    private bool _resourcesInitialized;

    private void InitializeResources()
    {
        if (_resourcesInitialized)
        {
            return;
        }

        compositor = ElementComposition.GetElementVisual(_associatedObject).Compositor;
        _gradientVisual = new();

        var color = Color;
        if (color is null)
        {
            AddColorListeners();
        }

        UpdateGradientColor(color);

        UpdateMaskBrush(compositor);
        UpdateMaskVisual(compositor);
        CreateAnimation(compositor);

        UpdateAnimation();

        _resourcesInitialized = true;
    }

    private void CreateAnimation(Compositor _compositor)
    {
        _animation = _compositor.CreateVector3DKeyFrameAnimation();
        _animationEasing = new();

        _animation.Duration = Duration;
        _animation.IterationBehavior = AnimationIterationBehavior.Forever;
    }

    private void UpdateMaskVisual(Compositor _compositor)
    {
        var newVisual = _compositor.CreateContainerVisual();

        _maskVisual = newVisual;
        _maskVisual.ClipToBounds = true;
        _maskVisual.Opacity = 1;

        //_maskVisual = _compositor.CreateCustomVisual(new CustomVisualHandler());
        //_maskVisual.ClipToBounds = true;

        // var t = _compositor.CreateSurfaceVisual();
        // t.Surface = _compositor.Surf

        /*var newVisual = _compositor.CreateSolidColorVisual();
        newVisual.Color = Colors.Green;

        _maskVisual = newVisual;
        //var t = _compositor.CreateSolidColorVisual();
        //_maskVisual = _compositor.CreateSolidColorVisual();

        //_maskVisual.Brush = _maskBrush;
        //_maskVisual.OpacityMask = _associatedObject.OpacityMask;

        // if (_associatedObject is not Shape)
        // {
        //     HandleCornerRadiusClip(_associatedObject, _compositor, _maskVisual);
        // }
*/
        //ElementComposition.SetElementChildVisual(_associatedObject, _maskVisual);
    }

    private CompositionSolidColorVisual testChild;

    private void UpdateMaskBrush(Compositor _compositor)
    {
        var t = _compositor.CreateCustomVisual(_gradientVisual);
        _maskBrush = t;
        _maskBrush.OpacityMask = _associatedObject.OpacityMask;
        _maskBrush.ClipToBounds = true;

        ElementComposition.SetElementChildVisual(_associatedObject, _maskBrush);
        // try
        // {
        //     ElementComposition.SetElementChildVisual(_associatedObject, _maskBrush);
        // }
        // catch (Exception ex)
        // {
        //     
        // }
        //_maskBrush = _compositor.CreateMaskBrush();
        //_maskBrush.Source = _gradient;

        // TryCatchAction(() =>
        // {
        //     if (_associatedObject is Shape shape)
        //     {
        //         _maskBrush.Mask = shape.GetAlphaMask();
        //     }
        // });
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        TryCatchAction(InitializeResources);
    }

    private void OnUnLoaded(object sender, RoutedEventArgs e)
    {
        TryCatchAction(DisposeResources);
    }

    private void DisposeResources()
    {
        if (!_resourcesInitialized)
        {
            return;
        }

        StopAnimation();

        //_maskVisual.Dispose();
        //_maskVisual = null;

        // _maskBrush.Mask?.Dispose();
        // _maskBrush.Dispose();
        // _maskBrush = null;

        //_animation.Dispose();
        _animation = null;

        _resourcesInitialized = false;
    }

    private void OnSizeChanged(object sender, RoutedEventArgs e)
    {
        if (CheckResourcesInitialization())
        {
            UpdateAnimation();
        }
    }

    private bool CheckResourcesInitialization()
    {
        if (_resourcesInitialized)
        {
            return true;
        }

        if (!_associatedObject.IsLoaded)
        {
            return false;
        }

        InitializeResources();
        return true;
    }

    private void UpdateAnimation()
    {
        StopAnimation();

        if (_associatedObject is TemplatedControl templatedControl)
        {
            HandleCornerRadiusClip(templatedControl);
        }

        var width = _associatedObject.Bounds.Width;

        //_maskVisual.Offset = new(-width / 5, 0, 0);
        _maskVisual.Size = new(width, _associatedObject.Bounds.Height);

        //_maskBrush.Offset = new(-width / 5, 0, 0);
        _maskBrush.Size = new(width, _associatedObject.Bounds.Height);

        //testChild.Offset = new(-width / 5, 0, 0);
        //testChild.Size = new(width / 5, _associatedObject.Bounds.Height);

        // var testVisual = compositor.CreateSolidColorVisual();
        // testVisual.Color = Colors.Violet;
        // testVisual.Size = _maskVisual.Size;
        // ElementComposition.SetElementChildVisual(_associatedObject, testVisual);
        // if (_associatedObject is not Shape)
        // {
        //     HandleCornerRadiusClip(_associatedObject, compositor, _maskVisual);
        // }

        //_maskVisual.Size = new(width, _associatedObject.Bounds.Height);

        //confirm animation beginning, if removed will need to reset gradien offset in StartAnimation()
        //_animation.InsertKeyFrame(0f, -width / 2, _animationEasing);
        _animation.InsertKeyFrame(0f, new(-width / 2, 0, 0), _animationEasing);
        //_animation2.InsertKeyFrame(0f, -0.25f, _animationEasing);

        //u can just make it width, width * 2 (the difference between animation and actual _maskVisual Width) gives a pause between iterations
        //_animation.InsertKeyFrame(1f, width * 2, _animationEasing);
        _animation.InsertKeyFrame(1f, new(width * 2, 0, 0), _animationEasing);
        //_animation2.InsertKeyFrame(0f, 1.25f, _animationEasing);

        if (IsActive)
        {
            StartAnimation();
        }
    }

    private void StartAnimation()
    {

        //reset GradientOffset
        //_gradient.Offset = new Vector2(-(_associatedObject.ActualWidth / 2f));
        TryCatchAction(() => _maskBrush?.StartAnimation("Offset", _animation));

        /*
        double minOffset = -0.2;
        double maxOffset = 1.2;
        TimeSpan duration = Duration;
        TimeSpan updateInterval = TimeSpan.FromSeconds(1 / 60f);

        var updateCounts = duration / updateInterval;

        var _timer = new DispatcherTimer
        {
            Interval = updateInterval
        };

        _timer.Tick += (sender, e) =>
        {
            var msg = _gradientVisual.Progress > maxOffset
                ? minOffset
                : _gradientVisual.Progress + (maxOffset - minOffset) / updateCounts;

            _gradientVisual.Progress = msg;
            _associatedObject.InvalidateVisual();
        };
        _timer.Start();*/
    }

    private void StopAnimation()
    {
        //TryCatchAction(() => _gradient?.StopAnimation("Offset.X"));
        //TryCatchAction(() => _animation.Sto);
    }

    #region IsActive

    private bool _isActive;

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

            if (!_resourcesInitialized)
            {
                return;
            }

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

    private Color? _color;

    public Color? Color
    {
        get => _color;
        set
        {
            if (_color == value)
            {
                return;
            }

            if (_color is null)
            {
                RemoveColorListeners();
            }

            _color = value;
            UpdateGradientColor(value);

            if (value is null)
            {
                AddColorListeners();
            }
        }
    }

    private void UpdateGradientColor(Color? value)
    {
        if (_associatedObject is null || _gradientVisual is null)
        {
            return;
        }

        var newColor = value ?? CalculateAlternativeColor(_associatedObject);

        _gradientVisual.UpdateGradient(newColor);
    }

    private AvaloniaProperty<IBrush?>? GetColorSourceProperty() =>
        (_associatedObject switch
        {
            TemplatedControl => TemplatedControl.BackgroundProperty,
            Shape => Shape.FillProperty,
            TextBlock => TextBlock.ForegroundProperty,
            _ => null
        });

    private readonly AvaloniaProperty<IBrush?>? _colorSourceProperty;

    private void RemoveColorListeners()
    {
        if (_associatedObject is null)
        {
            return;
        }

        _associatedObject.PropertyChanged -= OnColorSourceChanged;
    }

    private void AddColorListeners()
    {
        if (_associatedObject is null)
        {
            return;
        }

        _associatedObject.PropertyChanged += OnColorSourceChanged;
    }

    private void OnColorSourceChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == _colorSourceProperty)
        {
            UpdateGradientColor(e.NewValue as Color?);
        }
    }

    static Color CalculateAlternativeColor(Control element)
    {
        var _color = element switch
        {
            TemplatedControl { Background: SolidColorBrush brush } => brush.Color,
            Shape { Fill: SolidColorBrush brush } => brush.Color,
            TextBlock { Foreground: SolidColorBrush brush } => brush.Color,
            _ => Colors.DarkGray
        };

        HSLColor hslColor = _color;
        hslColor.Luminosity *= 1.3;
        _color = hslColor;
        return _color;
    }

    #endregion

    #region Duration

    private TimeSpan _duration = TimeSpan.FromSeconds(1);

    public TimeSpan Duration
    {
        get => _duration;
        set
        {
            //timeSpan limitaion of animation Duration by winui
            if (_duration == value || _duration < TimeSpan.FromMilliseconds(1) || _duration > TimeSpan.FromDays(24))
            {
                return;
            }

            _duration = value;

            if (_animation is not null)
            {
                _animation.Duration = value;
            }
        }
    }

    #endregion

    private static void HandleCornerRadiusClip(Control element)
    {
        var clip = element switch
        {
            TemplatedControl templatedControl => GetCompositionPath(templatedControl),
            Shape shape => shape.DefiningGeometry,
            _ => null
        };

        element.Clip = clip;
    }

    private static Geometry GetCompositionPath(TemplatedControl element)
    {
        var width = element.Bounds.Width;
        var height = element.Bounds.Height;

        if (width == 0 || height == 0) return null; // Avoid zero-sized elements.

        var cornerRadius = element.CornerRadius;

        var topLeftRadius = cornerRadius.TopLeft;
        var topRightRadius = cornerRadius.TopRight;
        var bottomRightRadius = cornerRadius.BottomRight;
        var bottomLeftRadius = cornerRadius.BottomLeft;

        var geometry = new StreamGeometry();

        var pathBuilderContext = geometry.Open();
        try
        {
            // Start top-left corner
            pathBuilderContext.BeginFigure(new Point(topLeftRadius, 0), true);

            // Top edge
            pathBuilderContext.LineTo(new Point(width - topRightRadius, 0));
            pathBuilderContext.ArcTo(
                new Point(width, topRightRadius),
                new Size(topRightRadius, topRightRadius),
                0,
                false,
                SweepDirection.Clockwise);

            // Right edge
            pathBuilderContext.LineTo(new Point(width, height - bottomRightRadius));
            pathBuilderContext.ArcTo(
                new Point(width - bottomRightRadius, height),
                new Size(bottomRightRadius, bottomRightRadius),
                0, false, SweepDirection.Clockwise);

            // Bottom edge
            pathBuilderContext.LineTo(new Point(bottomLeftRadius, height));
            pathBuilderContext.ArcTo(new Point(0, height - bottomLeftRadius),
                new Size(bottomLeftRadius, bottomLeftRadius),
                0, false, SweepDirection.Clockwise);

            // Left edge
            pathBuilderContext.LineTo(new Point(0, topLeftRadius));
            pathBuilderContext.ArcTo(new Point(topLeftRadius, 0),
                new Size(topLeftRadius, topLeftRadius),
                0, false, SweepDirection.Clockwise);

            pathBuilderContext.EndFigure(true);
        }
        finally
        {
            pathBuilderContext.Dispose();
        }

        return geometry;
    }

    private static void TryCatchAction(Action action, [CallerMemberName] string? descrption = null,
        [CallerLineNumber] int lineNumer = 0)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[ShimmeringHelper] \n line : {lineNumer} \n element {descrption} :: {ex.GetExceptionDescription()}");
        }
    }

    private sealed class TestCustomGradientVisual() : CompositionCustomVisualHandler
    {
        private ImmutableLinearGradientBrush? _gradient;

        public void UpdateGradient(Color color)
        {
            var transparent = Avalonia.Media.Color.FromArgb(0, color.R, color.G, color.B);

            IReadOnlyList<ImmutableGradientStop> stops =
            [
                new(0, transparent),
                new(0.25, color),
                new(0.35, color),
                new(0.5, transparent),
            ];

            _gradient = new(stops,
                startPoint: new RelativePoint(0, 0, RelativeUnit.Relative),
                endPoint: new(1, 0, RelativeUnit.Relative));
        }

        public override void OnRender(ImmediateDrawingContext drawingContext)
        {
            // Draw the rectangle within the clipped region
            //clip at control itself?
            drawingContext.DrawRectangle(_gradient,
                null,
                new Rect(0, 0, EffectiveSize.X, EffectiveSize.Y));
        }
    }
}