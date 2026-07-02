namespace ReservationSystem.Application.Contracts.Actors;

// Thrown when a caller can't acquire the distributed lock for an actor within the retry budget
// (someone else holds it) - this is an expected, retry-able condition, not a system failure.
public sealed class ActorLockException(string actorType, string actorId)
    : Exception($"Could not acquire lock for actor {actorType}:{actorId}")
{
    public string ActorType { get; } = actorType;

    public string ActorId { get; } = actorId;
}
