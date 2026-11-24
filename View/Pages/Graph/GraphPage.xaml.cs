using ERN_Builder.ViewModel.Graphs;
using ERN_Builder.VM;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.WpfGraphControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ERN_Builder.View.Pages.Graph
{
    /// <summary>
    /// Логика взаимодействия для GraphPage.xaml
    /// </summary>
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

		private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(GraphViewModel.Graph))
			{
				_viewer.Graph = _viewModel.Graph;
			}
		}
		private void Viewer_MouseDown(object sender, MsaglMouseEventArgs e)
		{
			if (_viewer.ObjectUnderMouseCursor is IViewerNode viewerNode)
			{
				var node = viewerNode.Node;

				_viewModel.SelectedNode = node;
				_viewModel.Status = $"Обрана вершина з id {node.Id})";
			}
			else
			{
				_viewModel.SelectedNode = null;
			}
		}
	}
}
