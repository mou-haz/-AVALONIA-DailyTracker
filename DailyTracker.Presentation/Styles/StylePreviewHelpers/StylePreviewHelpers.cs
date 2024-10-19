using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Helpers.StreamResolver;
using DailyTracker.Base.Application.Utilities.DomainEntityFilter;
using DailyTracker.Base.Application.Utilities.DomainEntityFilter.TypeFilters;
using DailyTracker.Domain.Entities.TodoEntity;
using MinimalMediator.Abstractions.Messages.Streams;

namespace DailyTracker.Styles.StylePreviewHelpers;

internal static class StylePreviewHelpers
{
    public static DomainEntityFilterBase ExampleDomainEntityFilter = new DomainEntityFilter<TodoEntity>(FakeStreamResolver.Instance);
    
    public static DomainEntityFilterBase ExampleStringEntityFilter = new DomainEntityFilter<TodoEntity>(FakeStreamResolver.Instance)
    {
        ToFilterProperty = typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
        SelectedMethod = new StringPropertyFilter().PropertyFilterFunctions[0]
    };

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
