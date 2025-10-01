using Microsoft.EntityFrameworkCore;
using TransaccionesService.Configuration;
using TransaccionesService.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ITransaccionesRepository, TransaccionesRepository>();

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DbContextTransacciones>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient("ProductosService", c =>
{
    c.BaseAddress = new Uri("http://localhost:5167");
});
builder.Services.AddHttpClient("StockProductosService", c =>
{
    c.BaseAddress = new Uri("http://localhost:5027");
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("InventarioFront",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
var app = builder.Build();
app.UseCors("InventarioFront");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();  

app.Run();


