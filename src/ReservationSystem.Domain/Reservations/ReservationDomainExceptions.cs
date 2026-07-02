using SharedKernel.Domain;

namespace ReservationSystem.Domain.Reservations;

public sealed class TimeSlotException(string title, string details) : DomainRuleException(title, details);

public sealed class ReservationException(string title, string details) : DomainRuleException(title, details);
