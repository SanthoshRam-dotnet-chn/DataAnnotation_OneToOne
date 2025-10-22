using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();

        // Create or recreate database
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        // Create a User with an associated Passport
        var user = new User
        {
            Username = "alice_wonder",
            Passport = new Passport
            {
                PassportNumber = "Z123456789"
            }
        };

        // Add user (and passport due to navigation property)
        context.Users.Add(user);
        context.SaveChanges();
        // Create a user and an associated passport
        var user1 = new User
        {
            Username = "bob_marley",
            Passport = new Passport
            {
                PassportNumber = "A12345678"
            }
        };

        // Add user with related passport using navigation property
        context.Users.Add(user1);

        // Save all changes (inserts both User and Passport)
        context.SaveChanges();
        Console.WriteLine("User and Passport have been added successfully.");


        // Fetch and print the data with related Passport
        var savedUser = context.Users.Include(u => u.Passport).FirstOrDefault(u => u.Username == "alice_wonder");
        Console.WriteLine($"User: {savedUser.Username}");
        Console.WriteLine($"Passport Number: {savedUser.Passport.PassportNumber}");
    }
}