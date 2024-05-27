using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Threading;
using SkiaSharp;

namespace DailyTracker.Controls;

public enum AcrylicBackgroundSource
{
    HostBackdrop = 0,
    Backdrop = 1
}

/*
public class AcrylicBlur : ContentControl
{
    private static readonly ImmutableExperimentalAcrylicMaterial DefaultAcrylicMaterial = (ImmutableExperimentalAcrylicMaterial) new ExperimentalAcrylicMaterial()
    {
        MaterialOpacity = 0.1,
        TintColor = new Color(255, 7, 7, 7),
        TintOpacity = 1,
        PlatformTransparencyCompensationLevel = 0
    }.ToImmutable();

    public static readonly StyledProperty<ExperimentalAcrylicMaterial?> MaterialProperty =
        AvaloniaProperty.Register<AcrylicBlur, ExperimentalAcrylicMaterial?>(nameof(Material));

    public ExperimentalAcrylicMaterial? Material
    {
        get => GetValue(MaterialProperty);
        set => SetValue(MaterialProperty, value);
    }

    public static readonly StyledProperty<int> BlurProperty = AvaloniaProperty.Register<AcrylicBlur, int>(nameof(Blur));

    public int Blur
    {
        get => GetValue(BlurProperty);
        set => SetValue(BlurProperty, value);
    }

    static AcrylicBlur()
    {
        AffectsRender<AcrylicBlur>(MaterialProperty);
        AffectsRender<AcrylicBlur>(BlurProperty);
    }

    public override void Render(DrawingContext context)
    {
        var mat = Material != null ? (ImmutableExperimentalAcrylicMaterial) Material.ToImmutable() : DefaultAcrylicMaterial;
        context.Custom(new AcrylicBlurRenderOperation(this, mat, Blur, new Rect(default, Bounds.Size)));
    }
}

public class AcrylicBlurRenderOperation : ICustomDrawOperation
{
    private static SKShader? _acrylicNoiseShader;

    private readonly AcrylicBlur _acrylicBlur;
    private readonly ImmutableExperimentalAcrylicMaterial _material;
    private readonly int _blur;
    private readonly Rect _bounds;
    private SKImage? _backgroundSnapshot;
    private bool _disposed;

    public AcrylicBlurRenderOperation(AcrylicBlur acrylicBlur, ImmutableExperimentalAcrylicMaterial material, int blur, Rect bounds)
    {
        _acrylicBlur = acrylicBlur;
        _material = material;
        _blur = blur;
        _bounds = bounds;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _backgroundSnapshot?.Dispose();
        _disposed = true;
    }

    public bool HitTest(Point p) => _bounds.Contains(p);

    static SKColorFilter CreateAlphaColorFilter(double opacity)
    {
        if (opacity > 1)
            opacity = 1;
        byte[] c = new byte[256];
        byte[] a = new byte[256];
        for (int i = 0; i < 256; i++)
        {
            c[i] = (byte) i;
            a[i] = (byte) (i * opacity);
        }

        return SKColorFilter.CreateTable(a, c, c, c);
    }

    public void Render(ImmediateDrawingContext context)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(AcrylicBlurRenderOperation));

        ISkiaSharpApiLeaseFeature? leaseFeature = context.PlatformImpl.GetFeature<ISkiaSharpApiLeaseFeature>();
        if (leaseFeature == null)
            return;
        using ISkiaSharpApiLease lease = leaseFeature.Lease();

        if (!lease.SkCanvas.TotalMatrix.TryInvert(out SKMatrix currentInvertedTransform) || lease.SkSurface == null)
            return;

        if (lease.SkCanvas.GetLocalClipBounds(out SKRect bounds) && !bounds.Contains(SKRect.Create(bounds.Left, bounds.Top, (float) _acrylicBlur.Bounds.Width, (float) _acrylicBlur.Bounds.Height)))
        {
            Dispatcher.UIThread.Invoke(() => _acrylicBlur.InvalidateVisual());
        }
        else
        {
            _backgroundSnapshot?.Dispose();
            _backgroundSnapshot = lease.SkSurface.Snapshot();
        }
        
        _backgroundSnapshot ??= lease.SkSurface.Snapshot();
        using SKShader? backdropShader = SKShader.CreateImage(_backgroundSnapshot, SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, currentInvertedTransform);
        using SKSurface? blurred = SKSurface.Create(
            lease.GrContext,
            false,
            new SKImageInfo((int) Math.Ceiling(_bounds.Width), (int) Math.Ceiling(_bounds.Height), SKImageInfo.PlatformColorType, SKAlphaType.Premul)
        );
        using (SKImageFilter? filter = SKImageFilter.CreateBlur(_blur, _blur, SKShaderTileMode.Clamp))
        using (SKPaint blurPaint = new SKPaint {Shader = backdropShader, ImageFilter = filter})
        {
            blurred.Canvas.DrawRect(0, 0, (float) _bounds.Width, (float) _bounds.Height, blurPaint);

            using (SKImage? blurSnap = blurred.Snapshot())
            using (SKShader? blurSnapShader = SKShader.CreateImage(blurSnap))
            using (SKPaint blurSnapPaint = new SKPaint {Shader = blurSnapShader, IsAntialias = true})
            {
                // Rendering twice to reduce opacity
                lease.SkCanvas.DrawRect(0, 0, (float) _bounds.Width, (float) _bounds.Height, blurSnapPaint);
                lease.SkCanvas.DrawRect(0, 0, (float) _bounds.Width, (float) _bounds.Height, blurSnapPaint);
            }

            //return;
            using SKPaint acrylliPaint = new SKPaint();
            acrylliPaint.IsAntialias = true;

            double opacity = 1;

            const double noiseOpacity = 0.0225;

            Color tintColor = _material.TintColor;
            SKColor tint = new SKColor(tintColor.R, tintColor.G, tintColor.B, tintColor.A);

            if (_acrylicNoiseShader == null)
            {
                using Stream? stream = typeof(SkiaPlatform).Assembly.GetManifestResourceStream("Avalonia.Skia.Assets.NoiseAsset_256X256_PNG.png");
                using SKBitmap? bitmap = SKBitmap.Decode(stream);
                _acrylicNoiseShader = SKShader.CreateBitmap(bitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat).WithColorFilter(CreateAlphaColorFilter(noiseOpacity));
            }

            using (SKShader? backdrop = SKShader.CreateColor(new SKColor(_material.MaterialColor.R, _material.MaterialColor.G, _material.MaterialColor.B, _material.MaterialColor.A)))
            using (SKShader? tintShader = SKShader.CreateColor(tint))
            using (SKShader? effectiveTint = SKShader.CreateCompose(backdrop, tintShader))
            using (SKShader? compose = SKShader.CreateCompose(effectiveTint, _acrylicNoiseShader))
            {
                acrylliPaint.Shader = compose;
                acrylliPaint.IsAntialias = true;
                lease.SkCanvas.DrawRect(0, 0, (float) _bounds.Width, (float) _bounds.Height, acrylliPaint);
            }
        }
    }

    public Rect Bounds => _bounds.Inflate(4);

    public bool Equals(ICustomDrawOperation? other)
    {
        return other is AcrylicBlurRenderOperation op && op._bounds == _bounds && op._material.Equals(_material);
    }
}

public sealed class AcrylicBrush : Avalonia.Media.Effect
{
    /// <summary>
    /// The <see cref="EffectSetter{T}"/> instance in use to set the blur amount
    /// </summary>
    /// <remarks>This is only set when <see cref="BackgroundSource"/> is <see cref="AcrylicBackgroundSource.Backdrop"/></remarks>
    private EffectSetter<float>? blurAmountSetter;

    /// <summary>
    /// The <see cref="EffectSetter{T}"/> instance in use to set the tint color
    /// </summary>
    private EffectSetter<Color>? tintColorSetter;

    /// <summary>
    /// The <see cref="EffectSetter{T}"/> instance in use to set the tint mix amount
    /// </summary>
    private EffectSetter<float>? tintOpacitySetter;

    /// <summary>
    /// Gets or sets the background source mode for the effect (the default is <see cref="AcrylicBackgroundSource.Backdrop"/>).
    /// </summary>
    public AcrylicBackgroundSource BackgroundSource
    {
        get => (AcrylicBackgroundSource)GetValue(BackgroundSourceProperty);
        set => SetValue(BackgroundSourceProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="BackgroundSource"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BackgroundSourceProperty = DependencyProperty.Register(
        nameof(BackgroundSource),
        typeof(AcrylicBackgroundSource),
        typeof(AcrylicBrush),
        new PropertyMetadata(AcrylicBackgroundSource.Backdrop, OnSourcePropertyChanged));

    /// <summary>
    /// Updates the UI when <see cref="BackgroundSource"/> changes
    /// </summary>
    /// <param name="d">The current <see cref="AcrylicBrush"/> instance</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance for <see cref="BackgroundSourceProperty"/></param>
    private static void OnSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AcrylicBrush brush &&
            brush.CompositionBrush != null)
        {
            brush.OnDisconnected();
            brush.OnConnected();
        }
    }

    /// <summary>
    /// Gets or sets the blur amount for the effect (must be a positive value)
    /// </summary>
    /// <remarks>This property is ignored when the active mode is <see cref="AcrylicBackgroundSource.HostBackdrop"/></remarks>
    public double BlurAmount
    {
        get => (double)GetValue(BlurAmountProperty);
        set => SetValue(BlurAmountProperty, Math.Max(value, 0));
    }

    /// <summary>
    /// Identifies the <see cref="BlurAmount"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BlurAmountProperty = DependencyProperty.Register(
        nameof(BlurAmount),
        typeof(double),
        typeof(AcrylicBrush),
        new PropertyMetadata(0.0, OnBlurAmountPropertyChanged));

    /// <summary>
    /// Updates the UI when <see cref="BackgroundSource"/> changes
    /// </summary>
    /// <param name="d">The current <see cref="AcrylicBrush"/> instance</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance for <see cref="BackgroundSourceProperty"/></param>
    private static void OnBlurAmountPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AcrylicBrush brush &&
            brush.BackgroundSource != AcrylicBackgroundSource.HostBackdrop && // Blur is fixed by OS when using HostBackdrop source.
            brush.CompositionBrush is CompositionBrush target)
        {
            brush.blurAmountSetter?.Invoke(target, (float)(double)e.NewValue);
        }
    }

    /// <summary>
    /// Gets or sets the tint for the effect
    /// </summary>
    public Color TintColor
    {
        get => (Color)GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="TintColor"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TintColorProperty = DependencyProperty.Register(
        nameof(TintColor),
        typeof(Color),
        typeof(AcrylicBrush),
        new PropertyMetadata(default(Color), OnTintColorPropertyChanged));

    /// <summary>
    /// Updates the UI when <see cref="TintColor"/> changes
    /// </summary>
    /// <param name="d">The current <see cref="AcrylicBrush"/> instance</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance for <see cref="TintColorProperty"/></param>
    private static void OnTintColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AcrylicBrush brush &&
            brush.CompositionBrush is CompositionBrush target)
        {
            brush.tintColorSetter?.Invoke(target, (Color)e.NewValue);
        }
    }

    /// <summary>
    /// Gets or sets the tint opacity factor for the effect (default is 0.5, must be in the [0, 1] range)
    /// </summary>
    public double TintOpacity
    {
        get => (double)GetValue(TintOpacityProperty);
        set => SetValue(TintOpacityProperty, Math.Clamp(value, 0, 1));
    }

    /// <summary>
    /// Identifies the <see cref="TintOpacity"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TintOpacityProperty = DependencyProperty.Register(
        nameof(TintOpacity),
        typeof(double),
        typeof(AcrylicBrush),
        new PropertyMetadata(0.5, OnTintOpacityPropertyChanged));

    /// <summary>
    /// Updates the UI when <see cref="TintOpacity"/> changes
    /// </summary>
    /// <param name="d">The current <see cref="AcrylicBrush"/> instance</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance for <see cref="TintOpacityProperty"/></param>
    private static void OnTintOpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AcrylicBrush brush &&
            brush.CompositionBrush is CompositionBrush target)
        {
            brush.tintOpacitySetter?.Invoke(target, (float)(double)e.NewValue);
        }
    }

    /// <summary>
    /// Gets or sets the <see cref="Uri"/> for the texture to use
    /// </summary>
    public Uri TextureUri
    {
        get => (Uri)GetValue(TextureUriProperty);
        set => SetValue(TextureUriProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="TextureUri"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextureUriProperty = DependencyProperty.Register(
        nameof(TextureUri),
        typeof(Uri),
        typeof(AcrylicBrush),
        new PropertyMetadata(default, OnTextureUriPropertyChanged));

    /// <summary>
    /// Updates the UI when <see cref="TextureUri"/> changes
    /// </summary>
    /// <param name="d">The current <see cref="AcrylicBrush"/> instance</param>
    /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance for <see cref="TextureUriProperty"/></param>
    private static void OnTextureUriPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AcrylicBrush brush &&
            brush.CompositionBrush != null)
        {
            brush.OnDisconnected();
            brush.OnConnected();
        }
    }

    /// <inheritdoc/>
    protected override PipelineBuilder OnPipelineRequested()
    {
        return BackgroundSource switch
        {
            AcrylicBackgroundSource.Backdrop or AcrylicBackgroundSource.HostBackdrop => PipelineBuilder.FromBackdropAcrylic(
                                TintColor,
                                out this.tintColorSetter,
                                (float)TintOpacity,
                                out this.tintOpacitySetter,
                                (float)BlurAmount,
                                out blurAmountSetter,
                                TextureUri),
            _ => throw new ArgumentOutOfRangeException(nameof(BackgroundSource), $"Invalid acrylic source: {BackgroundSource}"),
        };
    }
}
*/

/// <summary>
/// Loading control allows to show an loading animation with some xaml in it.
/// </summary>
public partial class Loading
{
    /// <summary>
    /// Identifies the <see cref="IsLoading"/> dependency property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLoadingProperty = AvaloniaProperty.Register<Loading, bool>(nameof(IsLoading));

    /// <summary>
    /// Gets or sets a value indicating whether the control is in the loading state.
    /// </summary>
    /// <remarks>Set this to true to show the Loading control, false to hide the control.</remarks>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    private void IsLoadingPropertyChanged()
    {
        Update();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        HandleIsLoadingChanged(change.Property);
        base.OnPropertyChanged(change);
    }

    private void HandleIsLoadingChanged(AvaloniaProperty property)
    {
        if (property != IsLoadingProperty)
        {
            return;
        }

        IsLoadingPropertyChanged();
    }
}