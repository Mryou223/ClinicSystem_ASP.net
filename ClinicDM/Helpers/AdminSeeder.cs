using ClinicDM.Models;
using Microsoft.AspNetCore.Identity;

namespace ClinicDM.Helpers
{
    public static class AdminSeeder
    {
        public static async Task CreateAdmin(WebApplication app){
             
            var scope = app.Services.CreateScope();
            var UserManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            var AdminEmail = "Admin@gmail.com";
            var AdminPassword = "Admin@1234";

            var admin = await UserManager.FindByEmailAsync(AdminEmail);
            if(admin == null)
            {
                admin = new AppUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true
                };
                var result = await UserManager.CreateAsync(admin, AdminPassword);
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                await UserManager.AddToRoleAsync(admin, AppRoles.Admin.ToString());
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to add admin user to Admin role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

        }

    }
}
