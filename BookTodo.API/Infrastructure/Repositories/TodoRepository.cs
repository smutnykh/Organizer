using BookTodo.API.Domain.AggregatesModel.TodoAggregate;
using BookTodo.API.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;

namespace BookTodo.API.Infrastructure.Repositories
{
	public class TodoRepository : ITodoRepository
	{
		private readonly BookTodoContext _context;

		public IUnitOfWork UnitOfWork => _context;

		public TodoRepository(BookTodoContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
		}

		public Todo Add(Todo order)
		{
			return _context.Todos.Add(order).Entity;
		}

		public void Update(Todo order)
		{
			_context.Entry(order).State = EntityState.Modified;
		}
	}
}
