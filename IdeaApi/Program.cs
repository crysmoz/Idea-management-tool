using IdeaApi.Data;
using IdeaApi.dtos;
using IdeaApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
builder.AddIdeaStoreDb();
var app = builder.Build();
app.MigrateDb();

app.MapGet("/", () => "Hello World!");

app.Run();
