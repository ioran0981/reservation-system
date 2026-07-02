namespace ReservationSystem.Infrastructure.Redis;

// Maps an actor interface (e.g. IResourceActor) to a concrete constructor, so ActorFactory
// stays generic instead of hard-coding a switch over every actor type it supports.
public sealed class ActorRegistry
{
    private readonly Dictionary<Type, Func<string, object>> _constructors = [];

    public void Register<TActor>(Func<string, object> constructor) => _constructors[typeof(TActor)] = constructor;

    public object Construct(Type actorType, string actorId) =>
        _constructors.TryGetValue(actorType, out var constructor)
            ? constructor(actorId)
            : throw new InvalidOperationException($"No actor registered for {actorType.Name}");
}
