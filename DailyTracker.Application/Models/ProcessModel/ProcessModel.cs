namespace DailyTracker.Application.Models;

public partial class ProcessModel :BaseEntityViewWrapper<ProcessEntity>
{
    public ProcessModel(ProcessEntity _BaseEntity)
    {
        UpdateSource(_BaseEntity);
    }

    public ProcessModel() : this(new()) { }

    public string Name
    {
        get => BaseEntity.Name;
        set => SetProperty(BaseEntity.Name, value, BaseEntity, (o, v) => o.Name = v, true);
    }

    public string Processname
    {
        get => BaseEntity.Processname;
        set => SetProperty(BaseEntity.Processname, value, BaseEntity, (o, v) => o.Processname = v, true);
    }

    public ProcessOutput NoOutput
    {
        get => BaseEntity.NoOutput;
        set => SetProperty(BaseEntity.NoOutput, value, BaseEntity, (o, v) => o.NoOutput = v, true);
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is ProcessModel process)
        {
            return Id == process.Id
                && Name == process.Name
                && Processname == process.Processname
                && NoOutput == process.NoOutput;
        }
        else
            return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is ProcessModel model)
        {
            Merge(model);
        }
    }

    public void Merge(ProcessModel source)
    {
        if (source != null)
        {
            ////UpdateMode = UpdateMode.Internal;

            Id = source.Id;
            Name = source.Name;
            Processname = source.Processname;
            NoOutput = source.NoOutput;

            //UpdateMode = UpdateMode.Unknown;
        }
    }
    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is ProcessModel model)
        {
            NonEmptyUpdate(model);
        }
    }
    public void NonEmptyUpdate(ProcessModel source)
    {
        if (source != null)
        {
            ////UpdateMode = UpdateMode.Internal;

            Id = Extensions.NonNullUpdate(Id, source.Id);
            Name = Extensions.NonNullUpdate(Name, source.Name);
            Processname = Extensions.NonNullUpdate(Processname, source.Processname);
            NoOutput = Extensions.NonNullUpdate(NoOutput, source.NoOutput);
        
            //UpdateMode = UpdateMode.Unknown;
        }
    }
}
