using Microsoft.AspNetCore.Identity;

namespace DAWeb_DBS.Models
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdmins(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Tạo role nếu chưa có
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            
            var admin1Email = "kimnghi274@gmail.com";
            var admin1 = await userManager.FindByEmailAsync(admin1Email);
            if (admin1 == null)
            {
                admin1 = new ApplicationUser { UserName = admin1Email, Email = admin1Email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(admin1, "Kimnghi@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin1, "Admin");
                }
            }

           
            var admin2Email = "trinhvu0303@gmail.com";
            var admin2 = await userManager.FindByEmailAsync(admin2Email);
            if (admin2 == null)
            {
                admin2 = new ApplicationUser { UserName = admin2Email, Email = admin2Email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(admin2, "Vu@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin2, "Admin");
                }
            }
        }
    }
}