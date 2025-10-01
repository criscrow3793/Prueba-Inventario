using Microsoft.EntityFrameworkCore;
using ProductosService.Configuration;
using ProductosService.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IProductosRepository, ProductosRepository>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
builder.Services.AddControllers();  

builder.Services.AddOpenApi();
builder.Services.AddDbContext<DbContextProducto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddHttpClient("CategoriasService", c =>
{
    c.BaseAddress = new Uri("http://localhost:5158");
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

