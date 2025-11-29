using Redis.API.DataAccessLayer.Entities;
using Redis.API.DataAccessLayer.Interfaces;

namespace Redis.API.DataAccessLayer.Repositories
{
	public class UserRepository : BaseRepository<User>, IUserRepository
	{
		public UserRepository(MsSqlContext dbContext) : base(dbContext)
		{
		}
	}
}
