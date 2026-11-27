using AutoMapper;
using ERN_Builder.DTO.Sign;
using ERN_Builder.Model.Sign;

namespace ERN_Builder.Mapping
{
    internal class SignProfile : Profile
	{
		public SignProfile()
		{
			CreateMap<Sign, SignEditDTO>();
			CreateMap<SignEditDTO, Sign>();
		}
	}
}
