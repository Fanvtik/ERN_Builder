using ERN_Builder.Interface.Navigation;
using ERN_Builder.Service;
using ERN_Builder.ViewModel.Graphs;
using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Graph
{
    public partial class GraphListPage : Page, INavigationAware
    {
        private readonly GraphListViewModel _vm;

        public GraphListPage(GraphListViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = _vm;
        }

        public async Task OnNavigateToAsync(object? param = null)
        {
            await _vm.LoadAsync();
        }
    }
}
