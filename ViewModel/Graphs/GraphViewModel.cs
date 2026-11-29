using AutoMapper;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Graph;
using ERN_Builder.Interface.Dialog;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service.Graph;
using Microsoft.Msagl.Drawing;

namespace ERN_Builder.ViewModel.Graphs
{
    public enum GraphMode
    {
        None,       // 0 — Нічого (показує прив'язані знаки)
        CreateEdge, // 1 — Створення ребер
        Search,     // 2 — Дистанція (Дейкстра)
        MaxFlow     // 3 — Потік (Едмондс–Карп)
    }

    public partial class GraphViewModel : ObservableObject
    {
        private readonly Dictionary<string, Sign> _attachedSigns = new();
        private readonly Stack<(List<Model.Graph.Node> Nodes, List<EdgeDTO> Edges)> _undoStack = new();
        readonly IGraphRepository _service;
        private readonly IMapper _mapper;
        private readonly IAttachDialog _dialogService;
        private readonly IImageRepository _imageService;
        int _nodeCounter = 0;

        [ObservableProperty]
        private Microsoft.Msagl.Drawing.Graph graphContainer = new("Graph");

        [ObservableProperty]
        private GraphDTO? graph;

        [ObservableProperty]
        private EdgeDTO? selectedEdge;

        [ObservableProperty]
        private string selectedEdgeWeight = "";

        [ObservableProperty]
        private Model.Graph.Node? startNode;

        [ObservableProperty]
        private Model.Graph.Node? endNode;

        [ObservableProperty]
        private Microsoft.Msagl.Drawing.Node? selectedNode;

        [ObservableProperty]
        private string status = "Граф порожній";

        [ObservableProperty]
        private string edgeWeight = "1";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsCreateEdgeMode))]
        [NotifyPropertyChangedFor(nameof(IsNoneMode))]
        [NotifyPropertyChangedFor(nameof(WeightLabel))]
        [NotifyPropertyChangedFor(nameof(WeightUnit))]
        [NotifyPropertyChangedFor(nameof(AlgorithmTitle))]
        [NotifyPropertyChangedFor(nameof(AlgorithmButtonText))]
        private GraphMode currentMode = GraphMode.None;

        public bool IsCreateEdgeMode => CurrentMode == GraphMode.CreateEdge;
        public bool IsNoneMode => CurrentMode == GraphMode.None;

        public string WeightLabel => CurrentMode switch
        {
            GraphMode.Search => "Дистанція:",
            GraphMode.MaxFlow => "Потік:",
            _ => "Вага:"
        };

        public string WeightUnit => CurrentMode switch
        {
            GraphMode.Search => "м",
            GraphMode.MaxFlow => "потік",
            _ => ""
        };

        public string AlgorithmTitle => CurrentMode switch
        {
            GraphMode.Search => "АЛГОРИТМ ДЕЙКСТРИ",
            GraphMode.MaxFlow => "АЛГОРИТМ ЕДМОНДСА–КАРПА",
            _ => "АЛГОРИТМИ"
        };

        public string AlgorithmButtonText => CurrentMode switch
        {
            GraphMode.Search => "Знайти шлях (Дейкстра)",
            GraphMode.MaxFlow => "Макс. потік (Едмондс–Карп)",
            _ => "Оберіть режим (Дистанція / Потік)"
        };

        public GraphViewModel(
            IGraphRepository service,
            IMapper mapper,
            IAttachDialog attachDialog,
            IImageRepository imageService)
        {
            _service = service;
            _mapper = mapper;
            _dialogService = attachDialog;
            _imageService = imageService;
        }

        partial void OnCurrentModeChanged(GraphMode value)
        {
            RefreshGraph();

            Status = value switch
            {
                GraphMode.CreateEdge => "Режим: Створення ребер",
                GraphMode.Search => "Відображення: Дистанція (Дейкстра)",
                GraphMode.MaxFlow => "Відображення: Потік (Едмондс–Карп)",
                _ => "Відображення: Нічого"
            };
        }

        void RefreshGraph()
        {
            if (Graph == null) return;
            GraphContainer = GraphDrawingFactory.Create(Graph, CurrentMode);

            // Відновлюємо прив'язані знаки після перестворення MSAGL-вузлів
            foreach (var pair in _attachedSigns)
            {
                var msaglNode = GraphContainer.FindNode(pair.Key);
                if (msaglNode != null)
                    msaglNode.UserData = pair.Value;
            }
        }

        private void SaveUndoState()
        {
            if (Graph == null) return;

            var nodesCopy = Graph.Nodes.Select(n => new Model.Graph.Node
            {
                Id = n.Id,
                VertexId = n.VertexId,
                Label = n.Label,
                GraphId = n.GraphId
            }).ToList();

            var edgesCopy = Graph.Edges.Select(e => new EdgeDTO
            {
                Id = e.Id,
                Source = e.Source,
                Target = e.Target,
                Weight = e.Weight,
                GraphId = e.GraphId
            }).ToList();

            _undoStack.Push((nodesCopy, edgesCopy));
        }

        [RelayCommand]
        private void Undo()
        {
            if (Graph == null || _undoStack.Count == 0)
            {
                Status = "Немає дій для скасування";
                return;
            }

            var (nodes, edges) = _undoStack.Pop();

            Graph.Nodes.Clear();
            foreach (var n in nodes) Graph.Nodes.Add(n);

            Graph.Edges.Clear();
            foreach (var e in edges) Graph.Edges.Add(e);

            SelectedNode = null;
            SelectedEdge = null;
            RefreshGraph();
            Status = "Останню дію скасовано (Ctrl+Z)";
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
            _undoStack.Clear();
            Graph = _mapper.Map<GraphDTO>(loadedGraph);

            // Відновлюємо прив'язані знаки з БД за номером №... у Label
            using (var db = new ERN_Builder.Data.DBContextFactory().CreateDbContext(Array.Empty<string>()))
            {
                var allSigns = db.Signs.ToList();
                foreach (var node in Graph.Nodes)
                {
                    if (!string.IsNullOrEmpty(node.Label) && node.Label.Contains('№'))
                    {
                        var numStr = node.Label.Split('№').LastOrDefault()?.Trim();
                        if (int.TryParse(numStr, out int signNum))
                        {
                            var matchedSign = allSigns.FirstOrDefault(s => s.Number == signNum);
                            if (matchedSign != null)
                                _attachedSigns[node.VertexId] = matchedSign;
                        }

                        // Залишаємо чистий підпис вершини на екрані
                        node.Label = node.Label.Split('\n')[0].Trim();
                    }
                }
            }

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

            SaveUndoState();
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

            if (edgesToRemove.Count == 0) return;

            SaveUndoState();
            foreach (var edge in edgesToRemove)
                Graph.Edges.Remove(edge);

            RefreshGraph();
            Status = $"Ребро {sourceId} — {targetId} видалено";
        }

        [RelayCommand]
        private void ClearGraph()
        {
            if (Graph == null) return;

            SaveUndoState();
            Graph.Nodes.Clear();
            Graph.Edges.Clear();
            _attachedSigns.Clear();
            _nodeCounter = 0;
            SelectedNode = null;
            SelectedEdge = null;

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

            SaveUndoState();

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

            SaveUndoState();
            string removedId = SelectedNode.Id;
            RemoveNode(removedId);
            SelectedNode = null;
            Status = $"Вершину {removedId} видалено";
        }

        [RelayCommand]
        private void OpenTemplate()
        {
            if (Graph == null) return;

            SaveUndoState();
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
            if (SelectedNode == null || Graph == null)
                return;

            var nodeModel = Graph.Nodes.FirstOrDefault(n => n.VertexId == SelectedNode.Id);
            string label = nodeModel?.Label ?? SelectedNode.Id;
            string nodeKey = $"{Graph.Id}_{SelectedNode.Id}";

            var signs = new List<object>();

            if (nodeModel?.Signs != null)
                signs.AddRange(nodeModel.Signs);

            if (SelectedNode.UserData != null && !signs.Contains(SelectedNode.UserData))
                signs.Add(SelectedNode.UserData);

            var window = new ERN_Builder.View.IntersectionDetailWindow(nodeKey, label, signs, _imageService)
            {
                Owner = System.Windows.Application.Current.MainWindow
            };
            window.ShowDialog();
        }

        [RelayCommand]
        private async Task AttachSign()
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
                nodeModel.Label = (nodeModel.Label ?? nodeModel.VertexId).Split('\n')[0].Trim();
                RefreshGraph();

                var updatedNode = GraphContainer.FindNode(nodeModel.VertexId);
                if (updatedNode != null)
                {
                    updatedNode.UserData = selectedSign;
                    SelectedNode = updatedNode;
                }
            }

            Status = $"До вершини {SelectedNode?.Id} прив'язано знак \"{selectedSign.Name}\"";
            await SaveGraphAsync();
        }

        [RelayCommand]
        private async Task SaveGraphAsync()
        {
            if (Graph == null) return;

            try
            {
                var entity = new Model.Graph.Graph
                {
                    Id = Graph.Id,
                    Name = Graph.Name,
                    Nodes = Graph.Nodes.Select(n =>
                    {
                        string cleanLabel = (n.Label ?? n.VertexId).Split('\n')[0].Trim();
                        string labelToSave = _attachedSigns.TryGetValue(n.VertexId, out var sign)
                            ? $"{cleanLabel}\n№{sign.Number}"
                            : cleanLabel;

                        return new Model.Graph.Node
                        {
                            VertexId = n.VertexId,
                            Label = labelToSave,
                            GraphId = Graph.Id
                        };
                    }).ToList(),
                    Edges = Graph.Edges.Select(e => new Model.Graph.Edge
                    {
                        Source = e.Source,
                        Target = e.Target,
                        Distance = (int)Math.Round(e.Weight),
                        Capacity = (int)Math.Round(e.Weight),
                        GraphId = Graph.Id
                    }).ToList()
                };

                await _service.UpdateAsync(entity);
                Status = $"Граф збережено (вузлів: {entity.Nodes.Count}, ребер: {entity.Edges.Count})";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Помилка збереження графа");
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

            SelectedEdge = edge;
            SelectedEdgeWeight = edge.Weight.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Status = $"Обрано ребро: {sourceId} → {targetId}";
        }

        [RelayCommand]
        private void SaveSelectedEdgeWeight()
        {
            if (SelectedEdge == null) return;

            if (!double.TryParse(SelectedEdgeWeight.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double newWeight) || newWeight <= 0)
            {
                Status = "Введіть коректне значення (> 0)";
                return;
            }

            SaveUndoState();
            SelectedEdge.Weight = newWeight;
            RefreshGraph();
            Status = $"{WeightLabel} {SelectedEdge.Source} → {SelectedEdge.Target} змінено на {newWeight}";
        }

        [RelayCommand]
        private void RunAlgorithm()
        {
            if (Graph == null) return;

            if (CurrentMode != GraphMode.Search && CurrentMode != GraphMode.MaxFlow)
            {
                Status = "Оберіть режим: Дистанція (Дейкстра) або Потік (Едмондс–Карп)";
                return;
            }

            if (StartNode == null || EndNode == null)
            {
                Status = "Оберіть початкову та кінцеву вершини";
                return;
            }

            if (StartNode.VertexId == EndNode.VertexId)
            {
                Status = "Початкова і кінцева вершини мають бути різними";
                return;
            }

            try
            {
                // Скидаємо попереднє підсвічування
                RefreshGraph();

                var nodes = Graph.Nodes.ToList();
                var edges = Graph.Edges.Select(e => new Model.Graph.Edge
                {
                    Id = e.Id,
                    Source = e.Source,
                    Target = e.Target,
                    Distance = (int)Math.Round(e.Weight),
                    Capacity = (int)Math.Round(e.Weight),
                    GraphId = e.GraphId
                }).ToList();

                if (CurrentMode == GraphMode.Search)
                {
                    var result = DijkstraService.FindShortestPath(
                        nodes,
                        edges,
                        StartNode.VertexId,
                        EndNode.VertexId);

                    if (result.TotalWeight == null || result.Path == null || result.Path.Count == 0)
                    {
                        Status = $"Шлях від {StartNode.Label} до {EndNode.Label} не знайдено";
                        return;
                    }

                    // Підсвічуємо вершини знайденого шляху
                    foreach (var vertexId in result.Path)
                    {
                        var msaglNode = GraphContainer.FindNode(vertexId);
                        if (msaglNode != null)
                        {
                            msaglNode.Attr.FillColor = Color.LightGreen;
                            msaglNode.Attr.Color = Color.DarkGreen;
                        }
                    }

                    // Підсвічуємо ребра шляху
                    for (int i = 0; i < result.Path.Count - 1; i++)
                    {
                        var msaglEdge = GraphContainer.Edges.FirstOrDefault(e =>
                            e.Source == result.Path[i] && e.Target == result.Path[i + 1]);

                        if (msaglEdge != null)
                        {
                            msaglEdge.Attr.Color = Color.DarkGreen;
                            msaglEdge.Attr.LineWidth = 3;
                        }
                    }

                    // Форсуємо перемальовування MSAGL
                    var updated = GraphContainer;
                    GraphContainer = null!;
                    GraphContainer = updated;

                    Status = $"Найкоротший шлях: {result.TotalWeight} м ({string.Join(" → ", result.Path)})";
                }
                else if (CurrentMode == GraphMode.MaxFlow)
                {
                    double maxFlow = MaxFlowService.Calculate(
                        nodes,
                        edges,
                        StartNode.VertexId,
                        EndNode.VertexId);

                    Status = $"Максимальний потік ({StartNode.Label} → {EndNode.Label}): {maxFlow}";
                }
            }
            catch (Exception ex)
            {
                Status = $"Помилка: {ex.Message}";
            }
        }
    }
}