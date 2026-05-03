
using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    return cache.GetOrCreate("products", entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return new[]
        {
            new ProductDto(1, "Laptop", 1200.50, 25, new CategoryDto(101, "Electronics")),
            new ProductDto(2, "Headphones", 50.00, 100, new CategoryDto(102, "Accessories"))
        };
    });
});

app.Run();
