using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Graph;
using System.Linq;

namespace ERN_Builder.Service.Graph
{
	static public class DijkstraService
	{
	static	public PathResult FindShortestPath(
			List<Node> nodes,
			List<Edge> edges,
			string sourceId,
			string targetId)
		{
			var distances = nodes.ToDictionary(
				n => n.VertexId,
				_ => double.PositiveInfinity);

			var previous = new Dictionary<string, string>();

			var unvisited = new HashSet<string>(
				nodes.Select(n => n.VertexId));

			distances[sourceId] = 0;

			while (unvisited.Count > 0)
			{
				string current = unvisited
					.OrderBy(id => distances[id])
					.First();

				if (double.IsPositiveInfinity(distances[current]))
					break;

				if (current == targetId)
					break;

				unvisited.Remove(current);

				var neighbors = edges.Where(
					e => e.Source == current);

				foreach (var edge in neighbors)
				{
					if (!unvisited.Contains(edge.Target))
						continue;

					if (edge.Distance < 0)
						throw new ArgumentException(
							"Dijkstra does not support negative weights");

                    double newDistance = distances[current] + edge.Distance;

                    if (newDistance < distances[edge.Target])
					{
						distances[edge.Target] = newDistance;
						previous[edge.Target] = current;
					}
				}
			}

			if (sourceId != targetId &&
				!previous.ContainsKey(targetId))
				return new PathResult {TotalWeight=null};

			var path = new List<string>();

			string vertex = targetId;

			while (vertex != sourceId)
			{
				path.Add(vertex);
				vertex = previous[vertex];
			}

			path.Add(sourceId);
			path.Reverse();

			double totalWeight = 0;

			for (int i = 0; i < path.Count - 1; i++)
			{
				var edge = edges.First(e =>
					e.Source == path[i] &&
					e.Target == path[i + 1]);

				totalWeight += edge.Distance;
			}
			return new PathResult { Path=path,TotalWeight=totalWeight };
		}
	}
}