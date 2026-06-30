using System.Data;
using gestionAutenticacion.Repository;
using gestionAutenticacion.Service;

using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectinoString = builder.Configuration.GetConnectionString("PostgresConection");
builder.Services.AddTransient<IDbConnection>((sp) => new NpgsqlConnection(connectinoString));

builder.Services.AddScoped<IUserAuthRepository, UserAuthRepository>();
builder.Services.AddScoped<UserAuthService>();

builder.Services.AddControllers();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();