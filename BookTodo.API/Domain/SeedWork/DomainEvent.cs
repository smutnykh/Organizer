using MediatR;

namespace BookTodo.API.Domain.SeedWork
{
	public abstract record DomainEvent() : INotification;
}
