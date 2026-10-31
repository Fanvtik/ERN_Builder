using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;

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
		private void CategoriesClick()
		{

		}
	}
}
