using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,
                                                   UserManager<ApplicationUser> userManager,
                                                   ILogger logger,
                                                   IConfiguration configuration,
                                                   IHostEnvironment environment)
        {
            foreach (var role in new[] { "Admin", "SuperAdmin" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            if (userManager.Users.Any())
                return;

            var password = configuration["Seed:DefaultPassword"];

            if (string.IsNullOrWhiteSpace(password))
            {
                if (environment.IsDevelopment())
                {
                    password = "P@ssw0rd";
                    logger.LogWarning("Seed:DefaultPassword is not set, using the development default password");
                }
                else
                {
                    logger.LogWarning("Seed:DefaultPassword is not set, so no users were seeded");
                    return;
                }
            }

            await CreateAsync(userManager, logger, password, "SuperAdmin", new ApplicationUser
            {
                FirstName = "Gym",
                LastName = "Admin",
                UserName = "GymAdmin",
                Email = "admin@gym.com",
                PhoneNumber = "01000000000"
            });

            await CreateAsync(userManager, logger, password, "Admin", new ApplicationUser
            {
                FirstName = "Front",
                LastName = "Desk",
                UserName = "FrontDesk",
                Email = "desk@gym.com",
                PhoneNumber = "01100000000"
            });

            var extraEmail = configuration["Seed:ExtraAdminEmail"];
            if (!string.IsNullOrWhiteSpace(extraEmail))
            {
                await CreateAsync(userManager, logger, password, "Admin", new ApplicationUser
                {
                    FirstName = "Shahd",
                    LastName = "Abdelaziz",
                    UserName = "ShahdAbdelaziz",
                    Email = extraEmail,
                    PhoneNumber = "01500000000"
                });
            }
        }

        private static async Task CreateAsync(UserManager<ApplicationUser> userManager, ILogger logger,
                                              string password, string role, ApplicationUser user)
        {
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("Seeding user {UserName} failed: {Errors}", user.UserName,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(user, role);
            logger.LogInformation("Seeded user {UserName} as {Role}", user.UserName, role);
        }
    }
}
