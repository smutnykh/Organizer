using BookTodo.API.Domain.SeedWork;

namespace BookTodo.API.Domain.Events
{
	public record TodoUpdatedDomainEvent(string Title) : DomainEvent();
}
