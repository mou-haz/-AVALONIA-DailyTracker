namespace DailyTracker.Base.Application.Models;

public enum ModelValidationResult
{
    Idle,
    Editing,
    Success,
    Fail
}

public abstract partial class BaseModel : ObservableValidator, IEqualityComparer<BaseModel>, IEquatable<BaseModel>
{
    #region Flags
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSubmissionSuccess))]
    [NotifyPropertyChangedFor(nameof(IsSubmissionFail))]
    private ModelValidationResult submissionResult = ModelValidationResult.Idle;

    #endregion

    #region ModelProps

    public IBaseEntity baseEntity;
    
    public virtual long Id
    {
        get => baseEntity.Id;
        set => SetProperty(baseEntity.Id, value, baseEntity, (o, v) => { o.UpdateId(v); }, true);
    }

    public void UpdateId(long? id = null)
    {
        baseEntity.UpdateId(id);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("موعد آخر تعديل")]
    public virtual DateTime? LastModified
    {
        get => (baseEntity is IBaseAuditableEntity auditableEntity) ? auditableEntity.LastModified : null;
        set 
        {
            if (baseEntity is IBaseAuditableEntity auditableEntity && value != null)
            {
                SetProperty(auditableEntity.LastModified, value, auditableEntity, (o, v) => { o.LastModified = v.Value; }, true);
            }
        }
    }

    #endregion

    #region Validation
    public static T CreateEmpty<T>() where T : BaseModel, new() => new();

    //public event EventHandler FormSubmissionCompleted;
    //public event EventHandler FormSubmissionFailed;
    
    public bool IsSubmissionSuccess => SubmissionResult == ModelValidationResult.Success;
    public bool IsSubmissionFail => SubmissionResult == ModelValidationResult.Fail;

    public void SetSubmissionIdle()
    {
        SubmissionResult = ModelValidationResult.Idle;
    }

    public void SetValidationEditing()
    {
        ClearErrors();
        SubmissionResult = ModelValidationResult.Editing;
    }

    public string AllErrors => string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
    
    [RelayCommand]
    private void Submit()
    {
        //ValidateAllProperties();
        if (SubmissionResult == ModelValidationResult.Idle)
        {
            return;
        }

        if (HasErrors)
        {
            SubmissionResult = ModelValidationResult.Fail;
            // FormSubmissionFailed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            SubmissionResult = ModelValidationResult.Success;
            //FormSubmissionCompleted?.Invoke(this, EventArgs.Empty);
        }
    }

    #endregion

    #region Methods
    
    public void NotifyChanges(string property = "")
    {
        OnPropertyChanged(property);
    }

    public void Validate()
    {
        ValidateAllProperties();
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (PropertyNameNotRelatedToSubmissionResult(e.PropertyName))
        {
            SubmitCommand.TryExecute();
        }
    }

    private bool PropertyNameNotRelatedToSubmissionResult(string propertyName) =>
        propertyName != nameof(SubmissionResult) && 
        propertyName != nameof(IsSubmissionSuccess) && 
        propertyName != nameof(IsSubmissionFail);

    public override bool Equals(object obj)
    {
        return Equals(obj as BaseModel);
    }

    public bool Equals(BaseModel other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (this == null || other == null) return false;
        return IsEqual(other);
    }

    public bool Equals(BaseModel x, BaseModel y)
    {
        return x.Equals(y);
    }

    public int GetHashCode(BaseModel obj)
    {
        return obj == null ? 0 : obj.Id.GetHashCode();
    }

    public override int GetHashCode()
    {
        return GetHashCode(this);
    }
    #endregion

    #region Abstracts
    public abstract void Merge(ObservableValidator model);

    public abstract void NonEmptyMerge(ObservableValidator source);

    public abstract bool IsEqual(BaseModel model);

    #endregion

}