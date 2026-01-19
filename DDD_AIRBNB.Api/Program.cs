using DDD_AIRBNB.Application.AccommodationServices;
using DDD_AIRBNB.Application.HostServices;
using DDD_AIRBNB.Application.Services;
using DDD_AIRBNB.Domain.Entities;
using DDD_AIRBNB.Domain.Repositories;
using DDD_AIRBNB.Infrastructure.Persistence;
using DDD_AIRBNB.Application.ValueObjects;
using DDD_AIRBNB.Domain.ValueObjects;
using DDD_AIRBNB.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IRepository<AccommodationEntity, Guid>, InMemoryAccomodationRepository>();
builder.Services.AddSingleton<IRepository<HostEntity, Guid>, InMemoryHostRepository>();

builder.Services.AddSingleton<IValueObjectRepository<AccommodationDetails>, InMemoryAccommodationDetailsRepository>();
builder.Services.AddSingleton<IValueObjectRepository<Address>, InMemoryAddressRepository>();
builder.Services.AddSingleton<IValueObjectRepository<PointCoords>, InMemoryPointCoordsRepository>();

builder.Services.AddScoped<CreateAccommodationService>();
builder.Services.AddScoped<HostService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
