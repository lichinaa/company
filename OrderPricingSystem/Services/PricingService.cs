using System.Text.Json;
using OrderPricingSystem.Models;

namespace OrderPricingSystem.Services;

public class PricingService
{
    public PricingResponse CalculatePrice(OrderRequest request)
    {
        var product = GetProduct(request.ProductId);

        if (product == null)
        {
            throw new InvalidOperationException($"Product with id '{request.ProductId}' was not found.");
        }

        decimal subtotal = request.Quantity * product.Price;

        decimal discountPct = CalculateDiscount(request.Quantity, subtotal);
        decimal discountAmount = subtotal * discountPct;

        decimal subtotalAfterDiscount = subtotal - discountAmount;

        decimal taxRate = GetTaxRate(request.Country);
        decimal taxAmount = subtotalAfterDiscount * taxRate;

        decimal finalPrice = subtotalAfterDiscount + taxAmount;

        return BuildResponse(
            product,
            request,
            subtotal,
            discountPct,
            discountAmount,
            subtotalAfterDiscount,
            taxRate,
            taxAmount,
            finalPrice);
    }

    private decimal CalculateDiscount(int quantity, decimal subtotal)
    {
        decimal discount = 0m;

        // Bug fix 1: use "greater than or equal to 500" (>= 500)
        if (subtotal >= 500m)
        {
            // Bug fix 2: use mutually exclusive ranges
            if (quantity >= 100)
            {
                discount = 0.15m;
            }
            else if (quantity >= 50)
            {
                discount = 0.10m;
            }
            else if (quantity >= 10)
            {
                discount = 0.05m;
            }
        }

        return discount;
    }

    private decimal GetTaxRate(string country)
    {
        return country.ToUpperInvariant() switch
        {
            "MK" => 0.18m,
            "DE" => 0.20m,
            "FR" => 0.20m,
            "USA" => 0.10m,
            _ => 0.20m
        };
    }

    private Product GetProduct(string productId)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "products.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("products.json file was not found.", filePath);
        }

        var json = File.ReadAllText(filePath);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var productsFile = JsonSerializer.Deserialize<ProductsFile>(json, options);

        if (productsFile == null || productsFile.Products == null)
        {
            throw new InvalidOperationException("products.json is invalid or empty.");
        }

        var product = productsFile.Products.FirstOrDefault(p => p.Id == productId);

        if (product == null)
        {
            throw new InvalidOperationException($"Product with id '{productId}' was not found.");
        }

        return product;
    }

    private PricingResponse BuildResponse(
        Product product,
        OrderRequest request,
        decimal subtotal,
        decimal discountPct,
        decimal discountAmount,
        decimal subtotalAfterDiscount,
        decimal taxRate,
        decimal taxAmount,
        decimal finalPrice)
    {
        return new PricingResponse
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            Country = request.Country,
            Subtotal = subtotal,
            Discount = new DiscountInfo
            {
                Percentage = discountPct,
                Amount = discountAmount
            },
            SubtotalAfterDiscount = subtotalAfterDiscount,
            Tax = new TaxInfo
            {
                Country = request.Country,
                Rate = taxRate,
                Amount = taxAmount
            },
            FinalPrice = finalPrice
        };
    }
}

