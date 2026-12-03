using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddScoped<IMaterialRepositorio>(servicios =>
{
    string cadena = builder.Configuration.GetConnectionString("Biblioteca")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'Biblioteca'");
    return new MaterialRepositorioSql(cadena);
});

builder.Services.AddOpenApi();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
