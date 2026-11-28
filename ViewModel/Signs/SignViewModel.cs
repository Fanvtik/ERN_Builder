using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using ERN_Builder.View.Pages.Sign;
using System.Collections.ObjectModel;
using System.Windows;

namespace ERN_Builder.ViewModel
{
    public partial class SignViewModel : ObservableObject
	{
		private readonly ISignRepository _service;
		private readonly INavigationService _navigationService;

		[ObservableProperty]
		private ObservableCollection<Sign> signs = new();
		[ObservableProperty]
		private Sign selected;

		public SignViewModel(ISignRepository service, INavigationService navigationService)
		{
			_service = service;
			_navigationService = navigationService;
		}
		[RelayCommand]
		private void GoToAdd()
		{
			_navigationService.NavigateTo<SignEditPage>();
		}
		[RelayCommand]
		void GoToEdit()
		{
			if (Selected is null)
				return;

			_navigationService.NavigateTo<SignEditPage>(Selected.Id);
		}
		[RelayCommand]
		private async Task LoadAsync()
		{
			try
			{
				var items = await _service.GetAllAsync();
				Signs = new(items);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка загрузки");
			}
		}
		[RelayCommand]
		private async Task DeleteSignAsync()
		{
            if (Selected is null)
                return;

            var result = MessageBox.Show(
                "Видалити вибраний знак?",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                await _service.DeleteAsync(Selected.Id);
                Signs.Remove(Selected);
                Selected = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка видалення");
            }
        }
		
	}
}
