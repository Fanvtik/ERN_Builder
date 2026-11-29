namespace ERN_Builder.Model.Graph
{
	public class Graph
	{
		public int Id { get; set; }
		public string Name { get; set; } = "";
        public List<Node> Nodes { get; set; } = new();
		public List<Edge> Edges { get; set; } = new();
		public List<Node> SubGraphNodes { get; set; } = new();
	}

}
