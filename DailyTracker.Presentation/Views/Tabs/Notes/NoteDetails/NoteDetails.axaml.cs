using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notes.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.NoteEntity;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.VisualElements;
using SkiaSharp;

namespace DailyTracker.Views;

public sealed partial class NoteDetails : UserControl
{
    public NoteDetails()
    {
        InitializeComponent();
    }

    public static FuncValueConverter<int, GridLength> CountToGridLengthConverter = new(
        notepointsCount => notepointsCount > 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(0));

    public static FuncValueConverter<int, bool> CountToBoolVisibleConverter = new(
        notepointsCount => notepointsCount > 0);

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProperty =
        AvaloniaProperty.Register<NoteDetails, bool>(nameof(CanEdit), true);

    public bool CanEdit
    {
        get => GetValue(CanEditProperty);
        set => SetValue(CanEditProperty, value);
    }

    #endregion

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is not Control button)
        {
            return;
        }

        _auxillaryFlyout ??= new Flyout()
        {
            Content = new AuxillaryPanel()
            {
                ViewModel = await GetViewModelAsync()
            }
        };

        _auxillaryFlyout.ShowAt(button, true);

    }

    private Flyout? _auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<NoteModel, NoteEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<NoteModel, NoteEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<NoteModel, NoteEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(((NoteDetailsViewModel)DataContext).GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }

    public static FuncValueConverter<IEnumerable<NotepointModel>, FlatTreeDataGridSource<NotepointModel>>
        ObservableNotepointsToTreeListConverter { get; } =
        new(source =>
        {
            var result = new FlatTreeDataGridSource<NotepointModel>(source);

            result.Columns.AddRange(
            [
                new TemplateColumn<NotepointModel>(
                    LocalizationManager.Instance["Notepoint"],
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

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> SeriesGetter => NoteColumnSeriesGetter;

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