using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Helpers.StreamResolver;
using DailyTracker.Domain;
using MinimalMediator.Abstractions.Messages.Streams;

namespace DailyTracker.Styles.StylePreviewHelpers;

internal static class StylePreviewHelpers
{
    public static DomainEntityFilterBase ExampleDomainEntityFilter = new DomainEntityFilter<TodoEntity>(FakeStreamResolver.Instance);
    

    private sealed class FakeStreamResolver : IStreamResolver
    {
        public static FakeStreamResolver Instance = new FakeStreamResolver();
        
        public IAsyncEnumerable<object> HandlerStream(IStreamRequestBase<object> streamRequest, CancellationToken cancellationToken = default)
        {
            Debug.WriteLine("FakeStreamResolver called");
            return Enumerable.Empty<object>().ToAsyncEnumerable();
        }
    }
}
