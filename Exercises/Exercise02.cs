public static class Exercise02
{
    public static void Run()
    {
        string[] brands = ["Samsung", "Sony"];

        var products = Data.Products
            .Where(product =>
                (product.Category == "Telefonlar" || product.Category == "Texnika") &&
                product.IsActive &&
                brands.Contains(product.Brand))
            .OrderByDescending(product => product.Price)
            .Select(product => new
            {
                product.Name,
                product.Brand,
                product.Price
            });

        foreach (var product in products)
        {
            Console.WriteLine($"Nomi: {product.Name}, Brendi: {product.Brand}, Narxi: {product.Price}");
        }
    }
}
