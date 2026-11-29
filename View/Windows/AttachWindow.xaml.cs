using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using System.Windows;

namespace ERN_Builder.View.Windows
{
    public partial class AttachWindow : Window
    {
        private readonly ISignRepository _signRepository;
        private readonly IGraphRepository _graphRepository;

        public object? SelectedItem { get; private set; }
        public Sign? SelectedSign => SelectedItem as Sign;
        public Model.Graph.Graph? SelectedGraph => SelectedItem as Model.Graph.Graph;

        public AttachWindow(
            ISignRepository signRepository,
            IGraphRepository graphRepository)
        {
            InitializeComponent();
            _signRepository = signRepository;
            _graphRepository = graphRepository;

            Loaded += AttachWindow_Loaded;
        }

        private async void AttachWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                SignsList.ItemsSource = await _signRepository.GetAllAsync();
                GraphsList.ItemsSource = await _graphRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка завантаження даних",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Close();
            }
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (AttachTabs.SelectedIndex == 0)
            {
                if (SignsList.SelectedItem is not Sign sign)
                {
                    MessageBox.Show("Оберіть дорожній знак");
                    return;
                }
                SelectedItem = sign;
            }
            else
            {
                if (GraphsList.SelectedItem is not Model.Graph.Graph graph)
                {
                    MessageBox.Show("Оберіть граф");
                    return;
                }
                SelectedItem = graph;
            }

            DialogResult = true;
        }
    }
}