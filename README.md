## Order Pricing System

This is a simple .NET 8 Web API that calculates order prices for products, including quantity-based discounts and country-specific tax.

The API exposes a single endpoint:

- **GET `/api/pricing/calculate`**  
  Query parameters: `productId`, `quantity`, `country`.

### How to run

1. Open a terminal in the `OrderPricingSystem` project folder.
2. Run:

   ```bash
   dotnet run
   ```

3. The API will start on a URL similar to `http://localhost:5262`.
4. Open the Swagger UI in your browser at:

   `http://localhost:5262/swagger`

### Test cases (manual results)

Product: `PROD-001` – Premium Widget, unit price: 12.00 EUR

- **Test Case 1** – `quantity=55`, `country=MK` → **finalPrice: 700.92 EUR**
- **Test Case 2** – `quantity=100`, `country=DE` → **finalPrice: 1224.00 EUR**
- **Test Case 3** – `quantity=25`, `country=USA` → **finalPrice: 330.00 EUR**

