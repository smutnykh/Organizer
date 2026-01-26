using BookTodo.API.Domain.AggregatesModel.TodoAggregate;
using MediatR;

namespace BookTodo.API.Application.Todos.Commands.CreateTodo
{
	public sealed class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand>
	{
		private readonly ITodoRepository _todoRepository;

		public CreateTodoCommandHandler(ITodoRepository todoRepository)
		{
			_todoRepository = todoRepository;
		}

		public async Task Handle(CreateTodoCommand command, CancellationToken ct)
		{
			var todo = new Todo(command.Title);
			
			_todoRepository.Add(todo);

			await _todoRepository.UnitOfWork.SaveChangesAsync(ct);
		}
	}
}
