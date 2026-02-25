using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infrastructure.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        // Seed categories
        var categories = new List<Category>
        {
            new() { Name = "Elektronik", Description = "Telefon, bilgisayar, tablet ve diğer elektronik ürünler" },
            new() { Name = "Giyim", Description = "Kadın, erkek ve çocuk giyim ürünleri" },
            new() { Name = "Ev & Yaşam", Description = "Ev dekorasyon, mobilya ve yaşam ürünleri" },
            new() { Name = "Spor", Description = "Spor giyim, ekipman ve aksesuarlar" },
            new() { Name = "Kitap", Description = "Roman, bilim, kişisel gelişim ve diğer kitaplar" }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        // Seed products
        var products = new List<Product>
        {
            new() { Name = "iPhone 15 Pro", Description = "Apple iPhone 15 Pro 256GB Titanium", Price = 64999.99m, Stock = 50, CategoryId = categories[0].Id, ImageUrl = "https://via.placeholder.com/400x400?text=iPhone+15+Pro" },
            new() { Name = "MacBook Air M3", Description = "Apple MacBook Air M3 çipli 15 inç 256GB", Price = 49999.99m, Stock = 30, CategoryId = categories[0].Id, ImageUrl = "https://via.placeholder.com/400x400?text=MacBook+Air" },
            new() { Name = "Samsung Galaxy S24", Description = "Samsung Galaxy S24 Ultra 256GB", Price = 54999.99m, Stock = 40, CategoryId = categories[0].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Galaxy+S24" },
            new() { Name = "Sony WH-1000XM5", Description = "Sony kablosuz gürültü engelleme kulaklık", Price = 9999.99m, Stock = 100, CategoryId = categories[0].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Sony+XM5" },
            new() { Name = "Erkek Slim Fit Gömlek", Description = "Pamuklu slim fit erkek gömlek, mavi", Price = 599.99m, Stock = 200, CategoryId = categories[1].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Gomlek" },
            new() { Name = "Kadın Trençkot", Description = "Su geçirmez kadın trençkot, bej", Price = 1499.99m, Stock = 80, CategoryId = categories[1].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Trenckot" },
            new() { Name = "Dekoratif Yastık Set", Description = "4'lü dekoratif kırlent seti, bohemian", Price = 349.99m, Stock = 150, CategoryId = categories[2].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Yastik+Set" },
            new() { Name = "LED Masa Lambası", Description = "Akıllı LED masa lambası, dokunmatik, 3 renk", Price = 249.99m, Stock = 120, CategoryId = categories[2].Id, ImageUrl = "https://via.placeholder.com/400x400?text=LED+Lamba" },
            new() { Name = "Nike Air Max 270", Description = "Nike Air Max 270 koşu ayakkabısı", Price = 3499.99m, Stock = 60, CategoryId = categories[3].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Nike+Air+Max" },
            new() { Name = "Yoga Matı", Description = "Kaymaz yüzey 6mm yoga matı, mor", Price = 199.99m, Stock = 200, CategoryId = categories[3].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Yoga+Mat" },
            new() { Name = "Atomik Alışkanlıklar", Description = "James Clear - Atomik Alışkanlıklar", Price = 89.99m, Stock = 500, CategoryId = categories[4].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Atomik" },
            new() { Name = "Clean Code", Description = "Robert C. Martin - Temiz Kod", Price = 119.99m, Stock = 300, CategoryId = categories[4].Id, ImageUrl = "https://via.placeholder.com/400x400?text=Clean+Code" }
        };

        await context.Products.AddRangeAsync(products);

        // Seed admin user (password: Admin123!)
        var adminUser = new User
        {
            Email = "admin@ecommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Admin User",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();
    }
}
