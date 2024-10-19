using System.Numerics;
using System.Runtime.CompilerServices;
using Avalonia.Animation.Easings;
using Avalonia.Controls.Shapes;
using Avalonia.Labs.Controls.Base;
using Avalonia.Rendering.Composition.Animations;
using Action = System.Action;
using SolidColorBrush = Avalonia.Media.SolidColorBrush;

namespace DailyTracker.Styles;

public sealed class ShimmeringHelper
{
    private readonly Control? _associatedObject;

    // private GradientStop? _stop0;
    // private GradientStop? _stop25;
    // private GradientStop? _stop35;
    // private GradientStop? _stop50;

    private CompositionSolidColorVisual? _gradient;

    //private CompositionMaskBrush _maskBrush;

    //private CompositionVisual _maskVisual;

    //private ScalarKeyFrameAnimation? _animation;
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

        UpdateGradient(compositor);

        var color = Color;
        if (color is null)
        {
            AddColorListeners();
        }

        UpdateColor(color);
        UpdateMaskBrush(compositor);
        UpdateMaskVisual(compositor);
        CreateAnimation(compositor);

        UpdateAnimation();

        _resourcesInitialized = true;
    }

    private void CreateAnimation(Compositor _compositor)
    {
        //_animation = _compositor.CreateScalarKeyFrameAnimation();
        _animation = _compositor.CreateVector3DKeyFrameAnimation();
        _animationEasing = new();
        
        _animation.Duration = TimeSpan.FromSeconds(10);
        _animation.IterationBehavior = AnimationIterationBehavior.Forever;
    }

    private void UpdateMaskVisual(Compositor _compositor)
    {
        
        //_maskVisual = _compositor.CreateSurfaceVisual();
        //var t = _compositor.CreateSolidColorVisual();
        //_maskVisual = _compositor.CreateSolidColorVisual();

        //_maskVisual.Brush = _maskBrush;
        //_maskVisual.OpacityMask = _associatedObject.OpacityMask;

        // if (_associatedObject is not Shape)
        // {
        //     HandleCornerRadiusClip(_associatedObject, _compositor, _maskVisual);
        // }

        //ElementComposition.SetElementChildVisual(_associatedObject, _maskVisual);
    }

    private void UpdateMaskBrush(Compositor _compositor)
    {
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

    private void UpdateGradient(Compositor _compositor)
    {
        _gradient = _compositor.CreateSolidColorVisual();
        _gradient.Color = Colors.Transparent;

        _gradient.OpacityMask = new SolidColorBrush()
        {
            Color = Colors.Green
        };
        
        ElementComposition.SetElementChildVisual(_associatedObject, _gradient);
        // _stop0 = new(Colors.Transparent, 0f);
        // _stop25 = new(Colors.Transparent, 0.25f);
        // _stop35 = new(Colors.Transparent, 0.35f);
        // _stop50 = new(Colors.Transparent, 0.5f);

        // _gradient.GradientStops.Add(_stop0);
        // _gradient.GradientStops.Add(_stop25);
        // _gradient.GradientStops.Add(_stop35);
        // _gradient.GradientStops.Add(_stop50);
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
        _gradient = null;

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

        var gt = _associatedObject.TransformToVisual(_associatedObject)!;
        var p = gt?.GetPoint(new Point(0, 0))!;
        var width = (float)_associatedObject.Bounds.Width;

        var startPoint = ((float)p?.X) / width; // for start point
        var endPoint = 1 - startPoint; // for end point

        //_gradient.StartPoint = new(-startPoint, 0f, RelativeUnit.Relative);
        //_gradient.EndPoint = new(endPoint, 0f, RelativeUnit.Relative);
        _gradient.Offset = new(-width / 2, 0, 0);
        _gradient.Size = new(width / 10, _associatedObject.Bounds.Height);
        
        // if (_associatedObject is not Shape)
        // {
        //     HandleCornerRadiusClip(_associatedObject, compositor, _maskVisual);
        // }

        //_maskVisual.Size = new(width, (float)_associatedObject.Bounds.Height);

        //confirm animation beginning, if removed will need to reset gradien offset in StartAnimation()
        //_animation.InsertKeyFrame(0f, -width / 2, _animationEasing);
        _animation.InsertKeyFrame(0f, new (-width / 2, 0 , 0), _animationEasing);

        //u can just make it width, width * 2 (the difference between animation and actual _maskVisual Width) gives a pause between iterations
        //_animation.InsertKeyFrame(1f, width * 2, _animationEasing);
        _animation.InsertKeyFrame(1f, new (width * 2, 0 , 0), _animationEasing);

        if (IsActive)
        {
            StartAnimation();
        }
    }

    private void StartAnimation()
    {
        //reset GradientOffset
        //_gradient.Offset = new Vector2(-(float)(_associatedObject.ActualWidth / 2f));
        TryCatchAction(() => _gradient?.StartAnimation("Offset", _animation));
    }

    private void StopAnimation()
    {
        //TryCatchAction(() => _gradient?.StopAnimation("Offset.X"));
        //TryCatchAction(() => _animation.Sto);
    }

    /*
    private static void HandleCornerRadiusClip(Control element, Compositor _compositor, SpriteVisual _mask)
    {
        CornerRadius? cornerRadius = element switch
        {
            Control control => control.CornerRadius,
            Grid panel => panel.CornerRadius,
            _ => null
        };

        if (cornerRadius is null)
        {
            return;
        }

        var roundedRectGeometry = GetCompositionPath(element, _compositor, cornerRadius.Value);
        // Set the clip on the mask visual
        _mask.Clip = _compositor.CreateGeometricClip(roundedRectGeometry);
    }
    */

    private void UpdateColor(Color? Default)
    {
        if (_gradient is null)
        {
            return;
        }

        var _color = Default ?? CalculateAlternativeColor(_associatedObject);
        //var _transparent = Avalonia.Media.Color.FromArgb(0, _color.R, _color.G, _color.B);

        _gradient.Color = _color;
        // _stop0.Color = _stop50.Color = _transparent;
        // _stop25.Color = _stop35.Color = _color;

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
    }

    /*
    private static CompositionPathGeometry GetCompositionPath(FrameworkElement element, Compositor _compositor, CornerRadius cornerRadius)
    {
        var topLeftRadius = (float)cornerRadius.TopLeft;
        var topRightRadius = (float)cornerRadius.TopRight;
        var bottomRightRadius = (float)cornerRadius.BottomRight;
        var bottomLeftRadius = (float)cornerRadius.BottomLeft;
        var width = element.ActualWidth;
        var height = element.ActualHeight;

        //ChatGPT Generated
        // Create a rounded rectangle geometry for clipping
        var roundedRectGeometry = _compositor.CreatePathGeometry();
        var pathBuilder = new CanvasPathBuilder(null);

        // Start at the top-left corner
        pathBuilder.BeginFigure(new Vector2(topLeftRadius, 0));

        // Draw the top edge
        pathBuilder.AddLine(new Vector2((float)width - topRightRadius, 0));

        // Draw the top-right corner arc
        pathBuilder.AddArc(new Vector2((float)width, topRightRadius), topRightRadius, topRightRadius, 90, CanvasSweepDirection.Clockwise, CanvasArcSize.Small);

        // Draw the right edge
        pathBuilder.AddLine(new Vector2((float)width, (float)height - bottomRightRadius));

        // Draw the bottom-right corner arc
        pathBuilder.AddArc(new Vector2((float)width - bottomRightRadius, (float)height), bottomRightRadius, bottomRightRadius, 0, CanvasSweepDirection.Clockwise, CanvasArcSize.Small);

        // Draw the bottom edge
        pathBuilder.AddLine(new Vector2(bottomLeftRadius, (float)height));

        // Draw the bottom-left corner arc
        pathBuilder.AddArc(new Vector2(0, (float)height - bottomLeftRadius), bottomLeftRadius, bottomLeftRadius, 270, CanvasSweepDirection.Clockwise, CanvasArcSize.Small);

        // Draw the left edge
        pathBuilder.AddLine(new Vector2(0, topLeftRadius));

        // Draw the top-left corner arc
        pathBuilder.AddArc(new Vector2(topLeftRadius, 0), topLeftRadius, topLeftRadius, 180, CanvasSweepDirection.Clockwise, CanvasArcSize.Small);

        // Close the figure
        pathBuilder.EndFigure(CanvasFigureLoop.Closed);

        var source = Geometry..CreatePath(pathBuilder);
        var composePath = new CompositionPath(source);
        roundedRectGeometry.Path = composePath;

        return roundedRectGeometry;
    }
    */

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
            UpdateColor(value);

            if (value is null)
            {
                AddColorListeners();
            }
        }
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
            UpdateColor(null);
        }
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
                //_animation.Duration = value;
            }
        }
    }

    #endregion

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
}