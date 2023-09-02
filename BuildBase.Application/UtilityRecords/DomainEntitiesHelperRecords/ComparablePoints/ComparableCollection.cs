namespace DailyTracker.Base.Application;

public sealed record ComparableCollection<T>(IEnumerable<ComparableRecord<T>> ComparableRecords, Func<T, double> ValueComparer) : IComparableViewRecordsSource
{
    
        //ValueComparer
    public IEnumerable<ComparableViewRecord> ComparableViewRecords
    {
        get
        {
            var max = ValueComparer(ComparableRecords.Max(_ => _.Value));
            var min = ValueComparer(ComparableRecords.Min(_ => _.Value));
            var enumerator = ComparableRecords.GetEnumerator();
            
            if (min.Equals(max))
            {
                min = max - 1;
                //for (var _counter = 0; _counter < ComparableRecords.Count(); _counter++)
                //{
                //    var _current = ComparableRecords.ElementAt(_counter);
                //    var _result = new ComparableViewRecord(_current.Description, _current.Value, _counter / ComparableRecords.Count());
                //    yield return _result;
                //}
                //yield break;
            }

            while (enumerator.MoveNext())
            {
                var _current = enumerator.Current;

                var _comparable = (ValueComparer(_current.Value) - min) / (max - min);

                var _result = new ComparableViewRecord(_current.Description, _current.Value, _comparable);
                yield return _result;
            }
        }
    }
}