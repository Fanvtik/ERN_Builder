using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Service.Graph;
using ERN_Builder.View.Pages.Sign;
using System.Collections.ObjectModel;
using System.Windows;

namespace ERN_Builder.ViewModel.Graphs
{
    public partial class GraphListViewModel : ObservableObject
    {
        private readonly IGraphRepository _graphService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private ObservableCollection<Model.Graph.Graph> graphs = new();

        [ObservableProperty]
        private Model.Graph.Graph? selectedGraph;

        public GraphListViewModel(
            IGraphRepository graphService,
            INavigationService navigationService)
        {
            _graphService = graphService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            try
            {
                var items = await _graphService.GetAllAsync();
                Graphs = new ObservableCollection<Model.Graph.Graph>(items);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка завантаження графів");
            }
        }

        [RelayCommand]
        private async Task CreateGraphAsync()
        {
            try
            {
                var newGraph = new Model.Graph.Graph
                {
                    Name = $"Мережа {Graphs.Count + 1}"
                };

                await _graphService.AddAsync(newGraph);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка створення графа");
            }
        }

        [RelayCommand]
        private void OpenGraph(Model.Graph.Graph? graph)
        {
            var target = graph ?? SelectedGraph;
            if (target is null) return;

            _navigationService.NavigateTo<GraphPage>(target.Id);
        }

        [RelayCommand]
        private async Task DeleteGraphAsync()
        {
            if (SelectedGraph is null) return;

            var result = MessageBox.Show(
                $"Видалити мережу «{SelectedGraph.Name}»?",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _graphService.DeleteAsync(SelectedGraph.Id);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка видалення");
            }
        }
    }
}