using AutoMapper;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Sign;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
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
		int? orginalId;

        // DTO поточного знака, прив'язане до полів форми
        [ObservableProperty]
        private SignEditDTO sign = new();

        // Повідомлення про помилки валідації для відображення під полями в XAML
        [ObservableProperty]
        private string? numberError;

        [ObservableProperty]
        private string? nameError;

        [ObservableProperty]
        private string? categoryError;

        // Список категорій для ComboBox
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
				if (string.IsNullOrEmpty(entity.ImagePath))
					return;
				Sign.SelectedImagePath = _imageService.GetImagePath(entity.ImagePath)!;
                 // Вручну формуємо FullNumber для відображення у формі (наприклад: "2.3")
                Sign.FullNumber = $"{entity.CategoryId}.{entity.Number}";
			}
		}

        // Збереження нового або відредагованого знака
        [RelayCommand]
        private async Task SaveAsync()
        {
            // Якщо валідація не пройдена — зупиняємо збереження
            if (!Validate())
                return;

            try
            {
                var entity = _mapper.Map<Sign>(Sign);

                // Вручну дістаємо ціле число Number із рядка FullNumber (наприклад, із "2.3" -> 3)
                var parts = Sign.FullNumber.Trim().Split('.');
                if (parts.Length >= 2 && int.TryParse(parts[1], out int parsedNumber))
                {
                    entity.Number = parsedNumber;
                }
                entity.ImagePath=_imageService.SaveImage(Sign.SelectedImagePath,Sign.Id);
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

        // Перевірка коректності заповнення всіх полів форми
        private bool Validate()
        {
            // Скидаємо попередні помилки
            NumberError = null;
            NameError = null;
            CategoryError = null;

            bool isValid = true;

            // Перевірка номера знака (формат: цифри через крапку, наприклад 1.1 або 5.35.1)
            if (string.IsNullOrWhiteSpace(Sign.FullNumber))
            {
                NumberError = "Введіть номер знака";
                isValid = false;
            }
            else if (!Regex.IsMatch(Sign.FullNumber.Trim(), @"^\d+(\.\d+)+$"))
            {
                NumberError = "Некоректний формат. Приклад: 1.1 або 5.35.1";
                isValid = false;
            }

            // Перевірка назви знака
            if (string.IsNullOrWhiteSpace(Sign.Name))
            {
                NameError = "Назва знака обов'язкова";
                isValid = false;
            }
            else if (Sign.Name.Trim().Length > 100)
            {
                NameError = "Назва не може перевищувати 100 символів";
                isValid = false;
            }

            // Перевірка вибору категорії
            if (Sign.CategoryId <= 0)
            {
                CategoryError = "Оберіть категорію";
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