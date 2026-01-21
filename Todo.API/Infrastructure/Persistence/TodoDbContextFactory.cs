using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace Todo.API.Infrastructure.Persistence
{
	// Nevermind. This is workaroung about EF Tools
	public sealed class TodoDbContextFactory : IDesignTimeDbContextFactory<TodoDbContext>
	{
		public TodoDbContext CreateDbContext(string[] args)
		{
			var options = new DbContextOptionsBuilder<TodoDbContext>()
				.UseSqlServer("Server=DESKTOP-24FPI0Q;Database=OrganizerTodoDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
				.Options;

			return new TodoDbContext(options);
		}
	}
}
