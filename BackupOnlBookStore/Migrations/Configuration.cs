namespace BackupOnlBookStore.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using BackupOnlBookStore.Models;
    using Microsoft.AspNet.Identity.EntityFramework;
    using Microsoft.AspNet.Identity;

    internal sealed class Configuration : DbMigrationsConfiguration<BackupOnlBookStore.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(BackupOnlBookStore.Models.ApplicationDbContext context)
        {
            var roleManager = new RoleManager<IdentityRole>(
                new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<BackupOnlBookStore.Models.ApplicationUser>(
                new UserStore<BackupOnlBookStore.Models.ApplicationUser>(context));
            foreach (var role in new[] { "Admin", "Customer", "Guest" })
            {
                if (!roleManager.RoleExists(role))
                    roleManager.Create(new IdentityRole(role));
            }
            var adminEmail = "admin@gmail.com";
            var adminPassword = "Admin@12345";

            var adminUser = userManager.FindByEmail(adminEmail);
            if (adminUser == null)
            {
                adminUser = new BackupOnlBookStore.Models.ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                userManager.Create(adminUser, adminPassword);
                userManager.AddToRole(adminUser.Id, "Admin");
            }
        }
    }
}

