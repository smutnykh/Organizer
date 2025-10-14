using Auth.API.DataAccessLayer.Entities;
using Auth.API.DTOs;
using AutoMapper;

namespace Auth.API.AutoMapperProfiles
{
	public class OrganizerUserProfile : Profile
	{
		public OrganizerUserProfile()
		{
			CreateMap<OrganizerUserRegisterDTO, OrganizerUser>();
			CreateMap<OrganizerUser, OrganizerUserDTO>();
		}
	}
}
