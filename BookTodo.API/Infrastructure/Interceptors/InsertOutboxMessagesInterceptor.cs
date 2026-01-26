using BookTodo.API.Domain.SeedWork;
using BookTodo.API.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;

namespace BookTodo.API.Infrastructure.Interceptors
{
	public sealed class InsertOutboxMessagesInterceptor : SaveChangesInterceptor
	{
		public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
		{
			if (eventData.Context is not null)
			{
				InsertOutboxMessages(eventData.Context);
			}

			return base.SavingChangesAsync(eventData, result, cancellationToken);
		}

		private static void InsertOutboxMessages(DbContext context)
		{
			var outboxMessages = context.ChangeTracker
				.Entries<Entity>()
				.Select(entry => entry.Entity)
				.SelectMany(entity =>
				{
					var domainEvents = entity.DomainEvents;

					entity.ClearDomainEvents();

					return domainEvents;
				})
				.Select(domainEvent => new OutboxMessage
				{
					Id = new Guid(),
					OccurredOn = DateTime.UtcNow,
					Type = domainEvent.GetType().Name,
					Payload = JsonSerializer.Serialize((object)domainEvent),
				})
				.ToList();

			context.Set<OutboxMessage>().AddRange(outboxMessages);
		}
	}
}
