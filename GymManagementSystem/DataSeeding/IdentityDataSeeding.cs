using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01000000000"
                };

                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "01100000000"
                };

                var user = new ApplicationUser()
                {
                    FirstName = "Shahd",
                    LastName = "Abdelaziz",
                    UserName = "ShahdAbdelaziz",
                    Email = "shahdabdalaziz736@gmail.com",
                    PhoneNumber = "01500000000"
                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                result = await userManager.CreateAsync(user, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");

                logger.LogInformation("Identity Users Seeded");
            }
        }
    }
}
