using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Applogs.ApplogModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Domain.Entities.ApplogEntity;

namespace DailyTracker;

public sealed class ApplogFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<ApplogModel, ApplogEntity>
{
    public const string applogTypeColumnTemplateResourceKey = "TypeColumnTemplate";

    public ApplogFlatTreeGridSource(SourceWithIndexMonitor<ApplogModel, ApplogEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            //GetIdColumn(),

            /*
                <dxg:GridTemplateColumn
                    MinWidth="50"
                    AllowEditing="False"
                    AllowFiltering="True"
                    AllowSorting="True"
                    CellHorizontalContentAlignment="Center"
                    FieldName="Type"
                    FilterPopupMode="List"
                    Header="{local:Localize Key=LogType}"
                    HeaderHorizontalContentAlignment="Center">
                    <dxg:GridTemplateColumn.CellTemplate>
                        <DataTemplate x:DataType="dxg:CellData">
                            <StackPanel Orientation="Horizontal">
                                <FontIcon Foreground="{x:Bind Value, Mode=OneWay, Converter={StaticResource LogTypeToBrushConverter}}" Glyph="{x:Bind Value, Mode=OneWay, Converter={StaticResource LogTypeToGlyphConverter}}" />
                                <TextBlock Margin="10,0,5,0" Text="{x:Bind Value, Mode=OneWay, Converter={StaticResource ToStringConverter}}" />
                            </StackPanel>
                        </DataTemplate>
                    </dxg:GridTemplateColumn.CellTemplate>
                </dxg:GridTemplateColumn>

             */

            RegisterColumn(new TextColumn<ApplogModel, string>(
                    LocalizationManager.Instance["LogMessage"],
                    model => model.Message,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ApplogModel>(new GridLength(175))),
                [nameof(ApplogEntity.Message)]),

            RegisterColumn(new TemplateColumn<ApplogModel>(
                    LocalizationManager.Instance["LogType"],
                    applogTypeColumnTemplateResourceKey,
                    options: new TemplateColumnOptions<ApplogModel>()
                    {
                        MinWidth = new GridLength(150)
                    }),
                [nameof(ApplogEntity.Type)]),

            RegisterColumn(new DatetimeColumn<ApplogModel>(
                    LocalizationManager.Instance["LogDatetime"],
                    model => model.Datetime,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ApplogModel>(new GridLength(270))),
                [nameof(ApplogEntity.Datetime)])
        ]);
    }
}