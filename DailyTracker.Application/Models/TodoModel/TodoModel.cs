using DailyTracker.Application.Services;

namespace DailyTracker.Application.Models;

public partial class TodoModel : BaseEntityViewWrapper<TodoEntity>
{
    public TodoModel() : this(new()) { }

    public TodoModel(TodoEntity _todos)
    {
        UpdateSource(_todos);
    }

    public string Errors => string.Join(Environment.NewLine, GetErrors().Select(error => error.ErrorMessage));

    [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [Display(Name=nameof(Duefrom), ResourceType = typeof(ResourcesLocalizationService))]
    [MinLength(1, ErrorMessage = Extensions.GetNullNotValidMsgForProperty)]
    public string Duefrom
    {
        get => BaseEntity.Duefrom;
        set => SetProperty(BaseEntity.Duefrom, value, BaseEntity, (t, d) => { t.Duefrom = d; }, true);
    }

    [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [MinLength(1, ErrorMessage = Extensions.GetNullNotValidMsgForProperty)]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الجهة المستحقة")]
    public string Dueto
    {
        get => BaseEntity.Dueto;
        set => SetProperty(BaseEntity.Dueto, value, BaseEntity, (t, d) => { t.Dueto = d; }, true);
    }

        [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [MinLength(1, ErrorMessage = Extensions.GetNullNotValidMsgForProperty)]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("التصنيف")]
    public string Category
    {
        get => BaseEntity.Category;
        set => SetProperty(BaseEntity.Category, value, BaseEntity, (t, d) => { t.Category = d; }, true);
    }

        [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [MinLength(1, ErrorMessage = Extensions.GetNullNotValidMsgForProperty)]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("المهمة المطلوبة")]
    public string Todo
    {
        get => BaseEntity.Todo;
        set => SetProperty(BaseEntity.Todo, value, BaseEntity, (t, d) => { t.Todo = d; }, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("موعد الإضافة")]
    public DateTime AddedDate
    {
        get => BaseEntity.AddedDate;
        set => SetProperty(BaseEntity.AddedDate, value, BaseEntity, (t, d) => { t.AddedDate = d; }, true);
    }

        [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("موعد البداية")]
    public DateTime StartDate
    {
        get => BaseEntity.StartDate;
        set => SetProperty(BaseEntity.StartDate, value, BaseEntity, (t, d) => { t.StartDate = d; }, true);
    }

        [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الموعد النهائي")]
    public DateTime DueDate
    {
        get => BaseEntity.DueDate;
        set => SetProperty(BaseEntity.DueDate, value, BaseEntity, (t, d) => { t.DueDate = d; }, true);
    }

    public string DueDateAsString => BaseEntity.DueDateAsString;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("موعد الإنهاء")]
    public DateTime? DoneDate
    {
        get => BaseEntity.DoneDate;
        set
        {
            if (!SetProperty(BaseEntity.DoneDate, value, BaseEntity, (t, d) => { t.DoneDate = d; }, true,nameof(DoneDate)))
            {
                return;
            }

            OnPropertyChanged(nameof(Required));
            OnPropertyChanged(nameof(NotRequired));
            OnPropertyChanged(nameof(Done));
        }
    }

    [Aggregator(AggregateTypes.Sum)]
    [DisplayName("المدة المستغرقة")]
    [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [Range(0.0, double.MaxValue, ErrorMessage = "تأكد من إدخال مدة زمنية صحيحة")]
    public double Duration
    {
        get => BaseEntity.Duration;
        set => SetProperty(BaseEntity.Duration, value, BaseEntity, (t, d) => { t.Duration = d; }, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الملاحظات")]
        [Required(ErrorMessageResourceType = typeof(ResourcesLocalizationService),ErrorMessageResourceName = nameof(ResourcesLocalizationService.PropertyRequiredError))]
    [MinLength(1, ErrorMessage = Extensions.GetNullNotValidMsgForProperty)]
    public string Notes
    {
        get => BaseEntity.Notes;
        set => SetProperty(BaseEntity.Notes, value, BaseEntity, (t, d) => { t.Notes = d; }, true);
    }

    [ObservableProperty]
    private ObservableCollection<CheckpointModel> _checkpoints;
    //public ObservableCollection<CheckpointModel> Checkpoints
    //{
    //    get => _checkpoints;
    //    set
    //    {
    //        if (_checkpoints == null)
    //        {
    //            _checkpoints = value;
    //        }
    //        else if (value == null)
    //        {
    //            _checkpoints.Clear();
    //        }
    //        else
    //        {
    //            UpdateCheckpointsList(value);
    //        }
    //    }
    //}
    public override TodoEntity GetBaseEntity()
    {
        var _baseEntity = base.GetBaseEntity();

        _baseEntity.Checkpoints = Checkpoints?.Select(_ => _.GetBaseEntity()).ToList();
        return _baseEntity;
    }

    //void UpdateCheckpointsList(ObservableCollection<CheckpointModel> checkpoints)
    //{
    //    _checkpoint_list = checkpoints;

    //    _checkpoint_list.CollectionChanged += (c, args) =>
    //    {
    //        switch (args.Action)
    //        {
    //            case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
    //                foreach (var item in args.NewItems)
    //                {
    //                    if (item is CheckpointModel checkpoint)
    //                    {
    //                        BaseEntity.Checkpoints.Add(checkpoint.GetBaseEntity());
    //                    }
    //                }
    //                break;
    //            case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
    //                foreach (var item in args.OldItems)
    //                {
    //                    if (item is CheckpointModel checkpoint)
    //                    {
    //                        var result = BaseEntity.Checkpoints.Remove(checkpoint.GetBaseEntity());
    //                    }
    //                }
    //                break;
    //            default:
    //                BaseEntity.Checkpoints = Checkpoints.Select(check => check.GetBaseEntity()).ToList();
    //                break;
    //        }
    //    };
    //}

    public string CheckpointsSummary => BaseEntity.CheckpointsSummary;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تم الانتهاء منه")]
    public bool Done => BaseEntity.Done;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مطلوب")]
    public bool Required => BaseEntity.Required;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("غير مطلوب")]
    public bool NotRequired => BaseEntity.NotRequired;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الحالة")]
    public CompletionState CompletionState => BaseEntity.CompletionState;

    public override void UpdateBaseEntity(TodoEntity baseEntity)
    {
        base.UpdateBaseEntity(baseEntity);

        if (BaseEntity.Checkpoints?.Count > 0)
        {
            ;
        }
        Checkpoints = new(BaseEntity.Checkpoints?.Select(checkpoint => new CheckpointModel(checkpoint)));
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is TodoModel)
        {
            var model = item as TodoModel;
            return
                Id == model.Id &&
            Duefrom == model.Duefrom &&
            Dueto == model.Dueto &&
            Category == model.Category &&
            Todo == model.Todo &&
            AddedDate == model.AddedDate &&
            DueDate == model.DueDate &&
            DoneDate == model.DoneDate &&
            StartDate == model.StartDate &&
            Duration == model.Duration &&
            ((Notes?.Replace("\r", "").Replace("\n", "") ?? "") == (model.Notes?.Replace("\r", "").Replace("\n", "") ?? "")) &&
            (Checkpoints?.All(checkpoint =>
            checkpoint.Equals(
                model.Checkpoints.Where(check => check.Id == checkpoint.Id).FirstOrDefault())) ?? model.Checkpoints == Checkpoints);
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is TodoModel model)
        {
            Merge(model);
        }
    }
    public void Merge(TodoModel source)
    {
        if (source == null)
        {
            return;
        }

        Id = source.Id;
        Duefrom = source.Duefrom;
        Dueto = source.Dueto;
        Category = source.Category;
        Todo = source.Todo;
        AddedDate = source.AddedDate;
        DueDate = source.DueDate;
        DoneDate = source.DoneDate;
        StartDate = source.StartDate;
        LastModified = source.LastModified;
        Duration = source.Duration;
        Notes = source.Notes;

        if ((source.Checkpoints is not null && source.Checkpoints.Any() )|| Checkpoints.Any())
        {
            Checkpoints = new(source.Checkpoints.Select(_ => { _.TodoId = Id; return _; }));
        }
        //Checkpoints = new(source.Checkpoints?.Select(_ => { _.TodoId = Id; return _; }));
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is TodoModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    private void NonEmptyUpdate(TodoModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            Duefrom = Extensions.NonNullUpdate(Duefrom, source.Duefrom);
            Dueto = Extensions.NonNullUpdate(Dueto, source.Dueto);
            Category = Extensions.NonNullUpdate(Category, source.Category);
            Todo = Extensions.NonNullUpdate(Todo, source.Todo);
            AddedDate = Extensions.NonNullUpdate(AddedDate, source.AddedDate);
            DueDate = Extensions.NonNullUpdate(DueDate, source.DueDate);
            DoneDate = Extensions.NonNullUpdate(DoneDate, source.DoneDate);
            StartDate = Extensions.NonNullUpdate(StartDate, source.StartDate);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
            Duration = Extensions.NonNullUpdate(Duration, source.Duration);
            Notes = Extensions.NonNullUpdate(Notes, source.Notes);

            if (Checkpoints.SafeCount() == 0)
            {
                var _source = source.Checkpoints?.Count > 0
                    ? source.Checkpoints?.Select(_ => { _.TodoId = Id; return _; })
                    : null;

                Checkpoints = _source is null ? new() : new(_source);
            }

            //Checkpoints.Clear();
            //if (source.Checkpoints.SafeCount() > 0)
            //{
            //    foreach (var checkpoint in source.Checkpoints)
            //    {
            //        Checkpoints.Add(checkpoint);
            //    }
            //}
        }
    }

    public ComparableCollection<DateTime> GetProgressTimelinePoints
    {
        get
        {
            //var counter = 0;

            var points =
                Checkpoints.Where(_ => _.CheckpointDonedate is not null)
                .Select(_ => new ComparableRecord<DateTime>(_.Name + $"- {Id} -"/* + counter++.ToString()*/, _.CheckpointDonedate.Value))
                .Append(new ComparableRecord<DateTime>($"بداية المهمة - {Id}", StartDate))
                .Append(new ComparableRecord<DateTime>($"الموعد النهائي - {Id}", DueDate));

            if (DoneDate is not null)
            {
                //if (Done_date.Value == Start_date)
                //    points = points.Append(new ComparableRecord<DateTime>("نهاية المهمة", Done_date.Value.AddHours(1)));
                //else
                    points = points.Append(new ComparableRecord<DateTime>($"نهاية المهمة - {Id}", DoneDate.Value));
            }

            return new(points, _ => _.Ticks);
        }
    }
}