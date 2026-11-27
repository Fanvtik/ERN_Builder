using CommunityToolkit.Mvvm.ComponentModel;

namespace ERN_Builder.DTO.Graph
{
	public partial class GraphDTO : ObservableObject
	{
		[ObservableProperty]
		private int id;

		[ObservableProperty]
		private string name = "";

		[ObservableProperty]
		private Microsoft.Msagl.Drawing.Graph graph = new("Graph");
	}
}