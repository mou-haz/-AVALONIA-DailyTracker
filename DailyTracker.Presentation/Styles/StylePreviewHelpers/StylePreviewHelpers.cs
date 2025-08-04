using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Helpers.StreamResolver;
using DailyTracker.Application.Common.Helpers.SuggestionsHelpers;
using DailyTracker.Base.Application.Filtering;
using DailyTracker.Base.Application.Filtering.PropertyExtensions;
using DailyTracker.Base.Application.Filtering.PropertyFilters;
using DailyTracker.Domain.Entities.TodoEntities;
using MinimalMediator.Abstractions.Messages.Streams;

namespace DailyTracker.Styles.StylePreviewHelpers;

public sealed class StaticFilter : FilterInputSection
{
    public StaticFilter()
    {
        Filter = StylePreviewHelpers.ExampleDomainEntityFilter;
    }
    
    protected override Type StyleKeyOverride { get; } = typeof(FilterInputSection);
    
}

internal static class StylePreviewHelpers
{
    public static DomainEntityFilterBase ExampleDomainEntityFilter = new DecoyFilter();

    public static DomainEntityFilterBase ExampleStringEntityFilter = new DomainEntityFilter<TodoEntity>(null)
    {
        ToFilterProperty = typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
        //SelectedMethod = new StringPropertyFilter().PropertyFilterFunctions[0]
    };

    private sealed class FakeStreamResolver : IStreamResolver
    {
        public static FakeStreamResolver Instance = new FakeStreamResolver();

        public IAsyncEnumerable<object> HandlerStream(IStreamRequestBase<object> streamRequest,
            CancellationToken cancellationToken = default)
        {
            Debug.WriteLine("FakeStreamResolver called");
            return Enumerable.Empty<object>().ToAsyncEnumerable();
        }
    }

    public sealed class DecoyFilter() : DomainEntityFilterBase(null,typeof(TodoEntity))
    {
        protected override IBasePropertyFilter? GetFilterForComparisonMode(IBasePropertyFilter currentFilter, ComparisonMode? value)
        {
            return null;
        }

        protected override IPropertyExtension? GetPropertyExtension()
        {
            return null;
        }

        protected override IBasePropertyFilter? GetNewFilter(Type? typeNeededForParameter)
        {
            return null;
        }

        public override Expression? GetCurrentFilter() => Expression.Constant(true);

        protected override DomainEntityFilterBase GetFilterForType(Type type) => this;
    }
}