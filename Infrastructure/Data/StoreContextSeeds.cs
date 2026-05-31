using System.Text.Json;
using Core.Entities;
using Infrastructure.Data;

namespace Infrastructure.Data;

public class StoreContextSeeds
{
    public static async Task SeedAsync(StoreContext context)
    {
        if (!context.products.Any())
        {
            var productsData = File.ReadAllText("../Infrastructure/Data/SeedData/products.json");
            var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            if(products == null) return;

            context.products.AddRange(products);
            await context.SaveChangesAsync();

        }
    }
}