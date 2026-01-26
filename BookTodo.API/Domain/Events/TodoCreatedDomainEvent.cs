using BookTodo.API.Domain.SeedWork;

namespace BookTodo.API.Domain.Events
{
	public record TodoCreatedDomainEvent(string Title) : DomainEvent();
}
