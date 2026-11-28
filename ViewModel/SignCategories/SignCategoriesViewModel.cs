using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using ERN_Builder.View.Pages.Sign;
using System.Collections.ObjectModel;
using System.Windows;

namespace ERN_Builder.ViewModel.SignCategories
{
    public partial class SignCategoriesViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;
        private readonly ISignCategoryRepository _signCategoryService;

        [ObservableProperty]
        private ObservableCollection<SignCategory> categories = new();

        // Вибрана категорія в таблиці
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteCategoryCommand))]
        private SignCategory? selected;

        public SignCategoriesViewModel(ISignCategoryRepository service, INavigationService navigationService)
        {
            _signCategoryService = service;
            _navigationService = navigationService;
        }

        private bool HasSelected() => Selected is not null;

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var items = await _signCategoryService.GetAllAsync();
                Categories = new ObservableCollection<SignCategory>(items);
                Selected = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка завантаження");
            }
        }

        [RelayCommand]
        private void GoToAdd()
        {
            _navigationService.NavigateTo<CategoryEditPage>();
        }

        // Команда видалення вибраної категорії
        [RelayCommand(CanExecute = nameof(HasSelected))]
        private async Task DeleteCategoryAsync()
        {
            if (Selected is null)
                return;

            var result = MessageBox.Show(
                $"Видалити категорію «{Selected.Name}»?",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                await _signCategoryService.DeleteAsync(Selected.Id);
                Categories.Remove(Selected);
                Selected = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка видалення");
            }
        }
    }
}
