using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.WpfGraphControl;

namespace ERN_Builder.Controls
{
    public partial class BindableGraphViewer : UserControl
    {
        private readonly GraphViewer _viewer;
        private string? _firstNodeId;

        public static readonly DependencyProperty GraphSourceProperty =
            DependencyProperty.Register(
                nameof(GraphSource),
                typeof(Graph),
                typeof(BindableGraphViewer),
                new PropertyMetadata(null, OnGraphSourceChanged));

        public static readonly DependencyProperty SelectedNodeProperty =
            DependencyProperty.Register(
                nameof(SelectedNode),
                typeof(Node),
                typeof(BindableGraphViewer),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty IsCreateEdgeModeProperty =
            DependencyProperty.Register(
                nameof(IsCreateEdgeMode),
                typeof(bool),
                typeof(BindableGraphViewer),
                new PropertyMetadata(false, OnIsCreateEdgeModeChanged));

        public static readonly DependencyProperty AddEdgeCommandProperty =
            DependencyProperty.Register(
                nameof(AddEdgeCommand),
                typeof(ICommand),
                typeof(BindableGraphViewer),
                new PropertyMetadata(null));

        public Graph? GraphSource
        {
            get => (Graph?)GetValue(GraphSourceProperty);
            set => SetValue(GraphSourceProperty, value);
        }

        public Node? SelectedNode
        {
            get => (Node?)GetValue(SelectedNodeProperty);
            set => SetValue(SelectedNodeProperty, value);
        }

        public bool IsCreateEdgeMode
        {
            get => (bool)GetValue(IsCreateEdgeModeProperty);
            set => SetValue(IsCreateEdgeModeProperty, value);
        }

        public ICommand? AddEdgeCommand
        {
            get => (ICommand?)GetValue(AddEdgeCommandProperty);
            set => SetValue(AddEdgeCommandProperty, value);
        }

        public BindableGraphViewer()
        {
            InitializeComponent();

            _viewer = new GraphViewer();
            _viewer.LayoutEditingEnabled = false;
            _viewer.BindToPanel(ViewerContainer);
            _viewer.MouseDown += OnViewerMouseDown;

            Loaded += (_, _) => UpdateGraph();
        }

        private static void OnIsCreateEdgeModeChanged(
    DependencyObject d,
    DependencyPropertyChangedEventArgs e)
        {
            var control = (BindableGraphViewer)d;
            control._firstNodeId = null;

            if (control._viewer != null)
                control._viewer.LayoutEditingEnabled = !(bool)e.NewValue;
        }

        private static void OnGraphSourceChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            ((BindableGraphViewer)d).UpdateGraph();
        }

        private void UpdateGraph()
        {
            if (_viewer == null || GraphSource == null)
                return;

            _viewer.LayoutEditingEnabled = false;
			_viewer.NeedToCalculateLayout = false;
			_viewer.Graph = GraphSource;
            _viewer.LayoutEditingEnabled = !IsCreateEdgeMode;
        }

        public static readonly DependencyProperty EditEdgeCommandProperty =
    DependencyProperty.Register(
        nameof(EditEdgeCommand),
        typeof(ICommand),
        typeof(BindableGraphViewer),
        new PropertyMetadata(null));

        public ICommand? EditEdgeCommand
        {
            get => (ICommand?)GetValue(EditEdgeCommandProperty);
            set => SetValue(EditEdgeCommandProperty, value);
        }

        private void OnViewerMouseDown(object? sender, MsaglMouseEventArgs e)
        {
            if (!e.LeftButtonIsPressed)
                return;

            var drawingObj = _viewer.ObjectUnderMouseCursor?.DrawingObject;

            // Якщо клікнули по тексту (Label) — дістаємо його власника (Node або Edge)
            if (drawingObj is Microsoft.Msagl.Drawing.Label lbl)
                drawingObj = lbl.Owner;

            if (drawingObj is Node node)
            {
                SelectedNode = node;

                if (IsCreateEdgeMode)
                {
                    if (_firstNodeId == null)
                    {
                        _firstNodeId = node.Id;
                    }
                    else if (_firstNodeId != node.Id)
                    {
                        var pair = new[] { _firstNodeId, node.Id };
                        _firstNodeId = null;

                        Dispatcher.BeginInvoke(() =>
                        {
                            if (AddEdgeCommand?.CanExecute(pair) == true)
                                AddEdgeCommand.Execute(pair);
                        });
                    }
                }
            }
            else if (!IsCreateEdgeMode && drawingObj is Edge targetEdge)
            {
                var pair = new[] { targetEdge.Source, targetEdge.Target };

                Dispatcher.BeginInvoke(() =>
                {
                    if (EditEdgeCommand?.CanExecute(pair) == true)
                        EditEdgeCommand.Execute(pair);
                });
            }
            else
            {
                SelectedNode = null;
                _firstNodeId = null;
            }
        }
    }
}