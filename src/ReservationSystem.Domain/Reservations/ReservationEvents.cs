using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public sealed record ReservationCreated(Guid ReservationId, Guid ResourceId, string CustomerId, DateTimeOffset Start, DateTimeOffset End) : DomainEvent;

public sealed record ReservationCancelled(Guid ReservationId, Guid ResourceId) : DomainEvent;
