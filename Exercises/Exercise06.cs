public static class Exercise06
{
    public static void Run()
    {
        int pageSize = 10;
        int pageNumber = 2;

        var products = Data.Products
            .OrderBy(product => product.Brand)
            .ThenBy(product => product.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new
            {
                product.Brand,
                product.Name
            });

        foreach (var product in products)
        {
            Console.WriteLine($"Brand: {product.Brand}, Name: {product.Name}");
        }
    }
}
