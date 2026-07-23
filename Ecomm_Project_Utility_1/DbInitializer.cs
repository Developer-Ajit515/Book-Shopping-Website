//using Ecomm_Project_1.Models;
//using Ecomm_Project_Utility_1;
//using Microsoft.AspNetCore.Identity;
//using System.Threading.Tasks;

//public static class DbInitializer
//{
//    public static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
//    {
//        var roles = new[] { SD.Role_Admin, SD.Role_Employee, SD.Role_Company, SD.Role_Individual };
//        foreach (var role in roles)
//        {
//            if (!await roleManager.RoleExistsAsync(role))
//            {
//                await roleManager.CreateAsync(new IdentityRole(role));
//            }
//        }

//        // Seed Admin
//        var adminUser = await CreateUserAsync(userManager, "admin@1book.com", "Admin@1234", "Admin User", SD.Role_Admin);

//        // Enable Two-Factor Authentication for Admin
//        if (adminUser != null)
//        {
//            await userManager.SetTwoFactorEnabledAsync(adminUser, true);
//            adminUser.Is2FAEnabled = true; // Custom flag
//            await userManager.UpdateAsync(adminUser);
//        }

//        // Seed Company User
//        await CreateUserAsync(userManager, "company@example.com", "Company@123", "Company User", SD.Role_Company, companyId: 1);

//        // Seed Employee
//        await CreateUserAsync(userManager, "employee@example.com", "Employee@123", "Employee User", SD.Role_Employee);
//    }

//    private static async Task<ApplicationUser?> CreateUserAsync(
//        UserManager<ApplicationUser> userManager,
//        string email,
//        string password,
//        string name,
//        string role,
//        int? companyId = null)
//    {
//        var user = await userManager.FindByEmailAsync(email);
//        if (user != null)
//            return user;

//        var newUser = new ApplicationUser
//        {
//            UserName = email,
//            Email = email,
//            Name = name,
//            EmailConfirmed = true,
//            CompanyId = companyId,
//            TwoFactorEnabled = false, // will be turned on after creation
//            Is2FAEnabled = false
//        };

//        var result = await userManager.CreateAsync(newUser, password);
//        if (result.Succeeded)
//        {
//            await userManager.AddToRoleAsync(newUser, role);
//            return newUser;
//        }

//        return null;
//    }
//}


using Ecomm_Project_1.Models;
using Ecomm_Project_Utility_1;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Data
{
    public static class DbInitializer
    {
        public static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure roles exist
            if (!await roleManager.RoleExistsAsync(SD.Role_Admin))
            {
                await roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
                await roleManager.CreateAsync(new IdentityRole(SD.Role_Company));
                await roleManager.CreateAsync(new IdentityRole(SD.Role_Employee));
                await roleManager.CreateAsync(new IdentityRole(SD.Role_Individual));
            }

            // Check if admin exists
            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                // Create new admin
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    CreatedAt = DateTime.UtcNow // ✅ add this line

                };

                var result = await userManager.CreateAsync(user, "Admin@12345");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, SD.Role_Admin);
                    Console.WriteLine("✅ Admin user created successfully.");
                }
                else
                {
                    Console.WriteLine("❌ Failed to create admin user:");
                    foreach (var error in result.Errors)
                        Console.WriteLine($" - {error.Description}");
                }
            }
            else
            {
                // If admin already exists, reset password to ensure login works
                string newPassword = "Admin@12345";
                var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                var resetResult = await userManager.ResetPasswordAsync(adminUser, token, newPassword);

                if (resetResult.Succeeded)
                {
                    Console.WriteLine("✅ Admin password reset successfully.");
                }
                else
                {
                    Console.WriteLine("❌ Failed to reset admin password:");
                    foreach (var error in resetResult.Errors)
                        Console.WriteLine($" - {error.Description}");
                }

                // Ensure admin is in Admin role
                if (!await userManager.IsInRoleAsync(adminUser, SD.Role_Admin))
                {
                    await userManager.AddToRoleAsync(adminUser, SD.Role_Admin);
                    Console.WriteLine("✅ Admin role re-assigned.");
                }
            }
        }
    }
}



