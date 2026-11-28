using Application;
using Application.Knjige;
using Infrastruktura;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<BibliotekaContext>();
builder.Services.AddScoped<IBibliotekaContext>(sp=>sp.GetRequiredService<BibliotekaContext>());

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(VratiSveKnjigeQuery).Assembly));

builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();

var app = builder.Build();


app.MapMcp("/mcp");


app.Run();

