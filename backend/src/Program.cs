using Handcraft.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddWebServices(builder.Configuration, builder.Environment)
    .AddInfrastructureServices(builder.Configuration, builder.Environment)
    .AddBusinessModules();

var app = builder.Build();

app.UseWebApplication();
app.MapWebEndpoints();

await app.InitializeDevelopmentDataAsync();

app.Run();
