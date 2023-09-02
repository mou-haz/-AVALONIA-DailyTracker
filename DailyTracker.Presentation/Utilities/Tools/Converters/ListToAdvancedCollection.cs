namespace DailyTracker;

internal sealed class ListToAdvancedCollection : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        //TODO: CHeck This
        //if (value is IList _list)
        //{
        //    return new AdvancedCollectionView(_list);
        //}

        //if (value is Task<IList> listTask)
        //{
        //    new AdvancedCollectionView(listTask.Result);
        //}

        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value;
    }
}
