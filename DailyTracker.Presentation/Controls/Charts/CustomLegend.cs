using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel.Events;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.SKCharts;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.VisualElements;
using SkiaSharp;
using RectangleGeometry = LiveChartsCore.SkiaSharpView.Drawing.Geometries.RectangleGeometry;

namespace DailyTracker.Controls;

public class CustomLegend : IChartLegend<SkiaSharpDrawingContext>
{
    private static readonly int s_zIndex = 10050;
    private readonly StackPanel<RoundedRectangleGeometry, SkiaSharpDrawingContext> _stackPanel = new();
    //private readonly StackPanel<RoundedRectangleGeometry, SkiaSharpDrawingContext> _stackPanel = new();
    private readonly SolidColorPaint _fontPaint = new(/*new SKColor(30, 20, 30)*/SKColors.Beige)
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold),
        ZIndex = s_zIndex + 1
    };

    public void Draw(Chart<SkiaSharpDrawingContext> chart)
    {
        var legendPosition = chart.GetLegendPosition();

        _stackPanel.X = legendPosition.X;
        _stackPanel.Y = legendPosition.Y;

        chart.AddVisual(_stackPanel);
        
        if (chart.LegendPosition == LegendPosition.Hidden)
        {
            chart.RemoveVisual(_stackPanel);
        }
    }

    public LvcSize Measure(Chart<SkiaSharpDrawingContext> chart)
    {
        _stackPanel.Orientation = ContainerOrientation.Vertical;
        _stackPanel.MaxWidth = double.MaxValue;
        _stackPanel.MaxHeight = chart.ControlSize.Height;

        // clear the previous elements.
        foreach (var visual in _stackPanel.Children.ToArray())
        {
            _ = _stackPanel.Children.Remove(visual);
            chart.RemoveVisual(visual);
        }

        var theme = LiveCharts.DefaultSettings.GetTheme<SkiaSharpDrawingContext>();

        foreach (var series in chart.Series.Where(x => x.IsVisibleAtLegend))
        {
            var panel = new StackPanel<RectangleGeometry, SkiaSharpDrawingContext>
            {
                Padding = new Padding(12, 6),
                VerticalAlignment = Align.Middle,
                HorizontalAlignment = Align.Middle,
                Children =
                {
                    new SVGVisual
                    {
                        Path = SKPath.ParseSvgPathData(SVGPoints.Pin),
                        Width = 25,
                        Height = 25,
                        ClippingMode = ClipMode.None, // required on legends 
                        Fill = new SolidColorPaint(theme.GetSeriesColor(series).AsSKColor())
                        {
                            ZIndex = s_zIndex + 1
                        }
                    },
                    new LabelVisual
                    {
                        Text = series.Name ?? string.Empty,
                        Paint = _fontPaint,
                        TextSize = 15,
                        ClippingMode = ClipMode.None, // required on legends 
                        Padding = new Padding(8, 0, 0, 0),
                        VerticalAlignment = Align.Start,
                        HorizontalAlignment = Align.Start
                    }
                }
            };

            panel.PointerDown += GetPointerDownHandler(series);
            _stackPanel.Children.Add(panel);
        }

        return _stackPanel.Measure(chart);
    }

    private static VisualElementHandler<SkiaSharpDrawingContext> GetPointerDownHandler(
        IChartSeries<SkiaSharpDrawingContext> series)
    {
        return (visual, args) =>
        {
            series.IsVisible = !series.IsVisible;
        };
    }
}
/*
public class ScrollableStackPanel<TBackgroundGeometry, TDrawingContext> : StackPanel<TBackgroundGeometry, TDrawingContext>
    where TBackgroundGeometry : ISizedGeometry<TDrawingContext>, new()
    where TDrawingContext : DrawingContext
  {
    
    /// <inheritdoc cref="M:LiveChartsCore.VisualElements.VisualElement`1.Measure(LiveChartsCore.Chart{`0})" />
    public override LvcSize Measure(Chart<TDrawingContext> chart)
    {
      float xl = Padding.Left;
      float yl = Padding.Top;
      float rowHeight = -1f;
      float columnWidth = -1f;
      float num1 = 0.0f;
      float num2 = 0.0f;
      
      List<MeasureResult> line = [];
      foreach (VisualElement<TDrawingContext> child in Children)
      {
        LvcSize size = child.Measure(chart);
        if (Orientation == ContainerOrientation.Horizontal)
        {
          if (xl + (double) size.Width > MaxWidth)
          {
            LvcSize lvcSize = alignCurrentLine();
            xl = Padding.Left;
            yl += lvcSize.Height;
            rowHeight = -1f;
          }
          if (rowHeight < (double) size.Height)
            rowHeight = size.Height;
          child.X = xl;
          xl += size.Width;
        }
        else
        {
          if (yl + (double) size.Height > MaxHeight)
          {
            LvcSize lvcSize = alignCurrentLine();
            yl = Padding.Top;
            xl += lvcSize.Width;
            columnWidth = -1f;
          }
          if (columnWidth < (double) size.Width)
            columnWidth = size.Width;
          child._y = yl;
          yl += size.Height;
        }
        if (xl > (double) num1)
          num1 = xl;
        if (yl > (double) num2)
          num2 = yl;
        line.Add(new StackPanel<TBackgroundGeometry, TDrawingContext>.MeasureResult(child, size));
      }
      if (line.Count > 0)
      {
        LvcSize lvcSize = alignCurrentLine();
        if (Orientation == ContainerOrientation.Horizontal)
          yl += lvcSize.Height;
        else
          xl += lvcSize.Width;
        if (xl > (double) num1)
          num1 = xl;
        if (yl > (double) num2)
          num2 = yl;
      }
      return new LvcSize(num1 + Padding.Right, num2 + Padding.Bottom);

      LvcSize alignCurrentLine()
      {
        float width1 = -1f;
        float height1 = -1f;
        foreach (StackPanel<TBackgroundGeometry, TDrawingContext>.MeasureResult measureResult in line)
        {
          LvcSize size;
          if (Orientation == ContainerOrientation.Horizontal)
          {
            VisualElement<TDrawingContext> visual = measureResult.Visual;
            float num1;
            switch (VerticalAlignment)
            {
              case Align.Start:
                num1 = yl;
                break;
              case Align.End:
                double num2 = yl + rowHeight;
                size = measureResult.Size;
                double height2 = size.Height;
                num1 = (float) (num2 - height2);
                break;
              case Align.Middle:
                double yl = yl;
                double rowHeight = rowHeight;
                size = measureResult.Size;
                double height3 = size.Height;
                double num3 = (rowHeight - height3) / 2.0;
                num1 = (float) (yl + num3);
                break;
              default:
                throw new NotImplementedException();
            }
            visual._y = num1;
          }
          else
          {
            VisualElement<TDrawingContext> visual = measureResult.Visual;
            float num4;
            switch (HorizontalAlignment)
            {
              case Align.Start:
                num4 = xl;
                break;
              case Align.End:
                double num5 = xl + columnWidth;
                size = measureResult.Size;
                double width2 = size.Width;
                num4 = (float) (num5 - width2);
                break;
              case Align.Middle:
                double xl = xl;
                double columnWidth = columnWidth;
                size = measureResult.Size;
                double width3 = size.Width;
                double num6 = (columnWidth - width3) / 2.0;
                num4 = (float) (xl + num6);
                break;
              default:
                throw new NotImplementedException();
            }
            visual._x = num4;
          }
          measureResult.Visual.OnInvalidated(chart);
          measureResult.Visual.SetParent((IGeometry<TDrawingContext>) BackgroundGeometry);
          size = measureResult.Size;
          if (size.Width > (double) width1)
          {
            size = measureResult.Size;
            width1 = size.Width;
          }
          size = measureResult.Size;
          if (size.Height > (double) height1)
          {
            size = measureResult.Size;
            height1 = size.Height;
          }
        }
        line = new List<StackPanel<TBackgroundGeometry, TDrawingContext>.MeasureResult>();
        return new LvcSize(width1, height1);
      }
    }

    /// <inheritdoc cref="M:LiveChartsCore.Kernel.ChartElement`1.RemoveFromUI(LiveChartsCore.Chart{`0})" />
    public override void RemoveFromUI(Chart<TDrawingContext> chart)
    {
      foreach (var child in Children)
      {
        child.RemoveFromUI(chart);
      }

      base.RemoveFromUI(chart);
    }

    private class MeasureResult
    {
      public MeasureResult(VisualElement<TDrawingContext> visual, LvcSize size)
      {
        Visual = visual;
        Size = size;
      }

      public VisualElement<TDrawingContext> Visual { get; set; }

      public LvcSize Size { get; set; }
    }
  }
}
*/
