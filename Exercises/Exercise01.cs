public static class Exercise01
{
    public static void Run()
    {
        var products = Data.Products
            .Where(product => product.IsActive && product.Stock <= 5 && product.Stock != 0)
            .OrderBy(product => product.Stock)
            .Select(product => new
            {
                product.Name,
                product.Stock,
                product.Rating
            });

        foreach (var product in products)
        {
            Console.WriteLine($"Nomi: {product.Name}, Zaxira: {product.Stock}, Reyting: {product.Rating}");
        }
    }
}
