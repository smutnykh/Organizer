using Auth.API.DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.API.DataAccessLayer
{
	public class AuthDbContext : IdentityDbContext
	{
		public DbSet<OrganizerUser> OrganizerUsers { get; set; }

		public AuthDbContext(DbContextOptions<AuthDbContext> options)
			: base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Seeding initial data
			// Was added to db while AddRoles migration

			//var userRole = new IdentityRole("User");
			//userRole.NormalizedName = "USER";

			//var adminRole = new IdentityRole("Admin");
			//adminRole.NormalizedName = "ADMIN";

			//modelBuilder.Entity<IdentityRole>().HasData(
			//	userRole,
			//	adminRole
			//);

			base.OnModelCreating(modelBuilder);
		}
	}
}
