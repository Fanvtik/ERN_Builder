using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Model.Graph
{
	public class Graph
	{
		public List<Node> Nodes { get; set; } = new();
		public List<Edge> Edges { get; set; } = new();
	}



}
