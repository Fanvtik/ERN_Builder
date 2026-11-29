using ERN_Builder.Interface.Repository;
using ERN_Builder.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ERN_Builder.View
{
    public class IntersectionSignItem
    {
        public string Number { get; set; } = "";
        public string Name { get; set; } = "";
        public string? ImagePath { get; set; }
        public ImageSource? ImageSource { get; set; }
    }

    public class PlacedSignState
    {
        public string Number { get; set; } = "";
        public string Name { get; set; } = "";
        public string? ImagePath { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class IntersectionState
    {
        public int TypeIndex { get; set; }
        public bool HasTrafficLight { get; set; }
        public List<PlacedSignState> PlacedSigns { get; set; } = new();
    }

    public partial class IntersectionDetailWindow : Window
    {
        private readonly string _nodeKey;
        private readonly IImageRepository? _imageService;
        private readonly List<UIElement> _placedSigns = new();
        private UIElement? _draggedElement;
        private Point _dragOffset;
        private int _spawnIndex;

        private static readonly string StateFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "intersections_state.json");

        public IntersectionDetailWindow(
            string nodeKey,
            string nodeLabel,
            IEnumerable<object> rawSigns,
            IImageRepository? imageService = null)
        {
            InitializeComponent();

            _nodeKey = nodeKey;
            _imageService = imageService;
            NodeTitleText.Text = $"Перехрестя: {nodeLabel.Replace("\r", "").Replace("\n", " ")}";

            var items = new List<IntersectionSignItem>();
            foreach (var s in rawSigns)
            {
                if (s == null) continue;
                var item = ExtractSignItem(s, imageService);
                if (item != null)
                    items.Add(item);
            }

            SignsListBox.ItemsSource = items;

            LoadState();
            Closing += (_, _) => SaveState();
        }

        private static IntersectionSignItem? ExtractSignItem(object obj, IImageRepository? imageService)
        {
            var type = obj.GetType();
            var numProp = type.GetProperty("Number");
            var nameProp = type.GetProperty("Name");
            var imgProp = type.GetProperty("ImagePath") ?? type.GetProperty("imagePath");

            if (numProp == null && nameProp == null)
                return null;

            string? rawPath = imgProp?.GetValue(obj)?.ToString();
            string? fullPath = !string.IsNullOrWhiteSpace(rawPath) && imageService != null
                ? imageService.GetImagePath(rawPath)
                : rawPath;

            return new IntersectionSignItem
            {
                Number = numProp?.GetValue(obj)?.ToString() ?? "?",
                Name = nameProp?.GetValue(obj)?.ToString() ?? "Знак",
                ImagePath = fullPath,
                ImageSource = LoadImage(fullPath)
            };
        }

        private static ImageSource? LoadImage(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string trimmed = path.Trim();

            if (File.Exists(trimmed))
                return TryLoadUri(new Uri(Path.GetFullPath(trimmed), UriKind.Absolute));

            string relPath = trimmed.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            string fileName = Path.GetFileName(relPath);
            string? dir = AppDomain.CurrentDomain.BaseDirectory;

            for (int i = 0; i < 4 && dir != null; i++)
            {
                string direct = Path.Combine(dir, relPath);
                if (File.Exists(direct))
                    return TryLoadUri(new Uri(direct, UriKind.Absolute));

                if (!string.IsNullOrEmpty(fileName))
                {
                    try
                    {
                        var found = Directory.EnumerateFiles(dir, fileName, SearchOption.AllDirectories)
                            .FirstOrDefault(f => !f.Contains("\\obj\\") && !f.Contains("\\.git\\"));

                        if (found != null)
                            return TryLoadUri(new Uri(found, UriKind.Absolute));
                    }
                    catch { }
                }

                dir = Directory.GetParent(dir)?.FullName;
            }

            string packRel = trimmed.TrimStart('/', '\\').Replace('\\', '/');
            return TryLoadUri(new Uri($"pack://application:,,,/ERN_Builder;component/{packRel}", UriKind.Absolute))
                ?? TryLoadUri(new Uri($"pack://application:,,,/{packRel}", UriKind.Absolute));
        }

        private static ImageSource? TryLoadUri(Uri uri)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = uri;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        private void LoadState()
        {
            if (!File.Exists(StateFilePath)) return;

            try
            {
                var json = File.ReadAllText(StateFilePath);
                var dict = JsonSerializer.Deserialize<Dictionary<string, IntersectionState>>(json);
                if (dict == null || !dict.TryGetValue(_nodeKey, out var state)) return;

                TypeComboBox.SelectedIndex = state.TypeIndex;
                TrafficLightCheck.IsChecked = state.HasTrafficLight;
                UpdateLightsVisibility();

                foreach (var saved in state.PlacedSigns)
                {
                    var signItem = new IntersectionSignItem
                    {
                        Number = saved.Number,
                        Name = saved.Name,
                        ImagePath = saved.ImagePath,
                        ImageSource = LoadImage(saved.ImagePath)
                    };
                    AddSignToCanvas(signItem, saved.X, saved.Y);
                }
            }
            catch { }
        }

        private void SaveState()
        {
            try
            {
                Dictionary<string, IntersectionState> dict = new();
                if (File.Exists(StateFilePath))
                {
                    var existing = File.ReadAllText(StateFilePath);
                    dict = JsonSerializer.Deserialize<Dictionary<string, IntersectionState>>(existing) ?? new();
                }

                var state = new IntersectionState
                {
                    TypeIndex = TypeComboBox.SelectedIndex,
                    HasTrafficLight = TrafficLightCheck.IsChecked == true,
                    PlacedSigns = new List<PlacedSignState>()
                };

                foreach (var el in _placedSigns)
                {
                    if (el is FrameworkElement fe && fe.Tag is IntersectionSignItem item)
                    {
                        state.PlacedSigns.Add(new PlacedSignState
                        {
                            Number = item.Number,
                            Name = item.Name,
                            ImagePath = item.ImagePath,
                            X = Canvas.GetLeft(fe),
                            Y = Canvas.GetTop(fe)
                        });
                    }
                }

                dict[_nodeKey] = state;
                File.WriteAllText(
                    StateFilePath,
                    JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }

        private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TopRoad == null || TopLine == null || TopZebra == null) return;

            bool isT = TypeComboBox.SelectedIndex == 1;
            var vis = isT ? Visibility.Collapsed : Visibility.Visible;
            TopRoad.Visibility = vis;
            TopLine.Visibility = vis;
            TopZebra.Visibility = vis;

            UpdateLightsVisibility();
        }

        private void TrafficLightCheck_Changed(object sender, RoutedEventArgs e)
        {
            UpdateLightsVisibility();
        }

        private void UpdateLightsVisibility()
        {
            if (Light1 == null || TrafficLightCheck == null || TypeComboBox == null) return;

            bool showLights = TrafficLightCheck.IsChecked == true;
            bool isT = TypeComboBox.SelectedIndex == 1;

            Light1.Visibility = (showLights && !isT) ? Visibility.Visible : Visibility.Collapsed;
            Light2.Visibility = (showLights && !isT) ? Visibility.Visible : Visibility.Collapsed;

            Light3.Visibility = showLights ? Visibility.Visible : Visibility.Collapsed;
            Light4.Visibility = showLights ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SignsListBox_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (SignsListBox.SelectedItem is not IntersectionSignItem sign)
                return;

            AddSignToCanvas(sign);
            SignsListBox.SelectedItem = null;
        }

        private void AddSignToCanvas(IntersectionSignItem sign, double? x = null, double? y = null)
        {
            var border = new Border
            {
                Width = 44,
                Height = 44,
                Tag = sign,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(6),
                Cursor = Cursors.Hand,
                ToolTip = $"{sign.Number} — {sign.Name}\n(ЛКМ — перетягнути, ПКМ — видалити)"
            };

            border.Child = sign.ImageSource != null
                ? new Image { Source = sign.ImageSource, Margin = new Thickness(3), Stretch = Stretch.Uniform }
                : CreateBadge(sign.Number);

            double posX, posY;
            if (x.HasValue && y.HasValue)
            {
                posX = x.Value;
                posY = y.Value;
            }
            else
            {
                var spawnPoints = new[]
                {
                    new Point(145, 125),
                    new Point(350, 125),
                    new Point(145, 325),
                    new Point(350, 325)
                };
                var pt = spawnPoints[_spawnIndex % spawnPoints.Length];
                _spawnIndex++;
                posX = pt.X;
                posY = pt.Y;
            }

            Canvas.SetLeft(border, posX);
            Canvas.SetTop(border, posY);

            border.MouseLeftButtonDown += Sign_MouseLeftButtonDown;
            border.MouseMove += Sign_MouseMove;
            border.MouseLeftButtonUp += Sign_MouseLeftButtonUp;
            border.MouseRightButtonDown += Sign_MouseRightButtonDown;

            IntersectionCanvas.Children.Add(border);
            _placedSigns.Add(border);
        }

        private static UIElement CreateBadge(string number) => new TextBlock
        {
            Text = number,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.Bold,
            FontSize = 13,
            Foreground = new SolidColorBrush(Color.FromRgb(29, 78, 216))
        };

        private void Sign_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _draggedElement = sender as UIElement;
            if (_draggedElement == null) return;

            _dragOffset = e.GetPosition(_draggedElement);
            _draggedElement.CaptureMouse();
            e.Handled = true;
        }

        private void Sign_MouseMove(object sender, MouseEventArgs e)
        {
            if (_draggedElement == null) return;

            var pos = e.GetPosition(IntersectionCanvas);
            double x = Math.Clamp(pos.X - _dragOffset.X, 0, IntersectionCanvas.Width - 44);
            double y = Math.Clamp(pos.Y - _dragOffset.Y, 0, IntersectionCanvas.Height - 44);

            Canvas.SetLeft(_draggedElement, x);
            Canvas.SetTop(_draggedElement, y);
        }

        private void Sign_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_draggedElement == null) return;

            _draggedElement.ReleaseMouseCapture();
            _draggedElement = null;
        }

        private void Sign_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is UIElement el)
            {
                IntersectionCanvas.Children.Remove(el);
                _placedSigns.Remove(el);
                e.Handled = true;
            }
        }

        private void ClearSigns_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in _placedSigns)
                IntersectionCanvas.Children.Remove(item);
            _placedSigns.Clear();
            _spawnIndex = 0;
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}