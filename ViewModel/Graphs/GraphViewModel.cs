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
		private Graph graph = new("Graph");

		[ObservableProperty]
		private string status = "Граф пуст";
		[ObservableProperty]
		Node? selectedNode;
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
		private void AddNode()
		{
			string id = $"N{++_nodeCounter}";

			AddNodeInternal(id);

			RefreshGraph();

			Status = $"Добавлена вершина {id}";
		}

		[RelayCommand]
		private void ConnectLastTwo()
		{
			if (_graphModel.Nodes.Count < 2)
			{
				Status = "Недостаточно вершин";
				return;
			}

			var lastTwo = _graphModel.Nodes
				.TakeLast(2)
				.ToList();

			AddEdgeInternal(
				lastTwo[0].Id,
				lastTwo[1].Id);

			RefreshGraph();

			Status = $"Соединены {lastTwo[0].Id} и {lastTwo[1].Id}";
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
			if(SelectedNode == null)
			{
				Status = "Оберіть вершину";
				return;
			}
			var snId = SelectedNode.Id;
			string newNId = $"{snId.First()}{_nodeCounter++}";
			AddNodeInternal(snId);
			AddEdgeInternal(SelectedNode.Id, newNId.ToString());
			RefreshGraph();
		}
		[RelayCommand]
		private void RemoveSelectedNode()
		{
			if (SelectedNode == null)
			{
				Status = "Вершина не выбрана";
				return;
			}

			string id = SelectedNode.Id;

			RemoveNode(id);

			SelectedNode = null;

			RefreshGraph();

			Status = $"Вершина {id} удалена";
		}
	}
}
