public class Product
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Brand { get; init; } = "";
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public double Rating { get; init; }
    public bool IsActive { get; init; }
}

public static class Data
{
    public static List<Product> Products { get; } =
    [
        new() { Id = 1, Name = "Laptop Aspire 5", Category = "Texnika", Brand = "Acer", Price = 7_800_000m, Stock = 8, Rating = 4.6, IsActive = true },
        new() { Id = 2, Name = "MacBook Air", Category = "Texnika", Brand = "Apple", Price = 14_500_000m, Stock = 4, Rating = 4.9, IsActive = true },
        new() { Id = 3, Name = "Galaxy S24", Category = "Telefonlar", Brand = "Samsung", Price = 9_200_000m, Stock = 12, Rating = 4.8, IsActive = true },
        new() { Id = 4, Name = "iPhone 15", Category = "Telefonlar", Brand = "Apple", Price = 11_300_000m, Stock = 6, Rating = 4.7, IsActive = true },
        new() { Id = 5, Name = "Redmi Note 13", Category = "Telefonlar", Brand = "Xiaomi", Price = 2_100_000m, Stock = 18, Rating = 4.4, IsActive = true },
        new() { Id = 6, Name = "Samsung 27 Monitor", Category = "Texnika", Brand = "Samsung", Price = 2_700_000m, Stock = 7, Rating = 4.5, IsActive = true },
        new() { Id = 7, Name = "Wireless Keyboard", Category = "Aksessuarlar", Brand = "Logitech", Price = 420_000m, Stock = 25, Rating = 4.3, IsActive = true },
        new() { Id = 8, Name = "MX Master 3S", Category = "Aksessuarlar", Brand = "Logitech", Price = 1_350_000m, Stock = 9, Rating = 4.8, IsActive = true },
        new() { Id = 9, Name = "Noise Cancelling Headphones", Category = "Aksessuarlar", Brand = "Sony", Price = 3_100_000m, Stock = 5, Rating = 4.7, IsActive = true },
        new() { Id = 10, Name = "C# dasturlash asoslari", Category = "Kitoblar", Brand = "IT Books", Price = 180_000m, Stock = 30, Rating = 4.6, IsActive = true },
        new() { Id = 11, Name = "Clean Code", Category = "Kitoblar", Brand = "Pearson", Price = 250_000m, Stock = 14, Rating = 4.9, IsActive = true },
        new() { Id = 12, Name = "Algorithms Guide", Category = "Kitoblar", Brand = "Manning", Price = 340_000m, Stock = 11, Rating = 4.5, IsActive = true },
        new() { Id = 13, Name = "Cotton T-Shirt", Category = "Kiyim", Brand = "Basic", Price = 95_000m, Stock = 40, Rating = 4.1, IsActive = true },
        new() { Id = 14, Name = "Classic Hoodie", Category = "Kiyim", Brand = "Basic", Price = 260_000m, Stock = 22, Rating = 4.4, IsActive = true },
        new() { Id = 15, Name = "Running Shoes", Category = "Poyabzal", Brand = "Nike", Price = 1_180_000m, Stock = 13, Rating = 4.6, IsActive = true },
        new() { Id = 16, Name = "Classic Sneakers", Category = "Poyabzal", Brand = "Adidas", Price = 980_000m, Stock = 16, Rating = 4.5, IsActive = true },
        new() { Id = 17, Name = "Bluetooth Speaker", Category = "Audio", Brand = "JBL", Price = 890_000m, Stock = 19, Rating = 4.7, IsActive = true },
        new() { Id = 18, Name = "Portable Speaker", Category = "Audio", Brand = "Sony", Price = 1_450_000m, Stock = 8, Rating = 4.6, IsActive = true },
        new() { Id = 19, Name = "Smart Watch", Category = "Aksessuarlar", Brand = "Samsung", Price = 1_950_000m, Stock = 10, Rating = 4.5, IsActive = true },
        new() { Id = 20, Name = "Fitness Band", Category = "Aksessuarlar", Brand = "Xiaomi", Price = 620_000m, Stock = 21, Rating = 4.2, IsActive = true },
        new() { Id = 21, Name = "Espresso Machine", Category = "Maishiy texnika", Brand = "De'Longhi", Price = 3_600_000m, Stock = 3, Rating = 4.8, IsActive = true },
        new() { Id = 22, Name = "Electric Kettle", Category = "Maishiy texnika", Brand = "Braun", Price = 780_000m, Stock = 17, Rating = 4.3, IsActive = true },
        new() { Id = 23, Name = "Air Fryer", Category = "Maishiy texnika", Brand = "Tefal", Price = 1_650_000m, Stock = 6, Rating = 4.6, IsActive = true },
        new() { Id = 24, Name = "Vacuum Cleaner", Category = "Maishiy texnika", Brand = "Dyson", Price = 5_400_000m, Stock = 2, Rating = 4.9, IsActive = true },
        new() { Id = 25, Name = "Mechanical Pencil", Category = "Kanselyariya", Brand = "Pentel", Price = 48_000m, Stock = 55, Rating = 4.4, IsActive = true },
        new() { Id = 26, Name = "Notebook A5", Category = "Kanselyariya", Brand = "Moleskine", Price = 120_000m, Stock = 35, Rating = 4.5, IsActive = true },
        new() { Id = 27, Name = "Gel Pen Set", Category = "Kanselyariya", Brand = "Pilot", Price = 75_000m, Stock = 44, Rating = 4.2, IsActive = true },
        new() { Id = 28, Name = "Desk Lamp", Category = "Uy uchun", Brand = "IKEA", Price = 310_000m, Stock = 15, Rating = 4.1, IsActive = true },
        new() { Id = 29, Name = "Office Chair", Category = "Uy uchun", Brand = "IKEA", Price = 1_900_000m, Stock = 5, Rating = 4.5, IsActive = true },
        new() { Id = 30, Name = "Standing Desk", Category = "Uy uchun", Brand = "Autonomous", Price = 4_800_000m, Stock = 3, Rating = 4.7, IsActive = true },
        new() { Id = 31, Name = "Yoga Mat", Category = "Sport", Brand = "Adidas", Price = 280_000m, Stock = 24, Rating = 4.3, IsActive = true },
        new() { Id = 32, Name = "Dumbbell Set", Category = "Sport", Brand = "Reebok", Price = 1_300_000m, Stock = 9, Rating = 4.6, IsActive = true },
        new() { Id = 33, Name = "Football Ball", Category = "Sport", Brand = "Nike", Price = 360_000m, Stock = 20, Rating = 4.4, IsActive = true },
        new() { Id = 34, Name = "Backpack", Category = "Sumkalar", Brand = "Deuter", Price = 920_000m, Stock = 12, Rating = 4.6, IsActive = true },
        new() { Id = 35, Name = "Travel Suitcase", Category = "Sumkalar", Brand = "Samsonite", Price = 2_350_000m, Stock = 7, Rating = 4.8, IsActive = true },
        new() { Id = 36, Name = "Leather Wallet", Category = "Aksessuarlar", Brand = "Fossil", Price = 750_000m, Stock = 18, Rating = 4.2, IsActive = true },
        new() { Id = 37, Name = "Sunglasses", Category = "Aksessuarlar", Brand = "Ray-Ban", Price = 1_550_000m, Stock = 10, Rating = 4.7, IsActive = true },
        new() { Id = 38, Name = "Face Cream", Category = "Go'zallik", Brand = "Nivea", Price = 145_000m, Stock = 32, Rating = 4.1, IsActive = true },
        new() { Id = 39, Name = "Perfume", Category = "Go'zallik", Brand = "Chanel", Price = 2_900_000m, Stock = 4, Rating = 4.8, IsActive = true },
        new() { Id = 40, Name = "Electric Toothbrush", Category = "Go'zallik", Brand = "Oral-B", Price = 1_250_000m, Stock = 11, Rating = 4.5, IsActive = true },
        new() { Id = 41, Name = "Car Charger", Category = "Avtomobil", Brand = "Anker", Price = 180_000m, Stock = 27, Rating = 4.4, IsActive = true },
        new() { Id = 42, Name = "Dash Cam", Category = "Avtomobil", Brand = "Xiaomi", Price = 1_100_000m, Stock = 8, Rating = 4.3, IsActive = true },
        new() { Id = 43, Name = "Phone Holder", Category = "Avtomobil", Brand = "Baseus", Price = 95_000m, Stock = 36, Rating = 4.0, IsActive = true },
        new() { Id = 44, Name = "Board Game", Category = "O'yinlar", Brand = "Hasbro", Price = 460_000m, Stock = 14, Rating = 4.6, IsActive = true },
        new() { Id = 45, Name = "Puzzle 1000", Category = "O'yinlar", Brand = "Ravensburger", Price = 220_000m, Stock = 23, Rating = 4.5, IsActive = true },
        new() { Id = 46, Name = "LEGO Creator", Category = "O'yinlar", Brand = "LEGO", Price = 1_480_000m, Stock = 7, Rating = 4.9, IsActive = true },
        new() { Id = 47, Name = "Gaming Mouse", Category = "Aksessuarlar", Brand = "Razer", Price = 780_000m, Stock = 0, Rating = 4.7, IsActive = false },
        new() { Id = 48, Name = "Mechanical Keyboard", Category = "Aksessuarlar", Brand = "Corsair", Price = 1_720_000m, Stock = 0, Rating = 4.8, IsActive = false },
        new() { Id = 49, Name = "Curved Monitor", Category = "Texnika", Brand = "Samsung", Price = 5_900_000m, Stock = 0, Rating = 4.6, IsActive = false },
        new() { Id = 50, Name = "Digital Camera", Category = "Texnika", Brand = "Canon", Price = 8_600_000m, Stock = 2, Rating = 4.7, IsActive = true },
        new() { Id = 51, Name = "Mirrorless Camera", Category = "Texnika", Brand = "Sony", Price = 12_800_000m, Stock = 1, Rating = 4.9, IsActive = true },
        new() { Id = 52, Name = "Action Camera", Category = "Texnika", Brand = "GoPro", Price = 4_200_000m, Stock = 5, Rating = 4.6, IsActive = true },
        new() { Id = 53, Name = "Tripod", Category = "Aksessuarlar", Brand = "Manfrotto", Price = 680_000m, Stock = 13, Rating = 4.4, IsActive = true },
        new() { Id = 54, Name = "Power Bank", Category = "Aksessuarlar", Brand = "Anker", Price = 390_000m, Stock = 29, Rating = 4.5, IsActive = true },
        new() { Id = 55, Name = "USB-C Hub", Category = "Aksessuarlar", Brand = "Baseus", Price = 510_000m, Stock = 16, Rating = 4.3, IsActive = true },
        new() { Id = 56, Name = "External SSD 1TB", Category = "Texnika", Brand = "Samsung", Price = 1_390_000m, Stock = 10, Rating = 4.8, IsActive = true },
        new() { Id = 57, Name = "Printer", Category = "Texnika", Brand = "HP", Price = 2_250_000m, Stock = 6, Rating = 4.2, IsActive = true },
        new() { Id = 58, Name = "Router", Category = "Texnika", Brand = "TP-Link", Price = 840_000m, Stock = 20, Rating = 4.4, IsActive = true },
        new() { Id = 59, Name = "Smart Plug", Category = "Uy uchun", Brand = "TP-Link", Price = 215_000m, Stock = 26, Rating = 4.3, IsActive = true },
        new() { Id = 60, Name = "Robot Vacuum", Category = "Maishiy texnika", Brand = "Xiaomi", Price = 6_200_000m, Stock = 3, Rating = 4.7, IsActive = true }
    ];
}