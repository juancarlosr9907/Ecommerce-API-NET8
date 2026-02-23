using System;
using ApiEcommerce.Models;
using Microsoft.AspNetCore.Identity;

namespace ApiEcommerce.Data;

public class DataSeeder
{
    public static void SeeData(AplicationDbContext appContext)
    {
        // Seeding de Roles
        if (!appContext.Roles.Any())
        {
            appContext.Roles.AddRange(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "2", Name = "User", NormalizedName = "USER" }
            );
            appContext.SaveChanges();
        }

        // Seeding de Categorías
        if (!appContext.Categories.Any())
        {
            appContext.Categories.AddRange(
                new Category { Name = "Ropa y accesorios", CreationDate = DateTime.Now },
                new Category { Name = "Electrónicos", CreationDate = DateTime.Now },
                new Category { Name = "Deportes", CreationDate = DateTime.Now },
                new Category { Name = "Hogar", CreationDate = DateTime.Now },
                new Category { Name = "Libros", CreationDate = DateTime.Now }
            );
            appContext.SaveChanges();
        }

        // Seeding de Usuario Administrador
        if (!appContext.ApplicationUsers.Any())
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var adminUser = new ApplicationUser
            {
                Id = "admin-001",
                UserName = "admin@admin.com",
                NormalizedUserName = "ADMIN@ADMIN.COM",
                Email = "admin@admin.com",
                NormalizedEmail = "ADMIN@ADMIN.COM",
                EmailConfirmed = true,
                Name = "Administrador"
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

            var regularUser = new ApplicationUser
            {
                Id = "user-001",
                UserName = "user@user.com",
                NormalizedUserName = "USER@USER.COM",
                Email = "user@user.com",
                NormalizedEmail = "USER@USER.COM",
                EmailConfirmed = true,
                Name = "Usuario Regular"
            };
            regularUser.PasswordHash = hasher.HashPassword(regularUser, "User123!");

            appContext.ApplicationUsers.AddRange(adminUser, regularUser);
            appContext.SaveChanges();
        }

        // Seeding de UserRoles
        if (!appContext.UserRoles.Any())
        {
            appContext.UserRoles.AddRange(
                new IdentityUserRole<string> { UserId = "admin-001", RoleId = "1" },
                new IdentityUserRole<string> { UserId = "user-001", RoleId = "2" }
            );
            appContext.SaveChanges();
        }

        // Seeding de Productos
        if (!appContext.Products.Any())
        {
            var cat1 = appContext.Categories.Find(1)!;
            var cat2 = appContext.Categories.Find(2)!;
            var cat3 = appContext.Categories.Find(3)!;
            var cat4 = appContext.Categories.Find(4)!;
            var cat5 = appContext.Categories.Find(5)!;

            appContext.Products.AddRange(
                new Product { Name = "Camiseta Básica", Description = "Camiseta de algodón 100%", Price = 25.99m, SKU = "PROD-001-CAM-M", Stock = 50, CategoryId = 1, category = cat1, ImgUrl = "https://placehold.co/300x300", CreationDate = DateTime.Now },
                new Product { Name = "Smartphone Galaxy", Description = "Teléfono inteligente con 128GB", Price = 599.99m, SKU = "PROD-002-PHO-BLK", Stock = 25, CategoryId = 2, category = cat2, ImgUrl = "https://placehold.co/300x300", CreationDate = DateTime.Now },
                new Product { Name = "Pelota de Fútbol", Description = "Pelota oficial FIFA", Price = 45.00m, SKU = "PROD-003-BAL-WHT", Stock = 30, CategoryId = 3, category = cat3, ImgUrl = "https://placehold.co/300x300", CreationDate = DateTime.Now },
                new Product { Name = "Lámpara de Mesa", Description = "Lámpara LED regulable", Price = 89.99m, SKU = "PROD-004-LAM-WHT", Stock = 15, CategoryId = 4, category = cat4, ImgUrl = "https://placehold.co/300x300", CreationDate = DateTime.Now },
                new Product { Name = "El Quijote", Description = "Novela clásica de Cervantes", Price = 19.99m, SKU = "PROD-005-LIB-ESP", Stock = 100, CategoryId = 5, category = cat5, ImgUrl = "https://placehold.co/300x300", CreationDate = DateTime.Now }
            );
            appContext.SaveChanges();
        }
    }
}
