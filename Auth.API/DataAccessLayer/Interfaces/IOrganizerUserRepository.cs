using Auth.API.DataAccessLayer.Entities;

namespace Auth.API.DataAccessLayer.Interfaces
{
	public interface IOrganizerUserRepository : IRepository<OrganizerUser> 
	{
		OrganizerUser GetUserByUsername(string username);
	}
}
