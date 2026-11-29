using ERN_Builder.DTO.Graph;

namespace ERN_Builder.Service.Graph
{
    public class GraphMemento
    {
        public string Name { get; }
        public List<Model.Graph.Node> Nodes { get; }
        public List<EdgeDTO> Edges { get; }

        public GraphMemento(string name, List<Model.Graph.Node> nodes, List<EdgeDTO> edges)
        {
            Name = name;
            Nodes = nodes;
            Edges = edges;
        }
    }
}
