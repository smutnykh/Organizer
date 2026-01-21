using MediatR;
using Todo.API.Api.DTOs;
using Todo.API.Application.Todos.Commands.CreateTodo;
using Todo.API.Application.Todos.Commands.DeleteTodo;

namespace Todo.API.Api.Endpoints
{
	public static class TodoEndpoints
	{
		public static void MapTodoEndpoints(this WebApplication app)
		{
			app.MapPost("/todos/create", async (CreateTodoDTO dto, IMediator mediator) =>
			{
				await mediator.Send(new CreateTodoCommand(dto.Title));
				return Results.Ok();
			});

			app.MapDelete("/todos/delete/{id}", async (Guid id, IMediator mediator) =>
			{
				await mediator.Send(new DeleteTodoCommand(id));
				return Results.Ok();
			});
		}
	}
}
