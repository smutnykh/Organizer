using Redis.API.DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Redis.API.DataAccessLayer.Repositories
{
	public class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class
	{
		protected readonly MsSqlContext _dbContext;
		protected readonly DbSet<TEntity> _entities;

		public BaseRepository(MsSqlContext dbContext)
		{
			_dbContext = dbContext;
			_entities = _dbContext.Set<TEntity>();
		}

		public IList<TEntity> GetAll() => _entities.AsNoTracking().ToList();

		public TEntity GetById(string id) => _entities.Find(id);

		public (int, List<TEntity>) GetByPage(int pageSize, int pageIndex, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null)
		{
			var query = _entities.AsNoTracking();
			if (orderBy != null) query = orderBy(query);

			int count = query.Count();
			var list = query.Skip(pageSize * pageIndex).Take(pageSize).ToList();
			return new(count, list);
		}

		public void Save(TEntity entity)
		{
			_entities.AddAsync(entity);
			_dbContext.SaveChanges();
		}

		public void Update(TEntity entity)
		{
			_dbContext.Entry(entity).State = EntityState.Modified;
			_dbContext.SaveChanges();
		}

		public void Delete(string id)
		{
			var entity = _entities.Find(id);
			_entities.Remove(entity);
			_dbContext.SaveChanges();
		}

		public async Task<IList<TEntity>> GetAllAsync() => await _entities.AsNoTracking().ToListAsync();

		public async Task<TEntity> GetByIdAsync<TKey>(TKey id) => await _entities.FindAsync(id);

		public async Task<(int, List<TEntity>)> GetByPageAsync(int pageSize, int pageIndex, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null)
		{
			var query = _entities.AsNoTracking();
			if (orderBy != null) query = orderBy(query);

			int count = query.Count();
			var list = await query.Skip(pageSize * pageIndex).Take(pageSize).ToListAsync();
			return new(count, list);
		}

		public async Task SaveAsync(TEntity entity)
		{
			await _entities.AddAsync(entity);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAsync(TEntity entity)
		{
			_dbContext.Entry(entity).State = EntityState.Modified;
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteAsync(string id)
		{
			var entity = await _entities.FindAsync(id);
			_entities.Remove(entity);
			await _dbContext.SaveChangesAsync();
		}
	}
}
