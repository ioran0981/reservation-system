using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public class Reservation : AggregateRoot<ReservationId>
{
    // Parameterless constructor kept for the MongoDB driver's BSON deserialization -
    // application code must always go through Create().
    private Reservation()
    {
    }

    private Reservation(ReservationId id, ResourceId resourceId, string customerId, TimeSlot timeSlot, ReservationStatus status)
        : base(id)
    {
        ResourceId = resourceId;
        CustomerId = customerId;
        TimeSlot = timeSlot;
        Status = status;
    }

    public ResourceId ResourceId { get; private set; } = default!;

    public string CustomerId { get; private set; } = default!;

    public TimeSlot TimeSlot { get; private set; } = default!;

    public ReservationStatus Status { get; private set; }

    public static Reservation Create(ResourceId resourceId, string customerId, TimeSlot timeSlot)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            throw new ReservationException("Customer required", "A reservation must belong to a customer");
        }

        var reservation = new Reservation(ReservationId.New, resourceId, customerId, timeSlot, ReservationStatus.Confirmed);
        reservation.AddDomainEvent(new ReservationCreated(reservation.Id, resourceId, customerId, timeSlot.Start, timeSlot.End));
        return reservation;
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
        {
            throw new ReservationException("Already cancelled", $"Reservation {Id} is already cancelled");
        }

        Status = ReservationStatus.Cancelled;
        AddDomainEvent(new ReservationCancelled(Id, ResourceId));
    }
}
