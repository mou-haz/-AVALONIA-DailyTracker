using DailyTracker.Domain.Entities.Process;
using DailyTracker.MVVM.Process.Models;

namespace DailyTracker.Views;

public sealed partial class ProcessView : DetailsPageWithAuxillarySupport<ProcessModel, ProcessEntity>
{
    public ProcessView()
    {
        InitializeComponent();
    }
}