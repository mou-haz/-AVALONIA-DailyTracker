namespace DailyTracker.Application.Models;

public partial class NotificationModel : BaseEntityViewWrapper<NotificationEntity>
{
    public NotificationModel(NotificationEntity _origin)
    {
        UpdateBaseEntity(_origin);
    }

    public NotificationModel() : this(new()) { }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("العنوان")]
    public string Title
    {
        get => BaseEntity.Title;
        set => SetProperty(BaseEntity.Title, value, BaseEntity, (o, v) => o.Title = v, true, nameof(Title));
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الوصف")]
    public string Description
    {
        get => BaseEntity.Description;
        set => SetProperty(BaseEntity.Description, value, BaseEntity, (o, v) => o.Description = v, true, nameof(Description));
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("التصنيف")]
    public string Category
    {
        get => BaseEntity.Category;
        set => SetProperty(BaseEntity.Category, value, BaseEntity, (o, v) => o.Category = v, true, nameof(Category));
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تاريخ التنبيه")]
    public DateTime NotificationFirstDueDate
    {
        get => BaseEntity.NotificationFirstDueDate;
        set
        {
            if (!SetProperty(BaseEntity.NotificationFirstDueDate, value, BaseEntity, (o, v) => o.NotificationFirstDueDate = v, true, nameof(NotificationFirstDueDate)))
            {
                return;
            }

            UpdatePropertiesDependingOnFrequencyAndRepeatAndDates();
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("معدل التكرار")]
    [Range(0, double.MaxValue, ErrorMessage = "أدخل معدل تكرار صحيح")]
    public double FrequencyByDays
    {
        get => BaseEntity.FrequencyByDays;
        set
        {
            if (!SetProperty(BaseEntity.FrequencyByDays, value, BaseEntity, (o, v) => o.FrequencyByDays = v, true, nameof(FrequencyByDays)))
            {
                return;
            }

            UpdatePropertiesDependingOnFrequencyAndRepeatAndDates();
        }
    }

    public DateTime? NotificationLastDoneDate
    {
        get => BaseEntity.NotificationLastDoneDate;
        set
        {
            if (!SetProperty(BaseEntity.NotificationLastDoneDate, value, BaseEntity, (o, v) => o.NotificationLastDoneDate = v, true, nameof(NotificationLastDoneDate)))
            {
                return;
            }

            OnPropertyChanged(nameof(Done));
        }
    }

    public string DoneDateString => NotificationLastDoneDate?.ToString(Extensions.genericDateTimeViewStringFormat) ?? "لم يتم الإنهاء بعد";

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تكرار التنبيه")]
    public NotificationRepeat Repeat
    {
        get => BaseEntity.Repeat;
        set
        {
            if (!SetProperty(BaseEntity.Repeat, value, BaseEntity, (o, v) => o.Repeat = v, true, nameof(Repeat)))
            {
                return;
            }

            OnPropertyChanged(nameof(ManualRepeat));
            OnPropertyChanged(nameof(NumberOfRepititions));
            UpdatePropertiesDependingOnFrequencyAndRepeatAndDates();
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تكرار")]
    public NotificationFrequency Frequency
    {
        get => BaseEntity.Frequency;
        set
        {
            if (!SetProperty(BaseEntity.Frequency, value, BaseEntity, (o, v) => o.Frequency = v, true, nameof(Frequency)))
            {
                return;
            }

            OnPropertyChanged(nameof(FrequencyByDays));
            OnPropertyChanged(nameof(ManualFrequency));
            UpdatePropertiesDependingOnFrequencyAndRepeatAndDates();
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مرات التكرار")]
    public int NumberOfRepititions
    {
        get => BaseEntity.NumberOfRepititions;
        set
        {
            if (!SetProperty(BaseEntity.NumberOfRepititions, value, BaseEntity, (o, v) => o.NumberOfRepititions = v, true, nameof(NumberOfRepititions)))
            {
                return;
            }

            OnPropertyChanged(nameof(Repeat));
            UpdatePropertiesDependingOnFrequencyAndRepeatAndDates();
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مطلوب")]
    public bool Required => BaseEntity.Required;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("(غير مطلوب) منتهي")]
    public bool Done => BaseEntity.Done;
    
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("منتهي")]
    public bool Completed => BaseEntity.Completed;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("حالة الإنهاء")]
    public CompletionState CompletionState => BaseEntity.CompletionState;

    public DateTime? NotificationLastDueDate => BaseEntity.NotificationLastDueDate;

    public DateTime? NotificationNextDueDate => BaseEntity.NotificationNextDueDate;

    public string NextDateString => BaseEntity.NotificationNextDueDate?.ToString(Extensions.genericDateTimeViewStringFormat) ?? "لا يوجد تاريخ قادم للتنبيه";

    public DateTime? NotificationFinalDate => BaseEntity.NotificationFinalDate;

    public bool ManualFrequency => BaseEntity.ManualFrequency;
    public bool ManualRepeat => BaseEntity.ManualRepeat;

    private void UpdatePropertiesDependingOnFrequencyAndRepeatAndDates()
    {
        OnPropertyChanged(nameof(Done));
        OnPropertyChanged(nameof(Completed));
        OnPropertyChanged(nameof(NotificationFinalDate));
        OnPropertyChanged(nameof(NotificationNextDueDate));
        OnPropertyChanged(nameof(NotificationLastDueDate));
    }

    public override NotificationEntity GetBaseEntity()
    {
        var _baseEntity = base.GetBaseEntity();
        _baseEntity.UpdateNotificationFinalDate();

        return _baseEntity;
    }

    public override bool IsEqual(BaseModel item)
    {
        return item is NotificationModel obj
            ? Id == obj.Id
                   && Title == obj.Title
                   && Description == obj.Description
                   && Category == obj.Category
                   && NotificationFirstDueDate == obj.NotificationFirstDueDate
                   && Frequency == obj.Frequency
                   && FrequencyByDays == obj.FrequencyByDays
                   && Repeat == obj.Repeat
                   && NumberOfRepititions == obj.NumberOfRepititions
                   && NotificationLastDoneDate == obj.NotificationLastDoneDate
            : false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is not NotificationModel model)
        {
            return;
        }

        Merge(model);
    }

    public void Merge(NotificationModel source)
    {
        if (source != null)
        {
            ////UpdateMode = UpdateMode.Internal;

            Id = source.Id;
            Title = source.Title;
            Description = source.Description;
            Category = source.Category;
            NotificationFirstDueDate = source.NotificationFirstDueDate;
            NotificationLastDoneDate = source.NotificationLastDoneDate;
            Frequency = source.Frequency;
            FrequencyByDays = source.FrequencyByDays;
            Repeat = source.Repeat;
            NumberOfRepititions = source.NumberOfRepititions;

            //UpdateMode = UpdateMode.Unknown;
        }
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is NotificationModel model)
        {
            NonEmptyUpdate(model);
        }
    }
    public void NonEmptyUpdate(NotificationModel source)
    {
        if (source != null)
        {
            ////UpdateMode = UpdateMode.Internal;

            Id = Extensions.NonNullUpdate(Id, source.Id);
            Title = Extensions.NonNullUpdate(Title, source.Title);
            Description = Extensions.NonNullUpdate(Description, source.Description);
            Category = Extensions.NonNullUpdate(Category, source.Category);
            NotificationFirstDueDate = Extensions.NonNullUpdate(NotificationFirstDueDate, source.NotificationFirstDueDate);
            NotificationLastDoneDate = Extensions.NonNullUpdate(NotificationLastDoneDate, source.NotificationLastDoneDate);
            Frequency = Extensions.NonNullUpdate(Frequency, source.Frequency);
            FrequencyByDays = Extensions.NonNullUpdate(FrequencyByDays, source.FrequencyByDays);
            Repeat = Extensions.NonNullUpdate(Repeat, source.Repeat);
            NumberOfRepititions = Extensions.NonNullUpdate(NumberOfRepititions, source.NumberOfRepititions);

            //UpdateMode = UpdateMode.Unknown;
        }
    }
}