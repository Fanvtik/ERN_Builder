using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Sign;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using ERN_Builder.View.Pages.Sign;
using System.Windows;

namespace ERN_Builder.ViewModel.SignCategories
{
    public partial class CategoryEditViewModel : ObservableObject
    {
        private readonly ISignCategoryRepository _categoryService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private CategoryEditDTO category = new();

        public CategoryEditViewModel(
            ISignCategoryRepository categoryService,
            INavigationService navigationService)
        {
            _categoryService = categoryService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            Category.NumberError = null;
            Category.NameError = null;
            Category.FormError = null;

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Category.Number))
            {
                Category.NumberError = "Введіть номер категорії.";
                isValid = false;
            }
            else if (!int.TryParse(Category.Number.Trim(), out int parsedNumber) || parsedNumber <= 0)
            {
                Category.NumberError = "Номер має бути цілим числом більше 0.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Category.Name))
            {
                Category.NameError = "Введіть назву категорії.";
                isValid = false;
            }
            else if (Category.Name.Trim().Length > 50)
            {
                Category.NameError = "Скоротіть назву до 50 символів.";
                isValid = false;
            }

            if (!isValid)
            {
                Category.FormError = "Виправте помилки та спробуйте ще раз.";
                return;
            }

            try
            {
                var entity = new SignCategory
                {
                    Number = int.Parse(Category.Number.Trim()),
                    Name = Category.Name.Trim()
                };

                await _categoryService.AddAsync(entity);
                _navigationService.NavigateTo<CategoryPage>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження");
            }
        }
    }
}
