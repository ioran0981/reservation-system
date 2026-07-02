namespace ReservationSystem.Domain.Reservations;

// The double-booking guarantee lives in ResourceActor (Redis lock), not here - this class only
// encodes invariants of "creating a reservation" as a business operation.
public class CreateReservationManager
{
    public Reservation Run(ResourceId resourceId, string customerId, TimeSlot timeSlot) =>
        Reservation.Create(resourceId, customerId, timeSlot);
}
