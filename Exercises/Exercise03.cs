public static class Exercise03
{
    public static void Run()
    {
        var groups = Data.Products
            .GroupBy(product => product.Category)
            .OrderByDescending(group => group.Key);

        foreach (var group in groups)
        {
            var products = group
                .OrderByDescending(product => product.Price)
                .Take(2);

            foreach (var product in products)
            {
                Console.WriteLine($"Category: {group.Key}, Name: {product.Name}, Price: {product.Price}");
            }
        }
    }
}
