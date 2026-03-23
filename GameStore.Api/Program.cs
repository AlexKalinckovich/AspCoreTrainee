using GameStore.Api.Endpoints.Game;
using GameStore.Api.Entity.Game;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

builder.Services.AddValidation();

app.MapGameEndpoints();

app.Run();