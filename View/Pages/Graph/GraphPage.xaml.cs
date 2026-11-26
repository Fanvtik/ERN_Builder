using ERN_Builder.ViewModel.Graphs;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.WpfGraphControl;
using System.ComponentModel;
using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Sign
{
	public partial class GraphPage : Page
	{
		private readonly GraphViewer _viewer;
		private readonly GraphViewModel _viewModel;


		public GraphPage(GraphViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = _viewModel;

			_viewer = new GraphViewer();
			_viewer.BindToPanel(GraphContainer);

			_viewer.Graph = _viewModel.Graph;
			
			_viewer.MouseDown += Viewer_MouseDown;
			_viewModel.PropertyChanged += ViewModel_PropertyChanged;
			Loaded += (_, _) => _viewModel.RefreshGraph();
		}

		void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(GraphViewModel.Graph))
			{
				_viewer.Graph = _viewModel.Graph;
			}
		}
		private void Viewer_MouseDown(object sender, MsaglMouseEventArgs e)
		{
			if (_viewer.ObjectUnderMouseCursor is IViewerEdge viewerEdge)
			{
				
				var edge = viewerEdge.Edge;

				string source = edge.Source;
				string target = edge.Target;

				_viewModel.RemoveSelectedEdgeCommand.Execute(
					new[] { source, target });

			}
			if (_viewer.ObjectUnderMouseCursor is IViewerNode viewerNode)
			{
				var current = viewerNode.Node;
				var previous = _viewModel.SelectedNode;


				if (previous != null && _viewModel.IsCreateEdgeMode)
				{
					_viewModel.AddEdgeCommand.Execute(new[] {previous.Id,current.Id});
				}
				_viewModel.SelectedNode = current;
				
			}
			else
			{
				_viewModel.SelectedNode = null;

			}
			_viewModel.Status = $"Обрана вершина з id {_viewModel.SelectedNode.Id})";

			e.Handled=true;
		}
		
	}
}