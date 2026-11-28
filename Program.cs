using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Conexión a SQLite (la cadena está en appsettings.json)
builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Fase 1: cada operador se registra como IOperador (polimorfismo + inyección de dependencias)
builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

// Fase 2: servicio que evalúa expresiones RPN (no guarda estado, por eso es Singleton)
builder.Services.AddSingleton<IRpnService, RpnService>();

// Fase 4: servicio que guarda y consulta el historial (usa el DbContext, por eso es Scoped)
builder.Services.AddScoped<IHistorialService, HistorialService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
