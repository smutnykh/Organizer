using Redis.API.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Redis.API.DataAccessLayer
{
	public class MsSqlContext : DbContext
	{
		public DbSet<User> Users { get; set; }

		public MsSqlContext(DbContextOptions<MsSqlContext> options)
			: base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
