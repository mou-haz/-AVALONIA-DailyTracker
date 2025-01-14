using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Domain.Entities.ProcessEntities;

namespace DailyTracker.Views;

public sealed partial class ProcessView : DetailsPageWithAuxillarySupport<ProcessModel, ProcessEntity>
{
    public ProcessView()
    {
        InitializeComponent();
    }
}