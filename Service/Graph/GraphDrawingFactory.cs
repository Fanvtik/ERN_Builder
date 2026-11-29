using ERN_Builder.DTO.Graph;
using ERN_Builder.ViewModel.Graphs;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.Core.Geometry;
using Microsoft.Msagl.Core.Geometry.Curves;
using Microsoft.Msagl.Miscellaneous;

namespace ERN_Builder.Service.Graph
{
    public static class GraphDrawingFactory
    {
        public static Microsoft.Msagl.Drawing.Graph Create(GraphDTO model, GraphMode mode = GraphMode.None)
        {
            var graph = new Microsoft.Msagl.Drawing.Graph("Graph")
            {
                Attr = {
                    LayerDirection = LayerDirection.LR,
                    NodeSeparation = 28,
                    LayerSeparation = 45
                }
            };

            var validNodeIds = new HashSet<string>();

            foreach (var nodeModel in model.Nodes)
            {
                if (string.IsNullOrWhiteSpace(nodeModel.VertexId))
                    continue;

                var node = graph.AddNode(nodeModel.VertexId);

                node.LabelText = (nodeModel.Label ?? nodeModel.VertexId)
                    .Split('\n')[0].Trim();

                GraphStyler.SetDefaultNodeStyle(node);
                validNodeIds.Add(nodeModel.VertexId);
            }

            foreach (var edgeModel in model.Edges)
            {
                if (string.IsNullOrWhiteSpace(edgeModel.Source) ||
                    string.IsNullOrWhiteSpace(edgeModel.Target) ||
                    !validNodeIds.Contains(edgeModel.Source) ||
                    !validNodeIds.Contains(edgeModel.Target))
                {
                    continue;
                }

                string label = mode switch
                {
                    GraphMode.Search => $"{edgeModel.Weight} м",
                    GraphMode.MaxFlow => $"потік: {edgeModel.Weight}",
                    _ => edgeModel.Weight.ToString()
                };

                var edge = graph.AddEdge(edgeModel.Source, label, edgeModel.Target);
                GraphStyler.SetDefaultEdgeStyle(edge);
            }

            graph.CreateGeometryGraph();

            bool hasSavedPositions = model.Nodes.Any(n =>
                (n.PosX.HasValue && n.PosX.Value != 0) ||
                (n.PosY.HasValue && n.PosY.Value != 0));

            foreach (var nodeModel in model.Nodes)
            {
                var node = graph.FindNode(nodeModel.VertexId);

                if (node?.GeometryNode == null)
                    continue;

                // Створюємо початкову геометрію вузла
                node.GeometryNode.BoundaryCurve =
                    CurveFactory.CreateRectangleWithRoundedCorners(
                        60, 30, 3, 3, new Point(0, 0));

                if (hasSavedPositions &&
                    nodeModel.PosX.HasValue &&
                    nodeModel.PosY.HasValue)
                {
                    node.GeometryNode.Center = new Point(
                        nodeModel.PosX.Value,
                        nodeModel.PosY.Value);
                }
            }

            // Якщо координати ще не збережені (усі нулі) — розкладаємо граф автоматично
            if (!hasSavedPositions && graph.Nodes.Any())
            {
                LayoutHelpers.CalculateLayout(
                    graph.GeometryGraph,
                    graph.LayoutAlgorithmSettings,
                    null);
            }

            return graph;
        }
    }
}
