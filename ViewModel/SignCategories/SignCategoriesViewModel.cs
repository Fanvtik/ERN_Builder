using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service;
using ERN_Builder.View.Pages.Sign;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ERN_Builder.ViewModel.SignCategories
{
    public partial class SignCategoriesViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;
        // поле
        private readonly SignCategoryService _signCategoryService;

        [ObservableProperty]
        private ObservableCollection<SignCategory> categories = new();

        // через DI
        public SignCategoriesViewModel(SignCategoryService service, INavigationService navigationService)
        {
            _signCategoryService = service;
            _navigationService = navigationService;
        }


        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var items = await _signCategoryService.GetAllAsync();
                Categories = new(items);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки");
            }
        }

        [RelayCommand]
        private async Task GoToAdd()
        {
            _navigationService.NavigateTo<CategoryEditPage>();
            
        }
    }
}
