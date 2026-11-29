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
        None,       // 0 — Нічого (показує прив'язані знаки/графи)
        CreateEdge, // 1 — Створення ребер
        Search,     // 2 — Дистанція (Дейкстра)
        MaxFlow     // 3 — Потік (Едмондс–Карп)
    }

    public partial class GraphViewModel : ObservableObject
    {
        private readonly Dictionary<string, object> _attachedItems = new();
        private readonly GraphMementoService _mementoService;
        readonly IGraphRepository _service;
        private readonly IMapper _mapper;
        private readonly IAttachDialog _dialogService;
        private readonly IImageRepository _imageService;
        int _nodeCounter = 0;

        [ObservableProperty]
        private Graph graphContainer = new("Graph");

        [ObservableProperty]
        private GraphDTO? graph;

        [ObservableProperty]
        private string graphName = "";

        [ObservableProperty]
        private EdgeDTO? selectedEdge;

        [ObservableProperty]
        private string selectedEdgeWeight = "";

        [ObservableProperty]
        private Model.Graph.Node? startNode;

        [ObservableProperty]
        private Model.Graph.Node? endNode;

        [ObservableProperty]
        private Node? selectedNode;

        [ObservableProperty]
        private bool hasAttachedItem;

        [ObservableProperty]
        private string attachedBadge = "";

        [ObservableProperty]
        private string attachedName = "";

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
            IImageRepository imageService,
            GraphMementoService mementoService)
        {
            _service = service;
            _mapper = mapper;
            _dialogService = attachDialog;
            _imageService = imageService;
            _mementoService = mementoService;
        }

        partial void OnSelectedNodeChanged(Node? value)
        {
            UpdateAttachedDisplay();
        }

        private void UpdateAttachedDisplay()
        {
            if (SelectedNode != null && _attachedItems.TryGetValue(SelectedNode.Id, out var item))
            {
                HasAttachedItem = true;
                if (item is Sign sign)
                {
                    AttachedBadge = $"№{sign.Number}";
                    AttachedName = sign.Name;
                }
                else if (item is Model.Graph.Graph g)
                {
                    AttachedBadge = $"Граф #{g.Id}";
                    AttachedName = g.Name;
                }
            }
            else
            {
                HasAttachedItem = false;
                AttachedBadge = "";
                AttachedName = "";
            }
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
            SaveNodePositions();
            GraphContainer = GraphDrawingFactory.Create(Graph, CurrentMode);

            // Відновлюємо прив'язані знаки/графи після перестворення MSAGL-вузлів
            foreach (var pair in _attachedItems)
            {
                var msaglNode = GraphContainer.FindNode(pair.Key);
                if (msaglNode != null)
                    msaglNode.UserData = pair.Value;
            }

            UpdateAttachedDisplay();
        }

        private void SaveUndoState()
        {
            if (Graph == null) return;
            _mementoService.Save(Graph);
        }

        [RelayCommand]
        private void Undo()
        {
            if (Graph == null || !_mementoService.CanUndo)
            {
                Status = "Немає дій для скасування";
                return;
            }

            var memento = _mementoService.Undo();
            if (memento == null) return;

            Graph.Name = memento.Name;
            GraphName = memento.Name;

            Graph.Nodes.Clear();
            foreach (var n in memento.Nodes) Graph.Nodes.Add(n);

            Graph.Edges.Clear();
            foreach (var e in memento.Edges) Graph.Edges.Add(e);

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

            _attachedItems.Clear();
            _mementoService.Clear();
            Graph = _mapper.Map<GraphDTO>(loadedGraph);
            GraphName = Graph.Name;

            // Відновлюємо прив'язані знаки (№...) та графи (Г#...) з БД
            using (var db = new ERN_Builder.Data.DBContextFactory().CreateDbContext(Array.Empty<string>()))
            {
                var allSigns = db.Signs.ToList();
                var allGraphs = db.Graphes.ToList();

                foreach (var node in Graph.Nodes)
                {
                    if (string.IsNullOrEmpty(node.Label))
                        continue;

                    if (node.Label.Contains('№'))
                    {
                        var numStr = node.Label.Split('№').LastOrDefault()?.Trim();
                        if (int.TryParse(numStr, out int signNum))
                        {
                            var matchedSign = allSigns.FirstOrDefault(s => s.Number == signNum);
                            if (matchedSign != null)
                                _attachedItems[node.VertexId] = matchedSign;
                        }
                        node.Label = node.Label.Split('\n')[0].Trim();
                    }
                    else if (node.Label.Contains("Г#"))
                    {
                        var idStr = node.Label.Split("Г#").LastOrDefault()?.Trim();
                        if (int.TryParse(idStr, out int graphId))
                        {
                            var matchedGraph = allGraphs.FirstOrDefault(g => g.Id == graphId);
                            if (matchedGraph != null)
                                _attachedItems[node.VertexId] = matchedGraph;
                        }
                        node.Label = node.Label.Split('\n')[0].Trim();
                    }
                }
            }

            _nodeCounter = Graph.Nodes.Count;
            SelectedNode = null;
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
            _attachedItems.Clear();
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
                GraphId = Graph.Id,
                PosX = 0,
                PosY = 0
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

            _attachedItems.Remove(id);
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
            _attachedItems.Clear();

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

            var window = new View.IntersectionDetailWindow(nodeKey, label, signs, _imageService)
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

            var selectedItem = await _dialogService.ShowAsync();
            if (selectedItem == null)
                return;

            var nodeModel = Graph.Nodes.FirstOrDefault(n => n.VertexId == SelectedNode.Id);
            if (nodeModel != null)
            {
                _attachedItems[nodeModel.VertexId] = selectedItem;
                nodeModel.Label = (nodeModel.Label ?? nodeModel.VertexId).Split('\n')[0].Trim();
                RefreshGraph();

                var updatedNode = GraphContainer.FindNode(nodeModel.VertexId);
                if (updatedNode != null)
                {
                    updatedNode.UserData = selectedItem;
                    SelectedNode = updatedNode;
                }

                UpdateAttachedDisplay();
            }

            Status = selectedItem switch
            {
                Sign s => $"До вершини {SelectedNode?.Id} прив'язано знак \"{s.Name}\"",
                Model.Graph.Graph g => $"До вершини {SelectedNode?.Id} прив'язано граф \"{g.Name}\"",
                _ => $"До вершини {SelectedNode?.Id} прив'язано об'єкт"
            };

            await SaveGraphAsync();
        }

        private void SaveNodePositions()
        {
            if (Graph == null)
                return;

            foreach (var modelNode in Graph.Nodes)
            {
                var drawingNode = GraphContainer.FindNode(modelNode.VertexId);

                if (drawingNode?.GeometryNode == null)
                    continue;

                modelNode.PosX = drawingNode.GeometryNode.Center.X;
                modelNode.PosY = drawingNode.GeometryNode.Center.Y;
            }
        }

        [RelayCommand]
        private async Task SaveGraphAsync()
        {
            if (Graph == null) return;

            if (string.IsNullOrWhiteSpace(GraphName))
            {
                Status = "Назва графа не може бути порожньою";
                return;
            }

            try
            {
                Graph.Name = GraphName.Trim();
                SaveNodePositions();

                var entity = new Model.Graph.Graph
                {
                    Id = Graph.Id,
                    Name = Graph.Name,
                    Nodes = Graph.Nodes.Select(n =>
                    {
                        string cleanLabel = (n.Label ?? n.VertexId).Split('\n')[0].Trim();
                        string labelToSave = cleanLabel;

                        if (_attachedItems.TryGetValue(n.VertexId, out var item))
                        {
                            if (item is Sign sign)
                                labelToSave = $"{cleanLabel}\n№{sign.Number}";
                            else if (item is Model.Graph.Graph g)
                                labelToSave = $"{cleanLabel}\nГ#{g.Id}";
                        }

                        return new Model.Graph.Node
                        {
                            VertexId = n.VertexId,
                            Label = labelToSave,
                            GraphId = Graph.Id,
                            PosX = n.PosX,
                            PosY = n.PosY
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