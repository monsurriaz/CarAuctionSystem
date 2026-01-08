namespace CarAuctionSystem.Migrations
{
    using CarAuctionSystem.Models;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<CarAuctionSystem.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(CarAuctionSystem.Models.ApplicationDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
            // Create Admin role
            if (!context.Roles.Any(r => r.Name == "Admin"))
            {
                context.Roles.Add(new IdentityRole { Name = "Admin" });
            }

            // Create Admin user
            if (!context.Users.Any(u => u.UserName == "admin@auction.com"))
            {
                var user = new ApplicationUser
                {
                    UserName = "admin@auction.com",
                    Email = "admin@auction.com"
                };

                var userManager = new UserManager<ApplicationUser>(
                    new UserStore<ApplicationUser>(context)
                );

                userManager.Create(user, "Admin@123");
                userManager.AddToRole(user.Id, "Admin");
            }
        }
    }
}
