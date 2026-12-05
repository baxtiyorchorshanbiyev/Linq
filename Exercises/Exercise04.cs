public static class Exercise04
{
    public static void Run()
    {
        var brands = Data.Products
            .GroupBy(product => product.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                ProductCount = group.Count(),
                AverageRating = group.Average(product => product.Rating),
                BestRating = group.Max(product => product.Rating)
            })
            .Where(brand => brand.AverageRating >= 4.5)
            .OrderByDescending(brand => brand.AverageRating);

        foreach (var brand in brands)
        {
            Console.WriteLine($"Brand: {brand.Brand}, Productlar soni: {brand.ProductCount}, O'rtacha reyting: {brand.AverageRating:F2}, Eng yaxshi reyting: {brand.BestRating}");
        }
    }
}
