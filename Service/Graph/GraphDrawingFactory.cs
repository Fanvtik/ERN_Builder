using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Graph;
using ERN_Builder.ViewModel.Graphs;
using Microsoft.Msagl.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Service.Graph
{
	public static class GraphDrawingFactory
	{
		public static Microsoft.Msagl.Drawing.Graph Create(GraphDTO model)
		{
		var graph = new Microsoft.Msagl.Drawing.Graph("Graph")
			{
				Attr =
			{
				LayerDirection = LayerDirection.LR,
				

			}
			};

            // Создаём вершины
            foreach (var nodeModel in model.Nodes)
            {
                var node = graph.AddNode(nodeModel.VertexId);

				node.LabelText = nodeModel.Label;

				GraphStyler.SetDefaultNodeStyle(node);
			}

			// Создаём рёбра
			foreach (var edgeModel in model.Edges)
			{
				var edge = graph.AddEdge(
        edgeModel.Source,
        edgeModel.Weight.ToString(),
        edgeModel.Target);

				GraphStyler.SetDefaultEdgeStyle(edge);
			}

			return graph;
		}

        public static Microsoft.Msagl.Drawing.Graph Create(GraphDTO model, GraphMode mode = GraphMode.None)
        {
            var graph = new Microsoft.Msagl.Drawing.Graph("Graph")
            {
                Attr =
        {
            LayerDirection = LayerDirection.LR
        }
            };

            foreach (var nodeModel in model.Nodes)
            {
                var node = graph.AddNode(nodeModel.VertexId);
                node.LabelText = nodeModel.Label;
                GraphStyler.SetDefaultNodeStyle(node);
            }

            foreach (var edgeModel in model.Edges)
            {
                string label = mode switch
                {
                    GraphMode.Search => $"{edgeModel.Weight} м",
                    GraphMode.MaxFlow => $"потік: {edgeModel.Weight}",
                    _ => "" // GraphMode.None — без підпису
                };

                var edge = string.IsNullOrEmpty(label)
                    ? graph.AddEdge(edgeModel.Source, edgeModel.Target)
                    : graph.AddEdge(edgeModel.Source, label, edgeModel.Target);

                GraphStyler.SetDefaultEdgeStyle(edge);
            }
                        return graph;
        }
    }
}
