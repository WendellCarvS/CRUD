var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var connectionString = builder.Configuration.GetConnectionString("Appconnection");

builder.Services.AppDbcone

app.Run();

