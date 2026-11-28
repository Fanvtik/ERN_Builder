using AutoMapper;
using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Graph;

namespace ERN_Builder.Mapping
{
	internal class GraphProfile:Profile
	{
		public GraphProfile() {

			CreateMap<Graph, GraphDTO>();
			CreateMap<GraphDTO, Graph>();
            CreateMap<Edge, EdgeDTO>().ReverseMap();
        }

	}
}
