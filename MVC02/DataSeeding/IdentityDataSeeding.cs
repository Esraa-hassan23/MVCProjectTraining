using Microsoft.AspNetCore.Identity;
using MVC02.Entities.Identity;

namespace MVC02.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(UserManager<ApplicationUser> user , RoleManager<IdentityRole> role,
            ILogger logger ,CancellationToken ct = default!)
        {
            if (!role.Roles.Any())
            {
              await role.CreateAsync(new IdentityRole("SuperAdmin"));
                await role.CreateAsync(new IdentityRole("Admin"));
            }

            if (!user.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {

                    FirstName = "Esraa",
                    LastName = "Hassan",
                    UserName = "EsraaHassan",
                    Email = "esraahassan12@gmail.com",
                    PhoneNumber = "01244857985"
                };

                var admin01 = new ApplicationUser()
                {
                    FirstName = "Saif",
                    LastName = "Hashem",
                    UserName = "SaifHashem",
                    Email = "SaifHashem45@gmail.com",
                    PhoneNumber = "01233635525"
                };
                var admin02 = new ApplicationUser()
                {
                    FirstName = "Ahmed",
                    LastName = "ElSaadany",
                    UserName = "AhmedElSaadany",
                    Email = "SaadanyAmed23@gmail.com",
                    PhoneNumber = "01236510010"
                };

              var result =  await user.CreateAsync(superAdmin,"Esr@@H@ss@n12");
                if (result.Succeeded) await user.AddToRoleAsync(superAdmin, "SuperAdmin");

             var result01 =  await user.CreateAsync(admin01,"S@ifH@shem12");
                if (result01.Succeeded) await user.AddToRoleAsync(admin01, "Admin");

              var result02 = await user.CreateAsync(admin02,"AhmedElS@@d@ny12");
                if (result02.Succeeded) await user.AddToRoleAsync(admin02, "Admin");

                logger.LogInformation("Users Seeded Successfully");
            }
        }
    }
}
