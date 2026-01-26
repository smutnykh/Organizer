using BookTodo.API.Domain.Events;
using MediatR;

namespace BookTodo.API.Application.Todos.EventHandlers
{
	public class TodoCreatedDomainEventHandler : INotificationHandler<TodoCreatedDomainEvent>
	{
		public Task Handle(TodoCreatedDomainEvent notification, CancellationToken cancellationToken)
		{
			// Do smth here like updating another root entity

			return Task.CompletedTask;
		}
	}
}
