namespace ERN_Builder.Model
{
	public class Sign
	{
        public int Id { get; set; }
		public string Name { get; set; } = "";
		public string Description { get; set; } = "";
        public int Number { get; set; }
        public int CategoryId { get; set; }
        public SignCategory Category { get; set; }
        public List<AdditionalSign> AdditionalSigns { get; set; } = new();
    }
}
