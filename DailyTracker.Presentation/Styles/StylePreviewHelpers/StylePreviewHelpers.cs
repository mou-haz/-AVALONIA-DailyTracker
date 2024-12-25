using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Helpers.StreamResolver;
using DailyTracker.Application.Common.Helpers.SuggestionsHelpers;
using DailyTracker.Base.Application.Utilities.DomainEntityFilter;
using DailyTracker.Domain.Entities.TodoEntities;
using MinimalMediator.Abstractions.Messages.Streams;

namespace DailyTracker.Styles.StylePreviewHelpers;

internal static class StylePreviewHelpers
{
    public static DomainEntityFilterBase ExampleDomainEntityFilter = new DomainEntityFilter<TodoEntity>(new EntitySuggestionsHelper<TodoEntity>(null));
    
    public static DomainEntityFilterBase ExampleStringEntityFilter = new DomainEntityFilter<TodoEntity>(null)
    {
        ToFilterProperty = typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
        //SelectedMethod = new StringPropertyFilter().PropertyFilterFunctions[0]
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
