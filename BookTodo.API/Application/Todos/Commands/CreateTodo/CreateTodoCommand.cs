using MediatR;

namespace BookTodo.API.Application.Todos.Commands.CreateTodo
{
	public record CreateTodoCommand(string Title) : IRequest;
}
