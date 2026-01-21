using MediatR;

namespace Todo.API.Application.Todos.Commands.CreateTodo
{
	public record CreateTodoCommand(string Title) : IRequest;
}
