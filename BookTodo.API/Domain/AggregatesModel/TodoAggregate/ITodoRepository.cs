using BookTodo.API.Domain.SeedWork;

namespace BookTodo.API.Domain.AggregatesModel.TodoAggregate
{
	public interface ITodoRepository : IRepository<Todo>
	{
		Todo Add(Todo order);

		void Update(Todo order);
	}
}
