using Todo.API.Domain.Common;

namespace Todo.API.Domain.Todos.Events
{
	public class TodoEvents
	{
		public record TodoCreated(Guid AggregateId, string Title) : DomainEvent(AggregateId, DateTime.UtcNow);
		public record TodoDeleted(Guid AggregateId) : DomainEvent(AggregateId, DateTime.UtcNow);
	}
}
