using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Graph;
using AutoMapper;

namespace ERN_Builder.Mapping
{
	class GraphProfile:Profile
    {
		public GraphProfile()
		{
			CreateMap<Graph, GraphDTO>();
			CreateMap<GraphDTO, Graph>();
		}
	}
}
