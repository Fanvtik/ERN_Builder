using ERN_Builder.DTO.Graph;

namespace ERN_Builder.Service.Graph
{
    public class GraphMementoService
    {
        private readonly Stack<GraphMemento> _history = new();

        public bool CanUndo => _history.Count > 0;

        public void Save(GraphDTO graph)
        {
            var nodesCopy = graph.Nodes.Select(n => new Model.Graph.Node
            {
                Id = n.Id,
                VertexId = n.VertexId,
                Label = n.Label,
                GraphId = n.GraphId,
                PosX = n.PosX,
                PosY = n.PosY
            }).ToList();

            var edgesCopy = graph.Edges.Select(e => new EdgeDTO
            {
                Id = e.Id,
                Source = e.Source,
                Target = e.Target,
                Weight = e.Weight,
                GraphId = e.GraphId
            }).ToList();

            _history.Push(new GraphMemento(graph.Name, nodesCopy, edgesCopy));
        }

        public GraphMemento? Undo()
        {
            return _history.Count > 0 ? _history.Pop() : null;
        }

        public void Clear()
        {
            _history.Clear();
        }
    }
}