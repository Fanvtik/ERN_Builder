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

        [RelayCommand]
		private void AttachSign()
		{
            // Перевіряємо, чи обрано вершину на графі перед прив'язкою знака
            if (SelectedNode == null)
            {
                Status = "Оберіть вершину";
                return;
            }

            // Отримуємо список усіх дорожніх знаків із бази даних SQLite через фабрику контексту
            using var db = new ERN_Builder.Data.DBContextFactory().CreateDbContext(System.Array.Empty<string>());
            var signs = db.Signs.ToList();

            // Якщо в таблиці знаків порожньо — повідомляємо у статус і виходимо
            if (signs.Count == 0)
            {
                Status = "У базі немає жодного знака";
                return;
            }

            // Створюємо модальне вікно вибору дорожнього знака поверх головного вікна програми
            var dialog = new System.Windows.Window
            {
                Title = $"Оберіть знак для вершини {SelectedNode.Id}",
                Width = 360,
                Height = 400,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = System.Windows.Application.Current?.MainWindow,
                ResizeMode = System.Windows.ResizeMode.NoResize
            };

            // Налаштовуємо сітку вікна: верхній рядок під список, нижній — під кнопку підтвердження
            var grid = new System.Windows.Controls.Grid { Margin = new System.Windows.Thickness(14) };
            grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new System.Windows.GridLength(1, System.Windows.GridUnitType.Star) });
            grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = System.Windows.GridLength.Auto });

            // Список знаків із бази даних (відображається назва знака)
            var listBox = new System.Windows.Controls.ListBox
            {
                ItemsSource = signs,
                DisplayMemberPath = nameof(ERN_Builder.Model.Sign.Name),
                FontSize = 14
            };
            System.Windows.Controls.Grid.SetRow(listBox, 0);

            // Кнопка підтвердження вибору (також спрацьовує по натисканню Enter)
            var okBtn = new System.Windows.Controls.Button
            {
                Content = "Додати",
                Height = 32,
                Margin = new System.Windows.Thickness(0, 10, 0, 0),
                IsDefault = true
            };

            // Закриваємо вікно з результатом true, якщо в списку обрано елемент
            okBtn.Click += (_, _) =>
            {
                if (listBox.SelectedItem != null)
                    dialog.DialogResult = true;
            };

            // Дозволяємо також підтвердити вибір подвійним кліком по рядку
            listBox.MouseDoubleClick += (_, _) =>
            {
                if (listBox.SelectedItem != null)
                    dialog.DialogResult = true;
            };
            System.Windows.Controls.Grid.SetRow(okBtn, 1);

            // Додаємо список і кнопку у сітку вікна
            grid.Children.Add(listBox);
            grid.Children.Add(okBtn);
            dialog.Content = grid;

            // Відкриваємо вікно вибору; якщо закрили або нічого не обрали — припиняємо виконання
            if (dialog.ShowDialog() != true || listBox.SelectedItem is not ERN_Builder.Model.Sign selectedSign)
                return;

            // Зберігаємо короткий номер знака у підпис моделі вершини (щоб не роздувати коло)
            // та зберігаємо повний об'єкт Sign у SelectedNode.UserData для списку правої панелі
            var nodeModel = _graphModel.Nodes.FirstOrDefault(n => n.Id == SelectedNode.Id);
            if (nodeModel != null)
            {
                nodeModel.Label = $"{nodeModel.Id}\n№{selectedSign.Number}";
                RefreshGraph();

                // Знаходимо оновлену вершину MSAGL та прикріплюємо до неї обраний знак
                var updatedNode = Graph.FindNode(nodeModel.Id);
                if (updatedNode != null)
                {
                    updatedNode.UserData = selectedSign;
                    SelectedNode = updatedNode;
                }
            }

            // Оновлюємо текст статусу на правій панелі
            Status = $"До вершини {SelectedNode?.Id} прив'язано знак \"{selectedSign.Name}\"";
        }
    }
}
