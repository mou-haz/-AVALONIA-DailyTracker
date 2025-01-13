using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Domain.Entities.NoteEntities;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.VisualElements;
using SkiaSharp;

namespace DailyTracker.Views;

public sealed partial class NoteView : DetailsPageWithAuxillarySupport<NoteModel,NoteEntity>
{
    public NoteView()
    {
        InitializeComponent();
    }
    
    public static FuncValueConverter<int, GridLength> CountToGridLengthConverter = new(
        notepointsCount => notepointsCount > 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(0));

    public static FuncValueConverter<int, bool> CountToBoolVisibleConverter = new(
        notepointsCount => notepointsCount > 0);

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProperty =
        AvaloniaProperty.Register<NoteView, bool>(nameof(CanEdit), true);

    public bool CanEdit
    {
        get => GetValue(CanEditProperty);
        set => SetValue(CanEditProperty, value);
    }

    #endregion
    
    public static FuncValueConverter<IEnumerable<NotepointModel>, FlatTreeDataGridSource<NotepointModel>>
        ObservableNotepointsToTreeListConverter { get; } =
        new(source =>
        {
            var result = new FlatTreeDataGridSource<NotepointModel>(source);

            result.Columns.AddRange(
            [
                new TemplateColumn<NotepointModel>(
                    LocalizationManager.Instance["Description"],
                    "DescriptionColumn",
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultStringOptions<NotepointModel>(model => model.Description)),

                new TemplateColumn<NotepointModel>(
                    LocalizationManager.Instance["Datetime"],
                    "DatetimeColumn",
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultOptions<NotepointModel, DateTime>(model => model.Datetime)),

                new TemplateColumn<NotepointModel>(
                    LocalizationManager.Instance["Value"],
                    "ValueColumn",
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultOptions<NotepointModel, double>(model => model.Value)),
            ]);

            return result;
        });

    public static FuncMultiValueConverter<object, Func<object, IChartSeries<SkiaSharpDrawingContext>[]>>
        SeriesGetterConverter = new(
            args =>
            {
                var argArray = args.AsArray();
                if (argArray.Length is not 2 || argArray[1] is not IEnumerable<NotepointModel> points)
                {
                    return _ => null;
                }

                var title = argArray[0]?.ToString();

                return _ =>
                {
                    var result = DefaultLiveChart.GetDefaultLineSeries<NotepointModel>(
                        title,
                        points.AsArray(),
                        (point, _) => new Coordinate(point.Datetime.Ticks, point.Value),
                        point => point.Model?.Value.ToString() ?? string.Empty,
                        point =>
                            $"[{title}] " + point.Model.Description + ": { " +
                            DefaultLiveChart.LRM + point.Model.Value + DefaultLiveChart.LRM +
                            " }");

                    result[0].Stroke = new SolidColorPaint(SKColors.Black, 2.5f);
                    result[0].XToolTipLabelFormatter =
                        point => (point.Model?.Datetime.ToString("g") + ": " + point.Model?.Description);

                    return result;
                };
            });

    public static ColumnSeries<NotepointModel>[] NoteColumnSeriesGetter(object obj)
    {
        if (obj is not NoteModel model)
        {
            return null;
        }

        var fillColor = Base.Domain.Common.Extensions.Extensions.StringToColor(model.Title);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor(), 7);

        return
        [
            new ColumnSeries<NotepointModel>
            {
                Stroke = new SolidColorPaint(SKColors.White, 2.5f),

                Values = model.Notepoints,

                Name = model.Title,

                Mapping = (point, _) => new Coordinate(((DateTime)point.Datetime).Ticks, point.Value),

                Fill = fillPaint,

                DataLabelsFormatter = point =>
                    $"[{model.Title}] " + point.Model.Description + ": " + point.Model.Value,
            }
        ];
    }

    private VisualElement<SkiaSharpDrawingContext>? titleElement;
    public VisualElement<SkiaSharpDrawingContext> TitleElement => titleElement ??= DefaultLiveChart.GetTitleVisual("Notepoints Datetime / Values");

    private Axis[]? _yAxes;

    public Axis[] YAxis => _yAxes ??=
    [
        DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Value"].ToString())
    ];

    private Axis[]? _xAxes;
    public Axis[] XAxis => _xAxes ??=
    [
        DefaultLiveChart.GetDatetimeAxis(LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromHours(1), dateTime => dateTime.ToString("yy - MMM - dd , hh tt"))
    ];
}