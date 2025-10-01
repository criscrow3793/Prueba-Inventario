using Microsoft.EntityFrameworkCore;
using StockProductosService.Configuration;
using StockProductosService.Repositoty;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IStockProductosRepository,StockProductosRepository>();


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DbContextStockProducto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient("ProductosService", c =>
{
    c.BaseAddress = new Uri("http://localhost:5167");
});

builder.Services.AddEndpointsApiExplorer();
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





if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers(); 

app.Run();
