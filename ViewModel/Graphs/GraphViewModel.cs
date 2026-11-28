using AutoMapper;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Graph;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service.Graph;
using Microsoft.Msagl.Drawing;

namespace ERN_Builder.ViewModel.Graphs
{
    public partial class GraphViewModel : ObservableObject
    {
        private readonly Dictionary<string, Sign> _attachedSigns = new();
        readonly GraphService _service;
        private readonly IMapper _mapper;
        int _nodeCounter = 0;

        [ObservableProperty]
        private Microsoft.Msagl.Drawing.Graph graphContainer = new("Graph");

        [ObservableProperty]
        private GraphDTO? graph;

        [ObservableProperty]
        private Microsoft.Msagl.Drawing.Node? selectedNode;

        [ObservableProperty]
        private string status = "Граф порожній";

        [ObservableProperty]
        private bool isCreateEdgeMode;

        [ObservableProperty]
        private string edgeWeight = "1";

        public GraphViewModel(GraphService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(WeightLabel))]
        [NotifyPropertyChangedFor(nameof(WeightUnit))]
        private GraphMode currentMode = GraphMode.Search;

        public string WeightLabel => CurrentMode == GraphMode.MaxFlow
            ? "Пропуск. здатність:"
            : "Довжина:";

        public string WeightUnit => CurrentMode == GraphMode.MaxFlow
            ? "потік"
            : "м";

        partial void OnCurrentModeChanged(GraphMode value)
        {
            Status = value == GraphMode.MaxFlow
                ? "Режим: Максимальний потік"
                : "Режим: Пошук шляху";
        }

        void RefreshGraph()
        {
            if (Graph == null) return;
            GraphContainer = GraphDrawingFactory.Create(Graph);

            // Відновлюємо прив'язані знаки після перестворення MSAGL-вузлів
            foreach (var pair in _attachedSigns)
            {
                var msaglNode = GraphContainer.FindNode(pair.Key);
                if (msaglNode != null)
                    msaglNode.UserData = pair.Value;
            }
        }

        private (string Id, string Label) GenerateUniqueNode(string prefix)
        {
            string id;
            string label;
            do
            {
                int num = _nodeCounter++;
                label = $"{prefix}{num}";
                id = $"G{Graph!.Id}_{label}";
            } while (Graph!.Nodes.Any(n => n.VertexId == id));

            return (id, label);
        }

        [RelayCommand]
        public async Task Load(int id)
        {
            var loadedGraph = await _service.GetByIdAsync(id);
            if (loadedGraph == null)
                throw new Exception("Graph was not Found");

            _attachedSigns.Clear();
            Graph = _mapper.Map<GraphDTO>(loadedGraph);
            _nodeCounter = Graph.Nodes.Count;
            RefreshGraph();

            Status = "Граф завантажено";
        }

        [RelayCommand]
        private void AddEdge(string[] nodes)
        {
            if (Graph == null || nodes.Length < 2) return;

            string sourceId = nodes[0];
            string targetId = nodes[1];
            if (string.IsNullOrEmpty(sourceId) || string.IsNullOrEmpty(targetId))
                return;

            if (sourceId == targetId)
            {
                Status = "Не можна з'єднати вершину саму з собою";
                return;
            }

            if (!Graph.Nodes.Any(n => n.VertexId == sourceId) ||
                !Graph.Nodes.Any(n => n.VertexId == targetId))
                return;

            bool exists = Graph.Edges.Any(e =>
                (e.Source == sourceId && e.Target == targetId) ||
                (e.Source == targetId && e.Target == sourceId));

            if (exists)
            {
                Status = "Ребро вже існує";
                return;
            }

            if (!double.TryParse(EdgeWeight.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double weight) || weight <= 0)
            {
                Status = "Введіть коректну вагу (> 0)";
                return;
            }
            
            AddEdgeInternal(sourceId, targetId, weight);
            Status = $"Додано ребро: {sourceId} → {targetId} (вага: {weight})";
        }

        [RelayCommand]
        private void RemoveSelectedEdge(string[] nodes)
        {
            if (Graph == null || nodes.Length < 2) return;

            string sourceId = nodes[0];
            string targetId = nodes[1];
            if (string.IsNullOrEmpty(sourceId) || string.IsNullOrEmpty(targetId))
                return;

            var edgesToRemove = Graph.Edges
                .Where(e =>
                    (e.Source == sourceId && e.Target == targetId) ||
                    (e.Source == targetId && e.Target == sourceId))
                .ToList();

            foreach (var edge in edgesToRemove)
                Graph.Edges.Remove(edge);

            RefreshGraph();
            Status = $"Ребро {sourceId} — {targetId} видалено";
        }

        [RelayCommand]
        private void ClearGraph()
        {
            if (Graph == null) return;

            Graph.Nodes.Clear();
            Graph.Edges.Clear();
            _attachedSigns.Clear();
            _nodeCounter = 0;
            SelectedNode = null;

            RefreshGraph();
            Status = "Граф очищено";
        }

        private void AddNode(string id, string label)
        {
            if (Graph == null || Graph.Nodes.Any(n => n.VertexId == id))
                return;

            Graph.Nodes.Add(new Model.Graph.Node
            {
                VertexId = id,
                Label = label,
                GraphId = Graph.Id
            });
            RefreshGraph();
        }

        private void RemoveNode(string id)
        {
            if (Graph == null) return;

            var nodesToRemove = Graph.Nodes.Where(n => n.VertexId == id).ToList();
            foreach (var node in nodesToRemove)
                Graph.Nodes.Remove(node);

            var edgesToRemove = Graph.Edges
                .Where(e => e.Source == id || e.Target == id)
                .ToList();
            foreach (var edge in edgesToRemove)
                Graph.Edges.Remove(edge);

            _attachedSigns.Remove(id);
            RefreshGraph();
        }

        private void AddEdgeInternal(string source, string target, double weight = 1)
        {
            if (Graph == null) return;

            bool exists = Graph.Edges.Any(e =>
                e.Source == source && e.Target == target);

            if (exists) return;

            Graph.Edges.Add(new EdgeDTO
            {
                Source = source,
                Target = target,
                Weight = weight,
                GraphId = Graph.Id
            });
            RefreshGraph();
        }

        [RelayCommand]
        private void AddToSelectedKnot()
        {
            if (Graph == null) return;

            if (SelectedNode == null)
            {
                var (id, label) = GenerateUniqueNode("N");
                AddNode(id, label);
                Status = $"Додано вузол {label}";
                return;
            }

            var snId = SelectedNode.Id;
            string prefix = string.IsNullOrEmpty(SelectedNode.LabelText)
                ? "N"
                : SelectedNode.LabelText[0].ToString();

            var (newId, newLabel) = GenerateUniqueNode(prefix);
            AddNode(newId, newLabel);
            AddEdgeInternal(snId, newId);
            Status = $"Додано вузол {newLabel}";
        }

        [RelayCommand]
        private void RemoveSelectedNode()
        {
            if (SelectedNode == null || string.IsNullOrEmpty(SelectedNode.Id))
            {
                Status = "Вершину не обрано";
                return;
            }

            string removedId = SelectedNode.Id;
            RemoveNode(removedId);
            SelectedNode = null;
            Status = $"Вершину {removedId} видалено";
        }

        [RelayCommand]
        private void OpenTemplate()
        {
            if (Graph == null) return;

            Graph.Nodes.Clear();
            Graph.Edges.Clear();
            _attachedSigns.Clear();

            string p = $"G{Graph.Id}_";
            string center = $"{p}C0";
            string n1 = $"{p}N1";
            string n2 = $"{p}N2";
            string n3 = $"{p}N3";

            Graph.Nodes.Add(new Model.Graph.Node { VertexId = center, Label = "C0", GraphId = Graph.Id });
            Graph.Nodes.Add(new Model.Graph.Node { VertexId = n1, Label = "N1", GraphId = Graph.Id });
            Graph.Nodes.Add(new Model.Graph.Node { VertexId = n2, Label = "N2", GraphId = Graph.Id });
            Graph.Nodes.Add(new Model.Graph.Node { VertexId = n3, Label = "N3", GraphId = Graph.Id });

            Graph.Edges.Add(new EdgeDTO { Source = center, Target = n1, Weight = 1, GraphId = Graph.Id });
            Graph.Edges.Add(new EdgeDTO { Source = center, Target = n2, Weight = 1, GraphId = Graph.Id });
            Graph.Edges.Add(new EdgeDTO { Source = center, Target = n3, Weight = 1, GraphId = Graph.Id });

            _nodeCounter = Graph.Nodes.Count;
            SelectedNode = null;

            RefreshGraph();
            Status = "Завантажено шаблон «Перехрестя 2×1»";
        }

        [RelayCommand]
        private void DetailNode()
        {
            if (SelectedNode == null)
            {
                Status = "Оберіть вершину для деталізації";
                return;
            }

            var signInfo = SelectedNode.UserData is Sign sign
                ? $"№{sign.Number} — {sign.Name}"
                : "Не прив'язано";

            System.Windows.MessageBox.Show(
                $"Вузол: {SelectedNode.Id}\nПов'язаний знак: {signInfo}",
                $"Деталі вузла {SelectedNode.Id}",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        [RelayCommand]
        private void AttachSign()
        {
            if (Graph == null || SelectedNode == null)
            {
                Status = "Оберіть вершину";
                return;
            }

            using var db = new ERN_Builder.Data.DBContextFactory().CreateDbContext(Array.Empty<string>());
            var signs = db.Signs.ToList();

            if (signs.Count == 0)
            {
                Status = "У базі немає жодного знака";
                return;
            }

            var dialog = new System.Windows.Window
            {
                Title = $"Оберіть знак для вершини {SelectedNode.Id}",
                Width = 360,
                Height = 400,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = System.Windows.Application.Current?.MainWindow,
                ResizeMode = System.Windows.ResizeMode.NoResize
            };

            var grid = new System.Windows.Controls.Grid { Margin = new System.Windows.Thickness(14) };
            grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new System.Windows.GridLength(1, System.Windows.GridUnitType.Star) });
            grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = System.Windows.GridLength.Auto });

            var listBox = new System.Windows.Controls.ListBox
            {
                ItemsSource = signs,
                DisplayMemberPath = nameof(Sign.Name),
                FontSize = 14
            };
            System.Windows.Controls.Grid.SetRow(listBox, 0);

            var okBtn = new System.Windows.Controls.Button
            {
                Content = "Додати",
                Height = 32,
                Margin = new System.Windows.Thickness(0, 10, 0, 0),
                IsDefault = true
            };

            okBtn.Click += (_, _) =>
            {
                if (listBox.SelectedItem != null)
                    dialog.DialogResult = true;
            };

            listBox.MouseDoubleClick += (_, _) =>
            {
                if (listBox.SelectedItem != null)
                    dialog.DialogResult = true;
            };
            System.Windows.Controls.Grid.SetRow(okBtn, 1);

            grid.Children.Add(listBox);
            grid.Children.Add(okBtn);
            dialog.Content = grid;

            if (dialog.ShowDialog() != true || listBox.SelectedItem is not Sign selectedSign)
                return;

            var nodeModel = Graph.Nodes.FirstOrDefault(n => n.VertexId == SelectedNode.Id);
            if (nodeModel != null)
            {
                _attachedSigns[nodeModel.VertexId] = selectedSign;
                string baseLabel = nodeModel.Label.Split('\n')[0];
                nodeModel.Label = $"{baseLabel}\n№{selectedSign.Number}";
                RefreshGraph();

                var updatedNode = GraphContainer.FindNode(nodeModel.VertexId);
                if (updatedNode != null)
                {
                    updatedNode.UserData = selectedSign;
                    SelectedNode = updatedNode;
                }
            }

            Status = $"До вершини {SelectedNode?.Id} прив'язано знак \"{selectedSign.Name}\"";
        }

        [RelayCommand]
        private async Task SaveGraphAsync()
        {
            if (Graph == null) return;

            try
            {
                var entity = _mapper.Map<Model.Graph.Graph>(Graph);
                await _service.UpdateAsync(entity);
                Status = "Граф збережено";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "Помилка збереження графа");
            }
        }

        [RelayCommand]
        private void EditEdgeWeight(string[] nodes)
        {
            if (Graph == null || nodes.Length < 2) return;

            string sourceId = nodes[0];
            string targetId = nodes[1];

            var edge = Graph.Edges.FirstOrDefault(e =>
                e.Source == sourceId && e.Target == targetId);

            if (edge == null) return;

            string paramName = CurrentMode == GraphMode.MaxFlow
                ? "Пропускна здатність"
                : "Довжина ребра";

            var dialog = new System.Windows.Window
            {
                Title = $"{paramName}: {sourceId} → {targetId}",
                Width = 300,
                Height = 145,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = System.Windows.Application.Current?.MainWindow,
                ResizeMode = System.Windows.ResizeMode.NoResize
            };

            var panel = new System.Windows.Controls.StackPanel
            {
                Margin = new System.Windows.Thickness(14)
            };

            var input = new System.Windows.Controls.TextBox
            {
                Text = edge.Weight.ToString(System.Globalization.CultureInfo.InvariantCulture),
                FontSize = 14,
                Height = 32,
                VerticalContentAlignment = System.Windows.VerticalAlignment.Center
            };
            input.SelectAll();

            var okBtn = new System.Windows.Controls.Button
            {
                Content = "Зберегти",
                Height = 32,
                Margin = new System.Windows.Thickness(0, 10, 0, 0),
                IsDefault = true
            };
            okBtn.Click += (_, _) => dialog.DialogResult = true;

            panel.Children.Add(input);
            panel.Children.Add(okBtn);
            dialog.Content = panel;
            dialog.Loaded += (_, _) => input.Focus();

            if (dialog.ShowDialog() != true)
                return;

            if (!double.TryParse(input.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double newWeight) || newWeight <= 0)
            {
                Status = "Введіть коректне значення (> 0)";
                return;
            }

            edge.Weight = newWeight;
            RefreshGraph();
            Status = $"{paramName} {sourceId} → {targetId} змінено на {newWeight}";
        }

        public enum GraphMode
        {
            Search,  // Поиск пути (длина / вес)
            MaxFlow  // Максимальный поток (пропускная способность)
        }
    }
}