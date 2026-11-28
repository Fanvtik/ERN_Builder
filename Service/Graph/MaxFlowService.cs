using ERN_Builder.Model.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Service.Graph
{
	public static class MaxFlowService
	{
		static public double Calculate(
	   List<Node> nodes,
	   List<Edge> edges,
	   string sourceId,
	   string sinkId)//вот что надо пердавать
		{
			if (sourceId == sinkId)
				throw new ArgumentException("Source and sink must differ");

			var residual = new Dictionary<(string, string), double>();

			foreach (var edge in edges)
			{
				if (edge.Capacity < 0)
					throw new ArgumentException("Weight cannot be negative");

				var key = (edge.Source, edge.Target);

				residual[key] = residual.GetValueOrDefault(key)
								+ edge.Capacity;

				residual.TryAdd((edge.Target, edge.Source), 0);
			}

			double maxFlow = 0;

			while (true)
			{
				var visited = new HashSet<string>();
				var path = new List<string>();

				if (!FindPath(
					sourceId,
					sinkId,
					nodes,
					residual,
					visited,
					path))
					break;

				double pathFlow = double.MaxValue;

				for (int i = 0; i < path.Count - 1; i++)
				{
					var key = (path[i], path[i + 1]);

					pathFlow = Math.Min(pathFlow, residual[key]);
				}

				for (int i = 0; i < path.Count - 1; i++)
				{
					string u = path[i];
					string v = path[i + 1];

					residual[(u, v)] -= pathFlow;
					residual[(v, u)] += pathFlow;
				}

				maxFlow += pathFlow;
			}

			return maxFlow;
		}

		static private bool FindPath(
			string current,
			string sink,
			List<Node> nodes,
			Dictionary<(string, string), double> residual,
			HashSet<string> visited,
			List<string> path)
		{
			visited.Add(current);
			path.Add(current);

			if (current == sink)
				return true;

			foreach (var node in nodes)
			{
				var key = (current, node.VertexId);

				if (!visited.Contains(node.VertexId) &&
					residual.GetValueOrDefault(key) > 0)
				{
					if (FindPath(
						node.VertexId,
						sink,
						nodes,
						residual,
						visited,
						path))
						return true;
				}
			}

			path.RemoveAt(path.Count - 1);
			return false;
		}
	}
}

