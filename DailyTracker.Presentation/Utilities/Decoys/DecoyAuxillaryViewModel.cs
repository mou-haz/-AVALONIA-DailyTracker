using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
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
    
    protected override Task UpdateNodeChildren(NodeStringDecoy viewNode, CancellationToken token = default) => Task.CompletedTask;

    protected override bool CanUpdateNodeChildren(NodeStringDecoy viewNode) => false;

    protected override Task OnViewIsRequested(CancellationToken cancellationToken) => Task.CompletedTask;
}