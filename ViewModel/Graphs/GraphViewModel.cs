using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Msagl.Drawing;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Service.Graph;

namespace ERN_Builder.ViewModel.Graphs
{
    public partial class GraphViewModel : ObservableObject
	{
		private readonly Model.Graph.Graph _graphModel = new();
		private int _nodeCounter = 0;

		[ObservableProperty]
		bool isCreateEdgeMode;

		[ObservableProperty]
		string? selectedNodeId;
		[ObservableProperty]
		private Graph graph = new("Graph");

		[ObservableProperty]
		private string status = "Граф пуст";
		public GraphViewModel()
		{
			CreateSampleGraph();
		}
		[RelayCommand]
		private void CreateSampleGraph()
		{
			_graphModel.Nodes.Clear();
			_graphModel.Edges.Clear();
			_nodeCounter = 0;

			AddNodeInternal("A");
			AddNodeInternal("B");
			AddNodeInternal("C");
			AddNodeInternal("D");

			AddEdgeInternal("A", "B");
			AddEdgeInternal("A", "C");
			AddEdgeInternal("B", "D");
			AddEdgeInternal("C", "D");

			RefreshGraph();

			Status = "Создан тестовый граф";
		}
		[RelayCommand]
		private void AddEdge(string[] nodes)
		{
			string sourceId = nodes[0];
			string targetId = nodes[1];
			if (sourceId==null||targetId==null)
				return;

			if (sourceId == targetId)
			{
				Status = "Нельзя соединить вершину с самой собой";
				return;
			}

			if (!_graphModel.Nodes.Any(n => n.Id == sourceId) ||
				!_graphModel.Nodes.Any(n => n.Id == targetId))
				return;

			bool exists = _graphModel.Edges.Any(e =>
				(e.Source == sourceId && e.Target == targetId) ||
				(e.Source == targetId && e.Target == sourceId));

			if (exists)
			{
				Status = "Ребро уже существует";
				return;
			}

			AddEdgeInternal(sourceId, targetId);
			RefreshGraph();

			Status = $"Добавлено ребро: {sourceId} → {targetId}";
		}
		[RelayCommand]
		private void RemoveSelectedEdge(string[] nodes)
		{

			string sourceId = nodes[0];
			string targetId = nodes[1];
			if (sourceId == null || targetId == null)
				return;

			_graphModel.Edges.RemoveAll(e =>
				(e.Source == sourceId && e.Target == targetId) ||
				(e.Source == targetId && e.Target == sourceId));

			RefreshGraph();

			Status = $"Ребро {sourceId} — {targetId} удалено";
		}

		[RelayCommand]
		private void ClearGraph()
		{
			_graphModel.Nodes.Clear();
			_graphModel.Edges.Clear();

			_nodeCounter = 0;

			RefreshGraph();

			Status = "Граф очищен";
		}
		private void AddNodeInternal(string id)
		{
			_graphModel.Nodes.Add(new Model.Graph.Node
			{
				Id = id,
				Label = id
			});
		}
		private void RemoveNode(string id)
		{
			_graphModel.Nodes.RemoveAll(n => n.Id == id);

			_graphModel.Edges.RemoveAll(e =>
				e.Source == id || e.Target == id);
		}
		private void AddEdgeInternal(string source, string target)
		{
			// Не допускаем дубликаты рёбер
			bool exists = _graphModel.Edges.Any(e =>
				e.Source == source && e.Target == target);

			if (!exists)
			{
				_graphModel.Edges.Add(new Model.Graph.Edge
				{
					Source = source,
					Target = target
				});
			}
		}

		public void RefreshGraph()
		{
			var newGraph = new Graph("Graph")
			{
				Attr =
			{
				LayerDirection = LayerDirection.LR
			}
			};

			// Создание вершин
			foreach (var nodeModel in _graphModel.Nodes)
			{
				var node = newGraph.AddNode(nodeModel.Id);

				node.Label = new(nodeModel.Label);
				GraphStyler.SetDefaultNodeStyle(node);
			}

			// Создание связей
			foreach (var edgeModel in _graphModel.Edges)
			{
				var edge = newGraph.AddEdge(
					edgeModel.Source,
					edgeModel.Target);

				GraphStyler.SetDefaultEdgeStyle(edge);
			}

			Graph = newGraph;
		}

		[RelayCommand]	
		void AddToSelectedKnot()
		{
			if(SelectedNodeId == null)
			{
				Status = "Оберіть вершину";
				return;
			}
			var snId = SelectedNodeId;
			string newNId = $"{snId.First()}{_nodeCounter++}";
			AddNodeInternal(newNId);
			AddEdgeInternal(SelectedNodeId, newNId.ToString());
			RefreshGraph();
		}
		[RelayCommand]
		private void RemoveSelectedNode()
		{
			if (SelectedNodeId == null)
			{
				Status = "Вершина не выбрана";
				return;
			}

			

			RemoveNode(SelectedNodeId);

			Status = $"Вершина {SelectedNodeId} удалена";
			SelectedNodeId = null;

			RefreshGraph();

		}
	}
}
