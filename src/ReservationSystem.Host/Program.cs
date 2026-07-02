using ReservationSystem.Application;
using ReservationSystem.Infrastructure.MongoDb;
using ReservationSystem.Infrastructure.Redis;
using ReservationSystem.WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddActors()
    .AddRedisCache(builder.Configuration)
    .RegisterMongoDbRepositories(builder.Configuration)
    .RegisterApplicationServices()
    .AddWebApi();

var app = builder.Build();

app.UseWebApi();

app.Run();

public partial class Program
{
}
