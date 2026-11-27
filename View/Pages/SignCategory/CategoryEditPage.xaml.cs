using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Model;
using ERN_Builder.Service;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class CategoryEditPage : Page, INotifyPropertyChanged
    {
        private readonly SignCategoryService _categoryService;
        private readonly INavigationService _navigationService;

        private string _number = "";
        private string _categoryName = "";
        private string _description = "";
        private string? _numberError;
        private string? _nameError;
        private string? _formError;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICommand SaveCommand { get; }

        public string Number
        {
            get => _number;
            set { _number = value; OnPropertyChanged(); }
        }

        public string CategoryName
        {
            get => _categoryName;
            set { _categoryName = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public string? NumberError
        {
            get => _numberError;
            set { _numberError = value; OnPropertyChanged(); }
        }

        public string? NameError
        {
            get => _nameError;
            set { _nameError = value; OnPropertyChanged(); }
        }

        public string? FormError
        {
            get => _formError;
            set { _formError = value; OnPropertyChanged(); }
        }

        public CategoryEditPage(
            SignCategoryService categoryService,
            INavigationService navigationService)
        {
            InitializeComponent();
            _categoryService = categoryService;
            _navigationService = navigationService;

            SaveCommand = new AsyncRelayCommand(SaveAsync);
            DataContext = this;
        }

        private async Task SaveAsync()
        {
            NumberError = null;
            NameError = null;
            FormError = null;

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Number))
            {
                NumberError = "Введіть номер категорії.";
                isValid = false;
            }
            else if (!int.TryParse(Number.Trim(), out int parsedNumber) || parsedNumber <= 0)
            {
                NumberError = "Номер має бути цілим числом більше 0.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                NameError = "Введіть назву категорії.";
                isValid = false;
            }
            else if (CategoryName.Trim().Length > 50)
            {
                NameError = "Скоротіть назву до 50 символів.";
                isValid = false;
            }

            if (!isValid)
            {
                FormError = "Виправте помилки та спробуйте ще раз.";
                return;
            }

            try
            {
                var category = new SignCategory
                {
                    Number = int.Parse(Number.Trim()),
                    Name = CategoryName.Trim()
                };

                await _categoryService.AddAsync(category);
                _navigationService.NavigateTo<CategoryPage>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження");
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}