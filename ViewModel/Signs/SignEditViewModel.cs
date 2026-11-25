using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Model;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using ERN_Builder.ViewModel.SignCategories;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
namespace ERN_Builder.ViewModel.Signs
{
	public partial class SignEditViewModel : ObservableObject
	{
		private readonly SignService _signService;
		//private readonly SignCategoryViewModel _signCategoryService;
		private readonly INavigationService _navigationService;

		private Model.Sign? _originalSign;

		public bool IsEditMode => _originalSign != null;

		[ObservableProperty]
		private string name = "";

		[ObservableProperty]
		private string description = "";

		[ObservableProperty]
		private int number;

		[ObservableProperty]
		private SignCategory? signCategory;

		[ObservableProperty]
		private ObservableCollection<SignCategory> categories = new();

		public bool IsSaved { get; private set; }
		public SignEditViewModel(SignService signService, SignCategoriesViewModel signCategoryService, INavigationService navigationService)
		{
			_signService = signService;
			
			_navigationService = navigationService;
		}
		public async Task InitAsync()
		{
			//var cat = await _signCategoryService.GetAllAsync();
			//Categories = new ObservableCollection<SignCategory>(cat);

			if (_originalSign != null)
			{
				Name = _originalSign.Name;
				Description = _originalSign.Description;
				Number = _originalSign.Number;

				SignCategory = Categories.FirstOrDefault(
						c => c.Id == _originalSign.CategoryId);
			}
		}
		[RelayCommand]
		async Task SaveAsync()
		{
			if (string.IsNullOrWhiteSpace(Name) || SignCategory == null)
			{
				return;
			}

			var sign = new Model.Sign
			{
				Name = Name,
				Description = Description,
				Number = Number,
				CategoryId = SignCategory.Id,
			};
			try
			{ 
			if (IsEditMode)
				await _signService.UpdateAsync(sign);
			else
				await _signService.AddAsync(sign);

			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			IsSaved = true;
			_navigationService.NavigateTo<SignPage>();
		}
	}
}

