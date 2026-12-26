using System;
using Microsoft.AspNetCore.Identity;

namespace PasswordHashGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            var passwordHasher = new PasswordHasher<IdentityUser>();
            var dummyUser = new IdentityUser();
            
            var users = new[]
            {
                new { Username = "admin", Email = "admin@mining.com", Password = "Admin@123", HashPlaceholder = "PLACEHOLDER_PASSWORD_HASH_ADMIN" },
                new { Username = "company", Email = "company@mining.com", Password = "Company@123", HashPlaceholder = "PLACEHOLDER_PASSWORD_HASH_COMPANY" },
                new { Username = "dataentry", Email = "dataentry@mining.com", Password = "DataEntry@123", HashPlaceholder = "PLACEHOLDER_PASSWORD_HASH_DATAENTRY" },
                new { Username = "accountmanager", Email = "accountmanager@mining.com", Password = "AccountManager@123", HashPlaceholder = "PLACEHOLDER_PASSWORD_HASH_ACCOUNTMANAGER" }
            };
            
            Console.WriteLine("=".PadRight(70, '='));
            Console.WriteLine("PASSWORD HASH GENERATOR FOR MINING OBSERVATORY");
            Console.WriteLine("=".PadRight(70, '='));
            Console.WriteLine();
            
            Console.WriteLine("SQL UPDATE STATEMENTS:");
            Console.WriteLine("-".PadRight(70, '-'));
            Console.WriteLine();
            
            foreach (var user in users)
            {
                var passwordHash = passwordHasher.HashPassword(dummyUser, user.Password);
                Console.WriteLine($"-- User: {user.Username} ({user.Email})");
                Console.WriteLine($"UPDATE [AspNetUsers] SET [PasswordHash] = N'{passwordHash}' WHERE [Email] = '{user.Email}';");
                Console.WriteLine();
            }
            
            Console.WriteLine();
            Console.WriteLine("=".PadRight(70, '='));
            Console.WriteLine("USER CREDENTIALS SUMMARY");
            Console.WriteLine("=".PadRight(70, '='));
            Console.WriteLine();
            
            foreach (var user in users)
            {
                Console.WriteLine($"Username: {user.Username}");
                Console.WriteLine($"Email:    {user.Email}");
                Console.WriteLine($"Password: {user.Password}");
                Console.WriteLine();
            }
            
            Console.WriteLine("Copy the UPDATE statements above and run them in SQL Server Management Studio");
            Console.WriteLine("after running the SeedData.sql script.");
            Console.WriteLine();
        }
    }
}
