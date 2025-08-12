using DailyTracker.Base.Application.Services.Common;
using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.MVVM.Base.SummaryItems;
using DailyTracker.MVVM.Base.ViewModels.QuickInfo;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class DecoyAuxillaryViewModel(ICommonServices commonServices) : BaseQuickInfoViewModel(commonServices, false)
{
    private ObservableRangedCollection<ITreeSummaryItem<ITaggedSummaryItem<long>>>? _treeNodes;

    public override ObservableRangedCollection<ITreeSummaryItem<ITaggedSummaryItem<long>>> TreeNodes => _treeNodes ??=
    [
        /*new NodeStringDecoy(
            "Test Node Without Children",
            clickCommand: new RelayCommand(() => Debug.WriteLine("Test Node Without Children Got Clicked!"))),

        new NodeStringDecoy(
            "Test Node With Children",
            initialChildren:
            [
                new NodeStringDecoy(
                    "Child 1",
                    clickCommand: new RelayCommand(() => Debug.WriteLine("Child 1 Got Clicked!"))),
                new NodeStringDecoy(
                    "Child 2",
                    clickCommand: new RelayCommand(() => Debug.WriteLine("Child 2 Got Clicked!"))),
            ],
            clickCommand: new RelayCommand(() => Debug.WriteLine("Test Node With Children Got Clicked!"))),*/
    ];
    
    protected override Task OnViewIsRequested(CancellationToken cancellationToken) => Task.CompletedTask;
}