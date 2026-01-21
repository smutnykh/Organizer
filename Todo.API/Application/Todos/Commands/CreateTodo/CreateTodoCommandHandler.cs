using MediatR;
using System.Text.Json;
using Todo.API.Infrastructure.Persistence;
using Todo.API.Infrastructure.Persistence.EventStore;
using Todo.API.Infrastructure.Persistence.Outbox;
using Todo.API.Infrastructure.Persistence.Projections;

namespace Todo.API.Application.Todos.Commands.CreateTodo
{
	public sealed class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand>
	{
		private readonly TodoDbContext _db;

		public CreateTodoCommandHandler(TodoDbContext todoDbContext)
		{
			_db = todoDbContext;
		}

		public async Task Handle(CreateTodoCommand command, CancellationToken ct)
		{
			var todo = Domain.Todos.Todo.Create(command.Title);

			using var transaction = _db.Database.BeginTransaction();

			try
			{
				foreach (var @event in todo.Events)
				{
					object toSerializeEvent = @event;

					_db.StoredEvents.Add(new StoredEvent
					{
						Id = Guid.NewGuid(),
						AggregateId = @event.AggregateId,
						Type = @event.GetType().Name,
						Data = JsonSerializer.Serialize(toSerializeEvent),
						OccurredOn = @event.OccurredOn
					});


					_db.OutboxMessages.Add(new OutboxMessage
					{
						Id = Guid.NewGuid(),
						Type = @event.GetType().Name,
						Payload = JsonSerializer.Serialize(toSerializeEvent),
						OccurredOn = @event.OccurredOn
					});
				}

				_db.Todos.Add(new TodoProjection
				{
					Id = todo.Id,
					Title = todo.Title,
					IsCompleted = todo.IsCompleted
				});

				await _db.SaveChangesAsync(ct);
				transaction.Commit();
			}
			catch (Exception)
			{
				transaction.Rollback();
			}

			todo.ClearEvents();
		}
	}
}
