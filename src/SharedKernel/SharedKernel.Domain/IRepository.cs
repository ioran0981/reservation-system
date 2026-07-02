namespace SharedKernel.Domain;

public interface IRepository<TAggregate, in TId>
    where TAggregate : IAggregateRoot
    where TId : ValueObject
{
    Task<TAggregate?> LoadAsync(TId id, CancellationToken ct);

    Task SaveAsync(TAggregate aggregate, CancellationToken ct);
}
