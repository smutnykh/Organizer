using Auth.API.DataAccessLayer.Entities;
using Auth.API.DataAccessLayer.Interfaces;

namespace Auth.API.DataAccessLayer.Repositories
{
	public class OrganizerUserRepository : BaseRepository<OrganizerUser>, IOrganizerUserRepository
	{
		public OrganizerUserRepository(AuthDbContext dbContext) : base(dbContext)
		{
		}

		public OrganizerUser GetUserByUsername(string username)
		{
			return _entities.SingleOrDefault(x => x.UserName == username);
		}
	}
}
