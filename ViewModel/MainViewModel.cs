using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using ERN_Builder.View.Pages.Graph;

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
			_navigationService.NavigateTo<GraphPage>();
		}
		[RelayCommand]
		private void CategoriesClick()
		{
            _navigationService.NavigateTo<CategoryPage>();
        }

        [RelayCommand]
        private void GraphClick()
        {
            _navigationService.NavigateTo<GraphPage>();
        }
    }
}
