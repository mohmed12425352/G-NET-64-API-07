using UrbanCart.Domain.Contracts;
using UrbanCart.Infrastructure.Identity.Data;
using UrbanCart.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace UrbanCart.Infrastructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager,
                                   RoleManager<IdentityRole> roleManager, IConfiguration configuration, ILogger<IdentityDataSeeder> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _logger = logger;
        }
        public async Task SeedDataAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync(cancellationToken);

                foreach (var roleName in new[] { "Admin", "SuperAdmin" })
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                        await _roleManager.CreateAsync(new IdentityRole(roleName));
                }

                const string adminEmail = "Mohamed@gmail.com";
                if (await _userManager.FindByEmailAsync(adminEmail) is null)
                {
                    var adminPassword = _configuration["SeedUsers:AdminPassword"]
                        ?? Environment.GetEnvironmentVariable("URBANCART_ADMIN_PASSWORD");
                    if (string.IsNullOrWhiteSpace(adminPassword))
                    {
                        _logger.LogWarning("Skipping seed admin user: configure SeedUsers:AdminPassword or URBANCART_ADMIN_PASSWORD.");
                        return;
                    }

                    var admin = new ApplicationUser
                    {
                        DisplayName = "Mohamed Ahmed",
                        Email = adminEmail,
                        UserName = "Mohamed",
                        PhoneNumber = "01152635285"
                    };

                    var createResult = await _userManager.CreateAsync(admin, adminPassword);
                    if (createResult.Succeeded)
                        await _userManager.AddToRoleAsync(admin, "Admin");
                    else
                        _logger.LogWarning("Could not seed default admin user: {Errors}",
                            string.Join("; ", createResult.Errors.Select(e => e.Description)));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Identity data seeding failed.");
                return;
            }
        }
    }

}
