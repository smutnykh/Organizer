using BookTodo.API.Domain.AggregatesModel.TodoAggregate;
using BookTodo.API.Domain.SeedWork;
using BookTodo.API.Infrastructure.EventStore;
using BookTodo.API.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BookTodo.API.Infrastructure
{
	public sealed class BookTodoContext : DbContext, IUnitOfWork
	{
		public DbSet<Todo> Todos => Set<Todo>();
		public DbSet<StoredEvent> StoredEvents => Set<StoredEvent>();
		public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

		public BookTodoContext(DbContextOptions<BookTodoContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{		
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Todo>().HasKey(t => t.Id);
			modelBuilder.Entity<Todo>().Property(t => t.Title).IsRequired();
		}
	}
}
