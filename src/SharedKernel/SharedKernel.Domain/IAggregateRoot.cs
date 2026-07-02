namespace SharedKernel.Domain;

public interface IAggregateRoot
{
    void AddDomainEvent(DomainEvent domainEvent);

    void ClearEvents();
}
