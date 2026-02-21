using SseDemo.Endpoints;
using SseDemo.Models;
using SseDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ChangeInfoProvider<Data>>();

var app = builder.Build();

app.MapSseEndpoints();

await app.RunAsync();
