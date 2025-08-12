using DailyTracker.Domain.Entities.ProcessEntities;
using DailyTracker.MVVM.Process.ProcessModels;

namespace DailyTracker.Views;

public sealed partial class ProcessView : DetailsPageWithAuxillarySupport<ProcessModel, ProcessEntity>
{
    public ProcessView()
    {
        InitializeComponent();
    }
}