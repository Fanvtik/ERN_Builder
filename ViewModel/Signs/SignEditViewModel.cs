using AutoMapper;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Sign;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows;

namespace ERN_Builder.ViewModel.Signs
{
    public partial class SignEditViewModel : ObservableObject
    {
        readonly SignService _signService;
        readonly SignCategoryService _signCategoryService;
        readonly ImageService _imageService;
        readonly INavigationService _navigationService;
        readonly IMapper _mapper;

        [ObservableProperty]
        private SignEditDTO sign = new();

        [ObservableProperty]
        private ObservableCollection<SignCategory> categories = new();

        private bool IsEditMode { get; set; }
        public bool IsSaved { get; private set; }

        public SignEditViewModel(SignService signService,
                                SignCategoryService signCategoryService,
                                ImageService imageService,
                                INavigationService navigationService,
                                IMapper mapper)
        {
            _signService = signService;
            _signCategoryService = signCategoryService;
            _imageService = imageService;
            _navigationService = navigationService;
            _mapper = mapper;
        }

        public async Task InitAsync(int? id = null)
        {
            var cat = await _signCategoryService.GetAllAsync();
            Categories = new(cat);

            if (id != null)
            {
                IsEditMode = true;
                var entity = await _signService.GetByIdAsync(id.Value);
                if (entity == null)
                {
                    MessageBox.Show("Знак не знайдено");
                    return;
                }

                Sign = _mapper.Map<SignEditDTO>(entity);

                // Підставляємо лише номер самого знака (префікс категорії показує XAML)
                Sign.FullNumber = entity.Number.ToString();

                if (!string.IsNullOrEmpty(entity.ImagePath))
                {
                    Sign.SelectedImagePath = _imageService.GetImagePath(entity.ImagePath)!;
                }
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!Validate())
                return;

            try
            {
                var entity = _mapper.Map<Sign>(Sign);
                entity.Number = int.Parse(Sign.FullNumber.Trim());

                if (!string.IsNullOrEmpty(Sign.SelectedImagePath))
                {
                    entity.ImagePath = _imageService.SaveImage(Sign.SelectedImagePath, Sign.Id);
                }

                if (IsEditMode)
                    await _signService.UpdateAsync(entity);
                else
                    await _signService.AddAsync(entity);

                IsSaved = true;
                _navigationService.NavigateTo<SignPage>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private bool Validate()
        {
            Sign.NumberError = null;
            Sign.NameError = null;
            Sign.CategoryError = null;

            bool isValid = true;

            // Перевірка номера знака (ціле число більше 0, бо префікс категорії додається окремо)
            if (string.IsNullOrWhiteSpace(Sign.FullNumber))
            {
                Sign.NumberError = "Введіть номер знака";
                isValid = false;
            }
            else if (!int.TryParse(Sign.FullNumber.Trim(), out int parsedNumber) || parsedNumber <= 0)
            {
                Sign.NumberError = "Введіть ціле число більше 0 (наприклад: 3)";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Sign.Name))
            {
                Sign.NameError = "Назва знака обов'язкова";
                isValid = false;
            }
            else if (Sign.Name.Trim().Length > 100)
            {
                Sign.NameError = "Назва не може перевищувати 100 символів";
                isValid = false;
            }

            if (Sign.CategoryId <= 0)
            {
                Sign.CategoryError = "Оберіть категорію";
                isValid = false;
            }

            return isValid;
        }
		
        [RelayCommand]
		void SelectImage()
		{
			var dialog = new OpenFileDialog
			{
				Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
			};

			if (dialog.ShowDialog() == true)
			{
				Sign.SelectedImagePath = dialog.FileName;
			}
		}
	}
}