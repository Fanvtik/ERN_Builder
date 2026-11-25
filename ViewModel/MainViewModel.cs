using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using ERN_Builder.View.Pages.Graph;
using ERN_Builder.View.Pages.Sign;

namespace ERN_Builder.VM
{
	public partial class MainViewModel : ObservableObject
	{
		private readonly INavigationService _navigationService;
		public MainViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;
		}

		[RelayCommand]
		private void SignsClick()
		{

			_navigationService.NavigateTo<SignPage>();
		}
		[RelayCommand]
		private void GraphClick()
		{
			_navigationService.NavigateTo<View.Pages.Graph.GraphPage>();
		}
		[RelayCommand]
		private void CategoriesClick()
		{
            _navigationService.NavigateTo<CategoryPage>();
        }
    }
}
