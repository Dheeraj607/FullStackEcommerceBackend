using ECommerceAPI.Models;

namespace ECommerceAPI.Data
{
    public static class ProductData
    {
       public static List<Product> Products = new List<Product>
{
    new Product { Id = 1, Name = "Smartphone", Price = 499.99M, Category = "Electronics", ImageUrl = "/assets/images/smartphone.jpg", IsInStock = true },
    new Product { Id = 2, Name = "Laptop", Price = 899.99M, Category = "Electronics", ImageUrl = "/assets/images/laptop.jpg", IsInStock = true },
    new Product { Id = 3, Name = "Smartwatch", Price = 199.99M, Category = "Electronics", ImageUrl = "/assets/images/smartwatch.jpg", IsInStock = false },
    new Product { Id = 4, Name = "Bluetooth Speaker", Price = 79.99M, Category = "Electronics", ImageUrl = "/assets/images/speaker.jpg", IsInStock = true },
    new Product { Id = 5, Name = "Headphones", Price = 129.99M, Category = "Electronics", ImageUrl = "/assets/images/headphones.jpg", IsInStock = true },
    
    
    new Product { Id = 6, Name = "Sneakers", Price = 59.99M, Category = "Fashion", ImageUrl = "/assets/images/sneakers.jpg", IsInStock = false },
    new Product { Id = 7, Name = "Backpack", Price = 39.99M, Category = "Fashion", ImageUrl = "/assets/images/backpack.jpg", IsInStock = true },
    new Product { Id = 8, Name = "T-Shirt", Price = 19.99M, Category = "Fashion", ImageUrl = "/assets/images/tshirt.jpg", IsInStock = true },
    new Product { Id = 9, Name = "Jeans", Price = 49.99M, Category = "Fashion", ImageUrl = "/assets/images/jeans.jpg", IsInStock = true },
    new Product { Id = 10, Name = "Jacket", Price = 99.99M, Category = "Fashion", ImageUrl = "/assets/images/jacket.jpg", IsInStock = false },


    // Home & Kitchen
    new Product { Id = 11, Name = "Coffee Maker", Price = 79.99M, Category = "Home & Kitchen", ImageUrl = "/assets/images/coffeemaker.jpg", IsInStock = true },
    new Product { Id = 12, Name = "Vacuum Cleaner", Price = 149.99M, Category = "Home & Kitchen", ImageUrl = "/assets/images/vacuum.jpg", IsInStock = true },
    new Product { Id = 13, Name = "Microwave Oven", Price = 199.99M, Category = "Home & Kitchen", ImageUrl = "/assets/images/microwave.jpg", IsInStock = true },
    new Product { Id = 14, Name = "Air Fryer", Price = 129.99M, Category = "Home & Kitchen", ImageUrl = "/assets/images/airfryer.jpg", IsInStock = false },
    new Product { Id = 15, Name = "Blender", Price = 49.99M, Category = "Home & Kitchen", ImageUrl = "/assets/images/blender.jpg", IsInStock = true },

    // Books
    new Product { Id = 16, Name = "Novel - The Great Gatsby", Price = 14.99M, Category = "Books", ImageUrl = "/assets/images/gatsby.jpg", IsInStock = true },
    new Product { Id = 17, Name = "Self-help - Atomic Habits", Price = 24.99M, Category = "Books", ImageUrl = "/assets/images/atomichabits.jpg", IsInStock = true },
    new Product { Id = 18, Name = "Programming - C# in Depth", Price = 39.99M, Category = "Books", ImageUrl = "/assets/images/csharp.jpg", IsInStock = true },
    new Product { Id = 19, Name = "Cookbook - Italian Recipes", Price = 29.99M, Category = "Books", ImageUrl = "/assets/images/cookbook.jpg", IsInStock = false },
    new Product { Id = 20, Name = "Biography - Steve Jobs", Price = 19.99M, Category = "Books", ImageUrl = "/assets/images/stevejobs.jpg", IsInStock = true },

    // Sports
    new Product { Id = 21, Name = "Football", Price = 25.99M, Category = "Sports", ImageUrl = "/assets/images/football.jpg", IsInStock = true },
    new Product { Id = 22, Name = "Basketball", Price = 29.99M, Category = "Sports", ImageUrl = "/assets/images/basketball.jpg", IsInStock = true },
    new Product { Id = 23, Name = "Yoga Mat", Price = 19.99M, Category = "Sports", ImageUrl = "/assets/images/yogamat.jpg", IsInStock = false },
    new Product { Id = 24, Name = "Tennis Racket", Price = 89.99M, Category = "Sports", ImageUrl = "/assets/images/racket.jpg", IsInStock = true },
    new Product { Id = 25, Name = "Dumbbells Set", Price = 59.99M, Category = "Sports", ImageUrl = "/assets/images/dumbbells.jpg", IsInStock = true }
};

    }
}
