using System.Diagnostics.CodeAnalysis;
using DailyTracker.Domain.Entities.Notes;
using DailyTracker.MVVM.Notes.Models;

namespace DailyTracker.Views;

public sealed partial class NoteView : DetailsPageWithAuxillarySupport<NoteModel, NoteEntity>
{
    #region NotepointsGridState

    public static readonly StyledProperty<SubItemsContainerWithExpanderStateHolder> NotepointsGridStateProperty =
        AvaloniaProperty.Register<NoteView, SubItemsContainerWithExpanderStateHolder>(
            nameof(NotepointsGridState));

    public SubItemsContainerWithExpanderStateHolder NotepointsGridState
    {
        get => GetValue(NotepointsGridStateProperty);
        set => SetValue(NotepointsGridStateProperty, value);
    }

    #endregion

    public NoteView()
    {
        InitializeComponent();
    }

    public static FuncValueConverter<int, GridLength> CountToGridLengthConverter = new(
        notepointsCount => notepointsCount > 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(0));

    public static FuncValueConverter<int, bool> CountToBoolVisibleConverter = new(
        notepointsCount => notepointsCount > 0);

    public static FuncValueConverter<bool, VerticalAlignment> ChartPanelAlignmentConverter = new(
        condition => condition switch
        {
            true => VerticalAlignment.Stretch,
            _ => VerticalAlignment.Bottom
        });

    public static FuncMultiValueConverter<object, Func<object, ISeries[]>>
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

    public static Func<NotepointModel, int, Coordinate> NotepointMapping =
        (point, _) => new Coordinate(point.Datetime.Ticks, point.Value, 0);

    public static Func<ChartPoint, string> NotepointChartPointFormatter = point =>
        (point.Context.DataSource as NotepointModel)?.Description + ": " + point.Coordinate.SecondaryValue;

    public static ColumnSeries<NotepointModel>[] NoteColumnSeriesGetter(object obj)
    {
        if (obj is not NoteModel model)
        {
            return null;
        }

        var fillColor = DailyTracker.Base.Domain.Common.Extensions.Extensions.StringToColor(model.Title);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor(), 7);

        return
        [
            new ColumnSeries<NotepointModel>
            {
                Stroke = new SolidColorPaint(SKColors.White, 2.5f),

                Values = model.Notepoints,

                Name = model.Title,

                Mapping = (point, _) => new Coordinate(point.Datetime.Ticks, point.Value),

                Fill = fillPaint,

                DataLabelsFormatter = point =>
                    $"[{model.Title}] " + point.Model.Description + ": " + point.Model.Value,
            }
        ];
    }

    [field: AllowNull, MaybeNull]
    public VisualElement TitleElement =>
        field ??= DefaultLiveChart.GetTitleVisual("Notepoints Datetime / Values");

    [field: AllowNull, MaybeNull]
    public Axis[] YAxis => field ??=
    [
        DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Value"].ToString())
    ];

    [field: AllowNull, MaybeNull]
    public Axis[] XAxis => field ??=
    [
        DefaultLiveChart.GetDatetimeAxis(
            LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromHours(1), 
            dateTime => dateTime.ToString("dd-MMM-yy, hh tt"))
    ];
}