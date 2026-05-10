using APIAouth.Entities;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace APIAouth.Data
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext()
        {
            
        }

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public virtual DbSet<AppUser> AppUsers { get; set; }

        override protected void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasData(

                    new IdentityRole { Id = "1", ConcurrencyStamp = "1", Name = "Admin", NormalizedName = "ADMIN" },
                    new IdentityRole { Id = "2", ConcurrencyStamp = "2", Name = "Teacher", NormalizedName = "TEACHER" },
                    new IdentityRole { Id = "3", ConcurrencyStamp = "3", Name = "Student", NormalizedName = "STUDENT" }
                );
            base.OnModelCreating(builder);
        }
    }
}
