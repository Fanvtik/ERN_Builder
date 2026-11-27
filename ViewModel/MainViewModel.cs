using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Service;
using ERN_Builder.Service.Graph;
using ERN_Builder.View.Pages;
using ERN_Builder.View.Pages.Sign;

namespace ERN_Builder.VM
{
	public partial class MainViewModel : ObservableObject
	{
		private readonly INavigationService _navigationService;
		//temp
		readonly GraphService _graphService;
		public MainViewModel(INavigationService navigationService,GraphService graphService)
		{
			_navigationService = navigationService;
			_graphService = graphService;
		}

		[RelayCommand]
		private void SignsClick()
		{

			_navigationService.NavigateTo<SignPage>();
		}
		[RelayCommand]
		private async Task GraphClick()
		{
			//Заглушка
			var graphs = await _graphService.GetAllAsync();
			var graph = graphs.FirstOrDefault();
			_navigationService.NavigateTo<GraphPage>(graph.Id);
		}
		[RelayCommand]
		private void CategoriesClick()
		{
		
		
			_navigationService.NavigateTo<CategoryPage>();
		}
    }
}
