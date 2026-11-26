using AutoMapper;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.DTO.Sign;
using ERN_Builder.Model;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using ERN_Builder.ViewModel.SignCategories;
using System.Collections.ObjectModel;
using System.Windows;
namespace ERN_Builder.ViewModel.Signs
{
	public partial class SignEditViewModel : ObservableObject
	{
		private readonly SignService _signService;
		private readonly SignCategoryService _signCategoryService;
		private readonly INavigationService _navigationService;
		private readonly IMapper _mapper;
		private int? orginalId;

		[ObservableProperty]
		private SignEditDTO sign = new();

		[ObservableProperty]
		private SignCategory? signCategory;

        [ObservableProperty]
        private string? numberError;

        [ObservableProperty]
        private string? nameError;

        [ObservableProperty]
        private string? categoryError;

        [ObservableProperty]
        private string? numberError;

        [ObservableProperty]
        private string? nameError;

        [ObservableProperty]
        private string? categoryError;

        [ObservableProperty]
		private ObservableCollection<SignCategory> categories = new();
		private bool IsEditMode { get; set; }
		public bool IsSaved { get; private set; }

		public SignEditViewModel(SignService signService, SignCategoryService signCategoryService, INavigationService navigationService,IMapper mapper)
		{
			_signService = signService;
			_signCategoryService = signCategoryService;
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
				Sign = _mapper.Map<SignEditDTO>(await _signService.GetByIdAsync(id.Value));
				if (Sign == null)
				{
					MessageBox.Show("Знак не знайдено");
					return;
				}
				
			}
		}

		[RelayCommand]
		async Task SaveAsync()
		{
            if (!Validate())
                return;

            if (string.IsNullOrWhiteSpace(Name) || SignCategory == null)
			{
				var entity = _mapper.Map<Sign>(Sign);

				if (IsEditMode)
					await _signService.UpdateAsync(entity);
				else
					await _signService.AddAsync(entity);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			IsSaved = true;
			_navigationService.NavigateTo<SignPage>();
		}

        private bool Validate()
        {
            // Скидаємо попередні помилки
            NumberError = null;
            NameError = null;
            CategoryError = null;

            bool isValid = true;

            // Перевірка номера знака (має бути більше 0)
            if (Number <= 0)
            {
                NumberError = "Введіть коректний номер знака (число більше 0)";
                isValid = false;
            }

            // Перевірка назви знака
            if (string.IsNullOrWhiteSpace(Name))
            {
                NameError = "Назва знака обов'язкова";
                isValid = false;
            }
            else if (Name.Trim().Length > 100)
            {
                NameError = "Назва не може перевищувати 100 символів";
                isValid = false;
            }

            // Перевірка категорії (підстав точну назву своєї властивості, наприклад SelectedCategory або SignCategory)
            if (SignCategory == null)
            {
                CategoryError = "Оберіть категорію";
                isValid = false;
            }

            return isValid;
        }
    }
}

