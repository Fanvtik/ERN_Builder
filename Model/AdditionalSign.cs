namespace ERN_Builder.Model
{
	public class AdditionalSign
	{
        public int Id { get; set; }
        public string Name { get; set; } = "";
		public string Description { get; set; } = "";
        public List<Sign> Signs { get; set; } = new();
    }
}
