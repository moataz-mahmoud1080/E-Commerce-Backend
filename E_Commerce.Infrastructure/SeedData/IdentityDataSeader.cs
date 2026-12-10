using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Identity.Data;
using E_Commerce.Infrastructure.Data.Identity.Entitys;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.SeedData
{
    internal class IdentityDataSeader : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeader> _logger;

        public IdentityDataSeader(
            StoreIdentityDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataSeader> logger
            )
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pindingMigration = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pindingMigration.Any())
                    await _dbContext.Database.MigrateAsync(ct);

                //لازم بنفس الترتيب الي انا عامله دا 

                //1. Sead Roles (Admin , SuperAdmin)
                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                //2. SeedUser
                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var superAdminUser = new ApplicationUser
                    {
                        DisplayName = "Moataz Mahmoud",
                        Email = "moatazmahmoud@gmail.com",
                        UserName = "Moataz",
                        PhoneNumber = "01204710081"
                    };
                    var createResult = await _userManager.CreateAsync(superAdminUser, "P@ssw0rd");
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                    }
                    else
                    {
                        var Errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        _logger.LogWarning($"Could not seed defult super Admin User : {Errors}");
                    }
                }
                //3.Assign Role To Thes User

            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Identity Data Seed Feild"); 
            }
        }
    }
}
