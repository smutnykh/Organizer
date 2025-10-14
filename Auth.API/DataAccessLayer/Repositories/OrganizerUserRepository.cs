using Auth.API.DataAccessLayer.Entities;
using Auth.API.DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Auth.API.DataAccessLayer.Repositories
{
	public class OrganizerUserRepository : BaseRepository<OrganizerUser>, IOrganizerUserRepository
	{
		public OrganizerUserRepository(AuthDbContext dbContext) : base(dbContext)
		{
		}

		public async Task<OrganizerUser> GetUserByUsernameAsync(string username)
		{
			return await _entities.SingleOrDefaultAsync(x => x.UserName == username);
		}
	}
}
