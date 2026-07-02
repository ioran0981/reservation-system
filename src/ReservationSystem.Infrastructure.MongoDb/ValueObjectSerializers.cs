using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Infrastructure.MongoDb;

// ResourceId/ReservationId wrap a Guid but aren't Guid themselves, so the driver needs to be
// told explicitly how to read/write them - otherwise it tries (and fails) to treat them as
// arbitrary POCOs.
public sealed class ResourceIdSerializer : SerializerBase<ResourceId>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, ResourceId value) =>
        context.Writer.WriteString(((Guid)value).ToString());

    public override ResourceId Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) =>
        Guid.Parse(context.Reader.ReadString());
}

public sealed class ReservationIdSerializer : SerializerBase<ReservationId>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, ReservationId value) =>
        context.Writer.WriteString(((Guid)value).ToString());

    public override ReservationId Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) =>
        Guid.Parse(context.Reader.ReadString());
}

public sealed class TimeSlotSerializer : SerializerBase<TimeSlot>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, TimeSlot value)
    {
        context.Writer.WriteStartDocument();
        context.Writer.WriteName("start");
        context.Writer.WriteDateTime(value.Start.ToUnixTimeMilliseconds());
        context.Writer.WriteName("end");
        context.Writer.WriteDateTime(value.End.ToUnixTimeMilliseconds());
        context.Writer.WriteEndDocument();
    }

    public override TimeSlot Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        context.Reader.ReadStartDocument();
        context.Reader.ReadName(Utf8NameDecoder.Instance);
        var start = DateTimeOffset.FromUnixTimeMilliseconds(context.Reader.ReadDateTime());
        context.Reader.ReadName(Utf8NameDecoder.Instance);
        var end = DateTimeOffset.FromUnixTimeMilliseconds(context.Reader.ReadDateTime());
        context.Reader.ReadEndDocument();
        return new TimeSlot(start, end);
    }
}
