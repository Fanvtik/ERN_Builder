using ERN_Builder.Controls;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.ViewModel.Graphs;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.WpfGraphControl;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class GraphPage : Page, INavigationAware
	{
		private readonly GraphViewModel _viewModel;


		public GraphPage(GraphViewModel vm)
		{
			InitializeComponent();
			DataContext = vm;
			_viewModel = vm;
		}
		public async Task OnNavigateToAsync(object? param = null)
		{
			int? id = param as int?;
			if (id == null)
			{
				throw new ArgumentNullException(nameof(param));
			}
			await _viewModel.Load(id.Value);
		}

        /*private void Viewer_MouseDown(object sender, MsaglMouseEventArgs e)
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
}*/

    }
}