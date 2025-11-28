using Microsoft.AspNetCore.Identity;
using MegaSoft.Constants;

namespace MegaSoft.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            var roleManager = service.GetService<RoleManager<IdentityRole>>();
            var userManager = service.GetService<UserManager<AppUser>>();

            await roleManager.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.User.ToString()));

            // --------------------------------------------------------------------
            //              CREATE ADMIN USER IF NOT EXISTS
            // --------------------------------------------------------------------

            //var user = new AppUser
            //{
            //    UserName = "megasoftadmin@gmail.com",
            //    Email = "megasoftadmin@gmail.com",
            //    FullName = "Admin MegaSoft",
            //    EmailConfirmed = true,
            //    PhoneNumberConfirmed = true
            //};

            //var userInDb = await userManager.FindByEmailAsync(user.Email);
            //if (userInDb == null)
            //{
            //    await userManager.CreateAsync(user, "Admin@123"); // set password
            //    await userManager.AddToRoleAsync(user, Roles.Admin.ToString());
            //}

        }
    }
}