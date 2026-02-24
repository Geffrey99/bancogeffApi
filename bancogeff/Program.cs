using bancogeff.Data;
using bancogeff.Models;
using Microsoft.EntityFrameworkCore;
using bancogeff.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registro de servicioss --- 
builder.Services.AddDbContext<TableDB>(options =>
    options.UseSqlite("Data Source=movimientos.db"));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
//ok seed de datos c0n SCOPE para facilitar la prueba sin inseccion manual 
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TableDB>();

    if (!context.Movimientos.Any())
    {
        context.Movimientos.AddRange(
            new Movimiento
            {
                FechaOperacion = DateTime.Now.AddDays(-5),
                FechaValor = DateTime.Now.AddDays(-5),
                Importe = 1500,
                Descripcion = "Salario mensual",
                Categoria = "Salario"
            },
            new Movimiento
            {
                FechaOperacion = DateTime.Now.AddDays(-3),
                FechaValor = DateTime.Now.AddDays(-3),
                Importe = -200,
                Descripcion = "Factura luz",
                Categoria = "Servicios"
            },
            new Movimiento
            {
                FechaOperacion = DateTime.Now.AddDays(-1),
                FechaValor = DateTime.Now.AddDays(-1),
                Importe = -50,
                Descripcion = "Supermercado",
                Categoria = "Alimentacion"
            }
        );

        context.SaveChanges();
    }
}

app.Run();
