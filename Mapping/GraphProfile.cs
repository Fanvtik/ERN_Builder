using AutoMapper;
using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Graph;

namespace ERN_Builder.Mapping
{
    internal class GraphProfile : Profile
    {
        public GraphProfile()
        {
            CreateMap<Graph, GraphDTO>().ReverseMap();

            CreateMap<Edge, EdgeDTO>()
                .ForMember(dest => dest.Weight,
                    opt => opt.MapFrom(src => src.Distance > 0 ? src.Distance : (src.Capacity > 0 ? src.Capacity : 1)));

            CreateMap<EdgeDTO, Edge>()
                .ForMember(dest => dest.Distance,
                    opt => opt.MapFrom(src => (int)Math.Round(src.Weight)))
                .ForMember(dest => dest.Capacity,
                    opt => opt.MapFrom(src => (int)Math.Round(src.Weight)));
        }
    }
}
