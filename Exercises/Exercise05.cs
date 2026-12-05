public static class Exercise05
{
    public static void Run()
    {
        var brands = Data.Products
            .GroupBy(product => product.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                TotalStockValue = group.Sum(product => product.Stock * product.Price),
                ProductCount = group.Count()
            })
            .Where(brand => brand.TotalStockValue > 1_000_000m)
            .OrderByDescending(brand => brand.TotalStockValue);

        foreach (var brand in brands)
        {
            Console.WriteLine($"Brand: {brand.Brand}, TotalStockValue: {brand.TotalStockValue}, ProductCount: {brand.ProductCount}");
        }
    }
}
