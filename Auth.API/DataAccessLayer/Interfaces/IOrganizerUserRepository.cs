using Auth.API.DataAccessLayer.Entities;

namespace Auth.API.DataAccessLayer.Interfaces
{
	public interface IOrganizerUserRepository : IRepository<OrganizerUser> 
	{
		Task<OrganizerUser> GetUserByUsernameAsync(string username);
	}
}
