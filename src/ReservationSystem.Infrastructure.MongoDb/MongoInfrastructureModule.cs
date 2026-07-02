using System.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Infrastructure.MongoDb;

public static class MongoInfrastructureModule
{
    private static readonly Lock RegistrationLock = new();
    private static bool _serializersRegistered;

    public static IServiceCollection RegisterMongoDbRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        EnsureSerializersRegistered();

        var connectionString = configuration.GetConnectionString("Mongo") ?? "mongodb://localhost:27017";
        var client = new MongoClient(connectionString);

        services.AddSingleton<IMongoDatabase>(_ => client.GetDatabase("reservation-system"));
        services.AddScoped<IReservationsRepository, MongoReservationsRepository>();

        return services;
    }

    private static void EnsureSerializersRegistered()
    {
        lock (RegistrationLock)
        {
            if (_serializersRegistered)
            {
                return;
            }

            BsonSerializer.RegisterSerializer(new ResourceIdSerializer());
            BsonSerializer.RegisterSerializer(new ReservationIdSerializer());
            BsonSerializer.RegisterSerializer(new TimeSlotSerializer());

            BsonClassMap.RegisterClassMap<Reservation>(cm =>
            {
                cm.AutoMap();

                // MapIdProperty(r => r.Id) requires Id to be declared directly on Reservation,
                // but it's inherited from Entity<TId> - map it by name after AutoMap instead.
                cm.SetIdMember(cm.GetMemberMap(nameof(Reservation.Id)));
                cm.SetIgnoreExtraElements(true);
            });

            _serializersRegistered = true;
        }
    }
}
