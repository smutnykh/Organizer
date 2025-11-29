namespace Redis.API.DataAccessLayer.Interfaces
{
	public interface IRepository<TEntity> where TEntity : class
	{
		IList<TEntity> GetAll();

		TEntity GetById(string id);

		(int, List<TEntity>) GetByPage(int pageSize, int pageIndex, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null);

		void Save(TEntity entity);

		void Update(TEntity entity);

		void Delete(string id);

		Task<IList<TEntity>> GetAllAsync();

		Task<TEntity> GetByIdAsync<TKey>(TKey id);

		Task<(int, List<TEntity>)> GetByPageAsync(int pageSize, int pageIndex, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null);

		Task SaveAsync(TEntity entity);

		Task UpdateAsync(TEntity entity);

		Task DeleteAsync(string id);
	}
}
