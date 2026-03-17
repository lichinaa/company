using OrderPricingSystem.Models;
using OrderPricingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// GET /api/pricing/calculate
app.MapGet("/api/pricing/calculate",
        (string productId, int quantity, string country) =>
        {
            var request = new OrderRequest
            {
                ProductId = productId,
                Quantity = quantity,
                Country = country
            };

            var pricingService = new PricingService();

            try
            {
                var response = pricingService.CalculatePrice(request);
                return Results.Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            catch (FileNotFoundException ex)
            {
                return Results.Problem(ex.Message);
            }
        })
    .WithName("CalculatePricing")
    .WithOpenApi();

app.Run();
