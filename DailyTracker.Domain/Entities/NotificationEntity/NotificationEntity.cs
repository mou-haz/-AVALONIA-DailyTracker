namespace DailyTracker.Domain;

public class NotificationEntity : BaseAuditableEntity
{
    public NotificationEntity() { }

    private NotificationEntity(string title, string description, string category, DateTime notificationDate, double frequencyByDays, DateTime? doneDate, NotificationRepeat repeat, NotificationFrequency frequency, int numberOfRepititions, long? id = null, DateTime? lastModfied = null)
        : base(id, lastModfied)
    {
        Title = title;
        Description = description;
        Category = category;
        NotificationFirstDueDate = notificationDate;
        FrequencyByDays = frequencyByDays;
        NotificationLastDoneDate = doneDate;
        Repeat = repeat;
        Frequency = frequency;
        NumberOfRepititions = numberOfRepititions;
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("العنوان")]
    public string Title { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الوصف")]
    public string Description { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("التصنيف")]
    public string Category { get; set; }

    private DateTime notificationFirstDueDate;
    
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تاريخ التنبيه")]
    public DateTime NotificationFirstDueDate
    {
        get => notificationFirstDueDate;
        set
        {
            notificationFirstDueDate = value;
            UpdatePropertiesDependingOnFrequencyAndRepeat();
        }
    }

    private double _frequencyByDays;
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("معدل التكرار")]
    [Range(0, double.MaxValue, ErrorMessage = "أدخل معدل تكرار صحيح")]
    public double FrequencyByDays
    {
        get => _frequencyByDays;
        set
        {
            _frequencyByDays = value;
            UpdatePropertiesDependingOnFrequencyAndRepeat();
        }
    }

    private DateTime? notificationLastDoneDate;
    
    [Display(Name = "تاريخ آخر إنهاء للتنيه")]
    public DateTime? NotificationLastDoneDate
    {
        get => notificationLastDoneDate;
        set
        {
            notificationLastDoneDate = value;
            UpdateNotificationNextDueDate();
            UpdateNotificationLastDueDate();
        }
    }

    private NotificationRepeat _repeat;
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تكرار التنبيه")]
    public NotificationRepeat Repeat
    {
        get => _repeat;
        set
        {
            if (_repeat == value)
            {
                return;
            }

            _repeat = value;

            if (value == NotificationRepeat.Continous && NumberOfRepititions != 0)
            {
                NumberOfRepititions = 0;
            }

            UpdatePropertiesDependingOnFrequencyAndRepeat();
        }
    }

    private NotificationFrequency _frequency;
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("معدل تكرار التنبيه")]
    public NotificationFrequency Frequency
    {
        get => _frequency;
        set
        {
            if (_frequency == value)
            {
                return;
            }

            _frequency = value;

            if (value == NotificationFrequency.Other)
            {
                return;
            }

            FrequencyByDays = value switch
            {
                var e when e.SafeEquals(NotificationFrequency.Yearly) => 365.25,
                var e when e.SafeEquals(NotificationFrequency.Monthly) => 30,
                var e when e.SafeEquals(NotificationFrequency.Weekly) => 7,
                var e when e.SafeEquals(NotificationFrequency.Daily) => 1,
                _ => 1
            };

            UpdatePropertiesDependingOnFrequencyAndRepeat();
        }
    }

    private int _numberOfRepititions;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مرات التكرار")]
    public int NumberOfRepititions
    {
        get => _numberOfRepititions;
        set
        {
            _numberOfRepititions = value;

            if (value == 0 && Repeat != NotificationRepeat.Continous)
            {
                Repeat = NotificationRepeat.Continous;
            }

            UpdatePropertiesDependingOnFrequencyAndRepeat();
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مطلوب")]
    [Projectable]
    public bool Required => (DateTime.Now >= NotificationNextDueDate
        && (!NotificationLastDoneDate.HasValue || NotificationLastDoneDate < NotificationNextDueDate)) ||
        (DateTime.Now >= NotificationLastDueDate
        && (!NotificationLastDoneDate.HasValue || NotificationLastDoneDate < NotificationLastDueDate));

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("(غير مطلوب) منتهي")]
    [Projectable]
    public bool Done => (DateTime.Now >= NotificationFirstDueDate) &&
        NotificationLastDoneDate.HasValue &&
        NotificationLastDoneDate >= NotificationLastDueDate &&
        (DateTime.Now < NotificationNextDueDate || NotificationLastDoneDate >= NotificationNextDueDate);

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تام (لن يكون مطلوب)")]
    [Projectable]
    public bool Completed => NotificationFinalDate != null && DateTime.Now >= NotificationFinalDate.Value;

    [Projectable]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("حالة الإنهاء")]
    public CompletionState CompletionState =>
        (Completed && Done)
        ? CompletionState.CompletedDone :
        ((Completed && !Done)
        ? CompletionState.CompletedNotDone :
        ((!Completed && Done)
        ? CompletionState.NotCompletedDone
        : CompletionState.NotCompletedNotDone));

    [Display(Name = "آخر تاريخ سابق لتنبيه")]
    public DateTime? NotificationLastDueDate { get; set; }
    public void UpdateNotificationLastDueDate()
    {
        if (NotificationFirstDueDate == default || Frequency is null)
        {
            return;
        }

        if (DateTime.Now < NotificationFirstDueDate)
        {
            NotificationLastDueDate = null;
            return;
        }
        
        if (Completed)
        {
            NotificationLastDueDate = NotificationFinalDate;
            return;
        }

        var lastdate_counter =
            Completed
            ? NumberOfRepititions - 1
            : ((FrequencyByDays == 0)
                ? 0
                : (int)Math.Floor(DateTime.Now.DatesDifferenceInDays(NotificationFirstDueDate) / (double)FrequencyByDays));

        NotificationLastDueDate = Frequency switch
        {
            var e when e.Equals(NotificationFrequency.Yearly) => NotificationFirstDueDate.AddYears(DateTime.Now.GetYearsDifference(NotificationFirstDueDate) - 1),
            var e when e.Equals(NotificationFrequency.Monthly) => NotificationFirstDueDate.AddMonths(DateTime.Now.GetMonthsDifference(NotificationFirstDueDate) - 1),
            var e when e.Equals(NotificationFrequency.Weekly) => NotificationFirstDueDate.AddDays((DateTime.Now.GetWeeksDifference(NotificationFirstDueDate) - 1) * 7),
            var e when e.Equals(NotificationFrequency.Daily) => NotificationFirstDueDate.AddDays((double)FrequencyByDays * lastdate_counter),
            var e when e.Equals(NotificationFrequency.Other) => NotificationFirstDueDate.AddDays((double)FrequencyByDays * lastdate_counter),
            _ => NotificationFirstDueDate.AddDays((double)FrequencyByDays * lastdate_counter),
        };
    }

    [Display(Name = "تاريخ التنبيه القادم")]
    public DateTime? NotificationNextDueDate { get; set; }
    public void UpdateNotificationNextDueDate()
    {
        if (NotificationFirstDueDate == default || Frequency is null)
        {
            return;
        }

        if (NotificationLastDoneDate is null)
        {
            NotificationNextDueDate = NotificationFirstDueDate;
            return;
        }

        if (Completed)
        {
            NotificationNextDueDate = null;
            return;
        }

        var nextdate_counter =
            (FrequencyByDays == 0) 
            ? 0
            : (int)Math.Ceiling(DateTime.Now.DatesDifferenceInDays(NotificationFirstDueDate) / (double)FrequencyByDays);

        NotificationNextDueDate = Frequency switch
        {
            var e when e.Equals(NotificationFrequency.Yearly) => NotificationFirstDueDate.AddYears(DateTime.Now.GetYearsDifference(NotificationFirstDueDate)),
            var e when e.Equals(NotificationFrequency.Monthly) => NotificationFirstDueDate.AddMonths(DateTime.Now.GetMonthsDifference(NotificationFirstDueDate)),
            var e when e.Equals(NotificationFrequency.Weekly) => NotificationFirstDueDate.AddDays((DateTime.Now.GetWeeksDifference(NotificationFirstDueDate)) * 7),
            var e when e.Equals(NotificationFrequency.Daily) => NotificationFirstDueDate.AddDays((double)FrequencyByDays * nextdate_counter),
            var e when e.Equals(NotificationFrequency.Other) => NotificationFirstDueDate.AddDays((double)FrequencyByDays * nextdate_counter),
            _ => NotificationFirstDueDate.AddDays((double)FrequencyByDays * nextdate_counter),
        };
    }

    [Display(Name = "آخر تاريخ للتنبيه")]
    public DateTime? NotificationFinalDate { get; set; }

    public void UpdateNotificationFinalDate()
    {
        if (NotificationFirstDueDate == default || Frequency is null)
        {
            return;
        }

        if (Repeat == NotificationRepeat.Continous)
        {
            NotificationFinalDate = null;
            return;
        }

        NotificationFinalDate = Frequency switch
        {
            var e when e.Equals(NotificationFrequency.Yearly) => NotificationFirstDueDate.AddYears(NumberOfRepititions - 1),
            var e when e.Equals(NotificationFrequency.Monthly) => NotificationFirstDueDate.AddMonths(NumberOfRepititions - 1),
            var e when e.Equals(NotificationFrequency.Weekly) => NotificationFirstDueDate.AddDays((NumberOfRepititions - 1) * 7),
            var e when e.Equals(NotificationFrequency.Daily) => NotificationFirstDueDate.AddDays(NumberOfRepititions - 1),
            var e when e.Equals(NotificationFrequency.Other) => NotificationFirstDueDate.AddDays(FrequencyByDays * (NumberOfRepititions - 1)),
            _ => NotificationFirstDueDate.AddDays(FrequencyByDays * (NumberOfRepititions - 1)),
        };
    }

    [Projectable]
    public bool ManualFrequency => Frequency == NotificationFrequency.Other;

    [Projectable]
    public bool ManualRepeat => Repeat == NotificationRepeat.Specified;

    private void UpdatePropertiesDependingOnFrequencyAndRepeat()
    {
        UpdateNotificationFinalDate();
        UpdateNotificationNextDueDate();
        UpdateNotificationLastDueDate();
    }

    public override void Merge(BaseEntity source)
    {
        if (source is NotificationEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(NotificationEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            Title = source.Title;
            Description = source.Description;
            Category = source.Category;
            NotificationFirstDueDate = source.NotificationFirstDueDate;
            NotificationLastDoneDate = source.NotificationLastDoneDate;
            Frequency = source.Frequency;
            FrequencyByDays = source.FrequencyByDays;
            Repeat = source.Repeat;
            NumberOfRepititions = source.NumberOfRepititions;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is NotificationEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(NotificationEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Title  = Extensions.NonNullUpdate(Title, source.Title);
            Description  = Extensions.NonNullUpdate(Description, source.Description);
            Category  = Extensions.NonNullUpdate(Category, source.Category);
            NotificationFirstDueDate = Extensions.NonNullUpdate(NotificationFirstDueDate, source.NotificationFirstDueDate);
            NotificationLastDoneDate  = Extensions.NonNullUpdate(NotificationLastDoneDate, source.NotificationLastDoneDate);
            Frequency  = Extensions.NonNullUpdate(Frequency, source.Frequency);
            FrequencyByDays  = Extensions.NonNullUpdate(FrequencyByDays, source.FrequencyByDays);
            Repeat  = Extensions.NonNullUpdate(Repeat, source.Repeat);
            NumberOfRepititions  = Extensions.NonNullUpdate(NumberOfRepititions, source.NumberOfRepititions);
        }
    }

    public static NotificationEntity Create(string title, string description, string category, DateTime notificationDate, double frequencyByDays, DateTime? doneDate, NotificationRepeat repeat, NotificationFrequency frequency, int numberOfRepititions)
    {
        return new(title,description,category,notificationDate,frequencyByDays,doneDate,repeat,frequency,numberOfRepititions);
    }

    public override bool Equals(object obj)
    {
        return obj is NotificationEntity _toCompare
               && Id == _toCompare.Id
               && Frequency == _toCompare.Frequency
               && FrequencyByDays == _toCompare.FrequencyByDays
               && Repeat == _toCompare.Repeat
               && NumberOfRepititions == _toCompare.NumberOfRepititions
               && Category == _toCompare.Category
               && Title == _toCompare.Title
               && Description == _toCompare.Description
               && NotificationFirstDueDate.NearlyEquals(_toCompare.NotificationFirstDueDate)
               && NotificationLastDoneDate.NearlyEquals(_toCompare.NotificationLastDoneDate);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
