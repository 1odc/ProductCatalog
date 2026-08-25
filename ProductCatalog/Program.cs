using ProductCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSingleton<ProductCatalog.Services.ProductService>();
builder.Services.AddSingleton<ProductCatalog.Services.CategoryStatsService>();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.MapGet("/products", (ProductCatalog.Services.ProductService service) => service.GetAll());

app.MapGet("/products/{id}", (int id, ProductCatalog.Services.ProductService service) =>
{
    return service.GetById(id) is { } product
        ? Results.Ok(product)
        : Results.NotFound();
});
app.MapGet("/products/cheapest", (ProductCatalog.Services.ProductService service) =>
{
    return service.GetLowestPrice();
});
app.MapGet("/products/priciest", (ProductCatalog.Services.ProductService service) =>
{
    return service.GetHighestPrice();
});
app.MapGet("/products/in-stock", (ProductCatalog.Services.ProductService service) =>
{
    return service.GetInStock();
});
app.MapGet("/products/category/{category}", (string category, ProductCatalog.Services.ProductService service) =>
{
    return service.GetByCategory(category) is { } product
        ? Results.Ok(product)
        : Results.NotFound();
});
app.MapGet("/products/brand/{brand}", (string brand, ProductCatalog.Services.ProductService service) =>
{
    return service.GetBrand(brand) is { } product
        ? Results.Ok(product)
        : Results.NotFound();
});
app.MapGet("/api/ping", () =>
{
    return new { status = "ok", time = DateTime.UtcNow };
});
app.MapGet("/products/expensive/{minPrice}", (decimal minPrice, ProductCatalog.Services.ProductService service) =>
{
    return service.GetMoreExpensive(minPrice) is { } product
        ? Results.Ok(product)
        : Results.NotFound();
});
app.MapGet("/categories/stats", (ProductCatalog.Services.CategoryStatsService statsService) =>
{
    return statsService.GetCountByCategory();
}); 


//app.MapGet("/weatherforecast", () =>
//{
//    var forecast = Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast");

app.Run();
