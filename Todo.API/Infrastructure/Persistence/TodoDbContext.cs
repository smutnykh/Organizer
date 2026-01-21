using Microsoft.EntityFrameworkCore;
using Todo.API.Infrastructure.Persistence.EventStore;
using Todo.API.Infrastructure.Persistence.Outbox;
using Todo.API.Infrastructure.Persistence.Projections;

namespace Todo.API.Infrastructure.Persistence
{
	public sealed class TodoDbContext : DbContext
	{
		public DbSet<TodoProjection> Todos => Set<TodoProjection>();
		public DbSet<StoredEvent> StoredEvents => Set<StoredEvent>();
		public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

		public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Seeding initial data
			base.OnModelCreating(modelBuilder);
		}
	}
}
