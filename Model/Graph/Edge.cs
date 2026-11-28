namespace ERN_Builder.Model.Graph
{
	public class Edge
	{
        public int Id { get; set; }
        public string Source { get; set; } = "";
		public string Target { get; set; } = "";
        public int Distance { get; set; }
        public int MaxFlow { get; set; }
		public int GraphId { get; set; }
		public Graph Graph { get; set; } = default!;
        public double Weight { get; set; } = 1;

    }
}
