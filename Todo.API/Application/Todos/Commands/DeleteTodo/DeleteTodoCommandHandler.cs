using System.Text.Json;
using Todo.API.Application.Todos.Commands.CreateTodo;
using Todo.API.Infrastructure.Persistence.EventStore;
using Todo.API.Infrastructure.Persistence.Outbox;
using Todo.API.Infrastructure.Persistence.Projections;
using Todo.API.Infrastructure.Persistence;
using MediatR;

namespace Todo.API.Application.Todos.Commands.DeleteTodo
{
	public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand>
	{
		private readonly TodoDbContext _db;

		public DeleteTodoCommandHandler(TodoDbContext todoDbContext)
		{
			_db = todoDbContext;
		}

		public async Task Handle(DeleteTodoCommand command, CancellationToken ct)
		{
			var todo = _db.Todos.SingleOrDefault(x => x.Id == command.Id);

			// Mapping projection to domain entity
			var domainTodo = new Domain.Todos.Todo()
			{
				Id = todo.Id,
				Title = todo.Title,
				IsCompleted = todo.IsCompleted
			};

			domainTodo.Delete();

			using var transaction = _db.Database.BeginTransaction();

			try
			{
				foreach (var @event in domainTodo.Events)
				{
					_db.StoredEvents.Add(new StoredEvent
					{
						Id = Guid.NewGuid(),
						AggregateId = @event.AggregateId,
						Type = @event.GetType().Name,
						Data = JsonSerializer.Serialize(@event),
						OccurredOn = @event.OccurredOn
					});


					_db.OutboxMessages.Add(new OutboxMessage
					{
						Id = Guid.NewGuid(),
						Type = @event.GetType().Name,
						Payload = JsonSerializer.Serialize(@event),
						OccurredOn = @event.OccurredOn
					});
				}

				_db.Todos.Remove(new TodoProjection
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

			domainTodo.ClearEvents();
		}
	}
}
