using Redis.API.DataAccessLayer.Entities;
using Redis.API.DTOs;
using AutoMapper;

namespace Redis.API.AutoMapperProfiles
{
	public class UserProfile : Profile
	{
		public UserProfile()
		{
			CreateMap<User, UserDTO>();
		}
	}
}
