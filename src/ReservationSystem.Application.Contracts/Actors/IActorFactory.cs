namespace ReservationSystem.Application.Contracts.Actors;

public interface IActorFactory
{
    Task<TActor> GetActor<TActor>(string id) where TActor : class, IDisposable;
}
