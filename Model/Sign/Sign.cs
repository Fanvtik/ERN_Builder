using ERN_Builder.Model.Graph;

namespace ERN_Builder.Model.Sign
{
    public class Sign
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Number { get; set; }
        public int CategoryId { get; set; }
        public string? ImagePath { get; set; } = "";
        public SignCategory Category { get; set; } = default!;
        public List<Node> Nodes { get; set; } = new();
    }
}
