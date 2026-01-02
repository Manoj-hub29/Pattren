using System;
using PattrenApp.Models;
using PattrenApp.Repositories;

class Program
{
    static void Main(string[] args)
    {
        // Create an instance of ProductRepository
        IRepository<Product> productRepo = new ProductRepository();

        // Add products to the repository
        productRepo.Add(new Product { Id = 1, Name = "Laptop", Price = 1000 });
        productRepo.Add(new Product { Id = 2, Name = "Phone", Price = 500 });

        // Get and display all products
        var products = productRepo.GetAll();
        foreach (var product in products)
        {
            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");
        }

        // Remove a product (e.g., remove the product with Id 1)
        var productToRemove = productRepo.GetById(1);
        if (productToRemove != null)
        {
            productRepo.Remove(productToRemove);
        }

        // Display remaining products
        Console.WriteLine("\nRemaining Products:");
        products = productRepo.GetAll();
        foreach (var product in products)
        {
            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");
        }
    }
}