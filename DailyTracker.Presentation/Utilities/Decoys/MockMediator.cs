using MinimalMediator.Abstractions.Mediator;
using MinimalMediator.Abstractions.Messages.Requests;
using MinimalMediator.Abstractions.Messages.Streams;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class MockMediator : IMediator
{
    public ValueTask<TResponse> Send<TRequest, TResponse>(TRequest request,
        CancellationToken cancellationToken = default) where TRequest : IRequestBase<TResponse> =>
        ValueTask.FromResult(default(TResponse));

    public ValueTask Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
        where TRequest : IRequestBase => ValueTask.CompletedTask;

    public ValueTask<TResponse> Send<TResponse>(IRequestBase<TResponse> request,
        CancellationToken cancellationToken = default) => ValueTask.FromResult(default(TResponse));

    public IAsyncEnumerable<TResponse> CreateStream<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IStreamRequestBase<TResponse> 
        => Array.Empty<TResponse>().ToAsyncEnumerable();

    public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequestBase<TResponse> request,
        CancellationToken cancellationToken = default) => Array.Empty<TResponse>().ToAsyncEnumerable();
}