using System.Windows;
using System.Windows.Controls;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.WpfGraphControl;

namespace ERN_Builder.Controls
{
	public partial class BindableGraphViewer : UserControl
	{
		private readonly GraphViewer _viewer;

		public static readonly DependencyProperty GraphSourceProperty =
			DependencyProperty.Register(
				nameof(GraphSource),
				typeof(Graph),
				typeof(BindableGraphViewer),
				new PropertyMetadata(null, OnGraphSourceChanged));

		public Graph? GraphSource
		{
			get => (Graph?)GetValue(GraphSourceProperty);
			set => SetValue(GraphSourceProperty, value);
		}

		public BindableGraphViewer()
		{
			InitializeComponent();

			_viewer = new GraphViewer();
			_viewer.BindToPanel(ViewerContainer);

			Loaded += (_, _) => UpdateGraph();
		}

		private static void OnGraphSourceChanged(
			DependencyObject d,
			DependencyPropertyChangedEventArgs e)
		{
			var control = (BindableGraphViewer)d;
			control.UpdateGraph();
		}

		private void UpdateGraph()
		{
			if (_viewer == null || GraphSource == null)
				return;

			_viewer.Graph = GraphSource;
		}
	}
}