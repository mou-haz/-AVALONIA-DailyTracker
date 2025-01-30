using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModels;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.Utilities.StringDecoy;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class DecoyAuxillaryViewModel(ICommonServices commonServices) : BaseAuxillaryViewModel(commonServices, false)
{
    private ObservableRangedCollection<NodeStringDecoy>? _treeNodes;

    public override ObservableRangedCollection<NodeStringDecoy> TreeNodes => _treeNodes ??=
    [
        new NodeStringDecoy(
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
            clickCommand: new RelayCommand(() => Debug.WriteLine("Test Node With Children Got Clicked!"))),
    ];
    
    protected override Task OnViewIsRequested(CancellationToken cancellationToken) => Task.CompletedTask;
}