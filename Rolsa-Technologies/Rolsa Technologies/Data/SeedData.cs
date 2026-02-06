using Microsoft.AspNetCore.Identity;
using Rolsa_Technologies.Models;

namespace Rolsa_Technologies.Data
{
    public class SeedData
    {
        public static async Task SeedRoles(IServiceProvider serviceProvider, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Super", "Admin", "User" };// Creates a list of the roles
            foreach (var roleName in roleNames) // Loops through the roles 
            {
                if (!await roleManager.RoleExistsAsync(roleName)) // Checks if the role already exists
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName)); // if not it creates the role
                }
            }

            var adminUser = await userManager.FindByEmailAsync("admin@example.com"); // Finds the user with the given email
            if (adminUser == null) // Checks if an admin user has been added to the database 
            {
                adminUser = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" }; // Sets the users username and email
                await userManager.CreateAsync(adminUser, "Admin@123"); // Creates the admin accounts password
            }
            if (!await userManager.IsInRoleAsync(adminUser, "Admin")) // Checks if the account has the role of Admin
            {
                await userManager.AddToRoleAsync(adminUser, "Admin"); // Gives the account the role of admin
            }

            var testUser = await userManager.FindByEmailAsync("user@example.com"); // Finds the user with the given email
            if (testUser == null)
            {
                testUser = new IdentityUser { UserName = "user@example.com", Email = "user@example.com" }; // Sets the users username and email
                await userManager.CreateAsync(testUser, "User123!"); // Sets the accounts password
            }
            if (!await userManager.IsInRoleAsync(testUser, "User")) // Checks of the account has the role of User
            {
                await userManager.AddToRoleAsync(testUser, "User"); // Gives the account the role of User
            }

            var secondTestUser = await userManager.FindByEmailAsync("seconduser@example.com"); // Finds the user with the given email
            if (secondTestUser == null)
            {
                secondTestUser = new IdentityUser { UserName = "seconduser@example.com", Email = "seconduser@example.com" }; // Sets the users username and email
                await userManager.CreateAsync(secondTestUser, "User123!"); // Sets the accounts password
            }
            if (!await userManager.IsInRoleAsync(secondTestUser, "User")) // Checks of the account has the role of User
            {
                await userManager.AddToRoleAsync(secondTestUser, "User"); // Gives the account the role of User
            }


            var scope = serviceProvider.CreateScope(); // Creates a new scope to access services
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();// Gets database context

            var userId = (await userManager.FindByEmailAsync("user@example.com"))?.Id; // Finds the users email and gets there Id
            if (!string.IsNullOrEmpty(userId)) // Checks if users Id was found 
            {
                SeedInstallations(context, userId); // Seeds sample installation data for that user
                SeedConsultations(context, userId); // Seeds sample consultation data for that user
                SeedEnergyUsage(context, userId); // Seeds sample energy data for that user
            }
        }

        public static void SeedInstallations(ApplicationDbContext context, string userId)
        {
            if (!context.InstallationsRequest.Any()) //  Checks if the Installation database is empty
            {
                var installations = new List<InstallationsRequest> // Creates a new list to store installation data 
                {
                    new InstallationsRequest // Creates a new installation
                    {
                        UserId = userId, // Sets the user Id
                        Product = "EV Charger", // Sets the product
                        FirstName = "John", // Sets the first name 
                        LastName = "Doe", // Sets the last name 
                        PhoneNumber = "123456789", // Sets the phone number 
                        Email = "user@example.com", // Sets the email
                        Address = "123 Electric Ave", // Sets the address
                        Date = DateTime.Today.AddDays(7) // Sets the date op 7 days from the current date 
                    },
                    new InstallationsRequest
                    {
                        UserId = userId,
                        Product = "Solar Panels",
                        FirstName = "John",
                        LastName = "Doe",
                        PhoneNumber = "987654321",
                        Email = "user@example.com",
                        Address = "456 Solar St",
                        Date = DateTime.Today.AddDays(14) // Sets the date to 14 days from the current date 
                    },
                    new InstallationsRequest
                    {
                        UserId = userId,
                        Product = "Smart Thermostat",
                        FirstName = "John",
                        LastName = "Doe",
                        PhoneNumber = "444555666",
                        Email = "user@example.com",
                        Address = "321 Green Lane",
                        Date = DateTime.Today.AddDays(10) // Sets the date to 10 days from the current date 
                    }
                };

                context.InstallationsRequest.AddRange(installations); // Adds all the items to the list
                context.SaveChanges(); // Saves the change 
            }
        }

        public static void SeedConsultations(ApplicationDbContext context, string userId)
        {
            if (!context.ConsultationRequest.Any()) // Checks if any consultations have already been made
            {
                var consultations = new List<ConsultationRequest> // Creates a new list to put the consultations in
                {
                    new ConsultationRequest // Creates a new consultation
                    {
                        UserId = userId, // Sets the userId
                        Product = "Battery Storage", // Sets the product
                        FirstName = "John", // Sets the first name
                        LastName = "Doe", // Sets the last name 
                        PhoneNumber = "111222333", // Sets the phone number
                        Email = "user@example.com", // Sets the email
                        Address = "789 Eco Road", //  Sets the address
                        Date = DateTime.Today.AddDays(3) // Sets the date to 3 days ahead of the current date
                    },
                    new ConsultationRequest
                    {
                        UserId = userId,
                        Product = "EV Charger",
                        FirstName = "John",
                        LastName = "Doe",
                        PhoneNumber = "555444333",
                        Email = "user@example.com",
                        Address = "111 Electric Blvd",
                        Date = DateTime.Today.AddDays(5) // Sets the date to 5 days ahead of the current date
                    },
                    new ConsultationRequest
                    {
                        UserId = userId,
                        Product = "Solar Panels",
                        FirstName = "John",
                        LastName = "Doe",
                        PhoneNumber = "222111000",
                        Email = "user@example.com",
                        Address = "202 Solar Rise",
                        Date = DateTime.Today.AddDays(6) // Sets the date to 6 days ahead of the current date
                    }
                };

                context.ConsultationRequest.AddRange(consultations); // Adds all the items to the list 
                context.SaveChanges(); // Saves the changes 
            }
        }

        public static void SeedEnergyUsage(ApplicationDbContext context, string userId)
        {
            if (!context.EnergyUsageTracker.Any()) // Checks if any energy logs have already been made 
            {
                var logs = new List<EnergyUsageTracker> // Creates a new list for the energy logs
                {
                    new EnergyUsageTracker // Creats a new item
                    {
                        UserId = userId, // Sets the UserId 
                        ElectricityUsage = 25, // Sets the electricity usage
                        GasUsage = 12, // Sets the gas usage 
                        DateRecorded = DateTime.Today.AddDays(-7) // Sets the date to 7 days beofre the current date 
                    },
                    new EnergyUsageTracker
                    {
                        UserId = userId,
                        ElectricityUsage = 30,
                        GasUsage = 10,
                        DateRecorded = DateTime.Today.AddDays(-5) // Sets the date to 5 days beofre the current date 
                    },
                    new EnergyUsageTracker
                    {
                        UserId = userId,
                        ElectricityUsage = 22,
                        GasUsage = 11,
                        DateRecorded = DateTime.Today.AddDays(-3) // Sets the date to 3 days beofre the current date 
                    },
                    new EnergyUsageTracker
                    {
                        UserId = userId,
                        ElectricityUsage = 35,
                        GasUsage = 13,
                        DateRecorded = DateTime.Today.AddDays(-1) // Sets the date to 1 days beofre the current date 
                    }
                };

                context.EnergyUsageTracker.AddRange(logs); // Adds all the items to the list 
                context.SaveChanges(); // Saves the changes 
            }
        }
    }
}
