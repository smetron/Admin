using Admin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Admin.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
    {
        public DbSet<Entries> Entries { get; set; } = default!;
        public DbSet<Logs> Logs { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Rename Identity tables to remove the "AspNet" prefix
            builder.Entity<AppUser>(b => b.ToTable("Auth_Users")); // AspNetUsers
            builder.Entity<IdentityRole>(b => b.ToTable("Auth_Roles")); // AspNetRoles
            builder.Entity<IdentityUserRole<string>>(b => b.ToTable("Auth_UserRoles")); // AspNetUserRoles
            builder.Entity<IdentityUserClaim<string>>(b => b.ToTable("Auth_UserClaims")); // AspNetUserClaims
            builder.Entity<IdentityRoleClaim<string>>(b => b.ToTable("Auth_RoleClaims")); // AspNetRoleClaims
            builder.Entity<IdentityUserLogin<string>>(b => b.ToTable("Auth_UserLogins")); // AspNetUserLogins
            builder.Entity<IdentityUserToken<string>>(b => b.ToTable("Auth_UserTokens")); // AspNetUserTokens
        }

    }
}
