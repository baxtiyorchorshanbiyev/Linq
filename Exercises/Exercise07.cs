public static class Exercise07
{
    public static void Run()
    {
        var products = Data.Products
            .Where(product => product.IsActive)
            .Select(product => new
            {
                product.Name,
                product.Category,
                InvestmentScore = product.Price * product.Stock * (decimal)product.Rating
            })
            .Where(product => product.InvestmentScore >= 1_000_000m)
            .OrderByDescending(product => product.InvestmentScore)
            .Take(10);

        foreach (var product in products)
        {
            Console.WriteLine($"Name: {product.Name}, Category: {product.Category}, InvestmentScore: {product.InvestmentScore}");
        }
    }
}
