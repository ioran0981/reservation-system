using MongoDB.Driver;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Infrastructure.MongoDb;

public sealed class MongoReservationsRepository(IMongoDatabase database) : IReservationsRepository
{
    private readonly IMongoCollection<Reservation> _collection = database.GetCollection<Reservation>("reservations");

    public async Task<Reservation?> LoadAsync(ReservationId id, CancellationToken ct)
    {
        var filter = Builders<Reservation>.Filter.Eq(r => r.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    public async Task SaveAsync(Reservation aggregate, CancellationToken ct)
    {
        var filter = Builders<Reservation>.Filter.Eq(r => r.Id, aggregate.Id);
        await _collection.ReplaceOneAsync(filter, aggregate, new ReplaceOptions { IsUpsert = true }, ct);
    }

    public async Task<IReadOnlyCollection<Reservation>> GetActiveByResourceAsync(ResourceId resourceId, CancellationToken ct)
    {
        var filter = Builders<Reservation>.Filter.And(
            Builders<Reservation>.Filter.Eq(r => r.ResourceId, resourceId),
            Builders<Reservation>.Filter.Eq(r => r.Status, ReservationStatus.Confirmed));

        return await _collection.Find(filter).ToListAsync(ct);
    }
}
