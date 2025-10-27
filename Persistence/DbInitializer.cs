using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Identity;

namespace Persistence
{
    public class DbInitializer : IDbInitializer
    {
        //private readonly StoredDbContext _context;
        private readonly StoreIdentityDbContext _identitydbContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public DbInitializer(
         //StoredDbContext context,
         StoreIdentityDbContext IdentitydbContext,
         UserManager<AppUser> userManager,
         RoleManager<IdentityRole> roleManager
         )
        {
            //_context = context;
            _identitydbContext = IdentitydbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task InitializeIdentityAsync()
        {
            if (_identitydbContext.Database.GetPendingMigrations().Any())
            {
                await _identitydbContext.Database.MigrateAsync();
            }
            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new IdentityRole()
                {
                    Name = "Admin"
                });
                await _roleManager.CreateAsync(new IdentityRole()
                {
                    Name = "SuperAdmin"
                });
            }
            if (!_userManager.Users.Any())
            {
                var SuperAdminUser = new AppUser()
                {
                    DisplayName = "Super Admin",
                    Email = "SuperAdmin@gmail.com",
                    UserName = "SuperAdmin",
                    PhoneNumber = "01234567890",
                };
                var AdminUser = new AppUser()
                {
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "01234568790",
                };
                await _userManager.CreateAsync(SuperAdminUser, "P@$$W0rd");
                await _userManager.CreateAsync(AdminUser, "P@$$W0rd");

                await _userManager.AddToRoleAsync(SuperAdminUser, "SuperAdmin");
                await _userManager.AddToRoleAsync(AdminUser, "Admin");

            }
        }
    }
}
