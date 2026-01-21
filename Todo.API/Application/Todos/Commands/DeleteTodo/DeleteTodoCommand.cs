using MediatR;

namespace Todo.API.Application.Todos.Commands.DeleteTodo
{
	public record DeleteTodoCommand(Guid Id) : IRequest;
}
