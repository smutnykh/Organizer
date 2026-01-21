using Todo.API.Domain.Common;
using static Todo.API.Domain.Todos.Events.TodoEvents;

namespace Todo.API.Domain.Todos
{
	public sealed class Todo : AggregateRoot
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public bool IsCompleted { get; set; }

		public static Todo Create(string title)
		{
			var todo = new Todo()
			{
				Id = Guid.NewGuid(),
				Title = title,
				IsCompleted = false
			};

			todo.Raise(new TodoCreated(todo.Id, title));
			
			return todo;
		}

		public void Delete() => Raise(new TodoDeleted(Id));

		protected override void Apply(DomainEvent @event)
		{
			switch (@event)
			{
				// Do same action for update
				// Nothing needed for delete as we delete item without modifying it
				case TodoCreated createEvent:
					Id = createEvent.AggregateId;
					Title = createEvent.Title;
					break;
			}
		}
	}
}
