namespace ERN_Builder.Model.Graph
{
	public class Node
	{
		public int Id { get; set; }
		public string VertexId { get; set; }
		public string Label { get; set; } = "";
		public double? PosX { get; set; }
		public double? PosY { get; set; }
		public string Name { get; set; } = "";
        public List<Sign.Sign> Signs { get; set; }=new();
        public int GraphId { get; set; }
		public Graph Graph { get; set; } = default!;
        public int? SubGraphId { get; set; }
        public Graph? SubGraph { get; set; }
    }
}
