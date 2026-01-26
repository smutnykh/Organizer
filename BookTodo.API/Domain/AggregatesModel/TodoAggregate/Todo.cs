using BookTodo.API.Domain.Events;
using BookTodo.API.Domain.SeedWork;

namespace BookTodo.API.Domain.AggregatesModel.TodoAggregate
{
	public sealed class Todo : Entity, IAggregateRoot
	{
		public string Title { get; private set; }

		public Todo(string title)
		{
			Title = title;
			AddDomainEvent(new TodoCreatedDomainEvent(title));
		}

		public void Update(string title)
		{
			AddDomainEvent(new TodoUpdatedDomainEvent(title));
			Title = title;
		}
	}
}
