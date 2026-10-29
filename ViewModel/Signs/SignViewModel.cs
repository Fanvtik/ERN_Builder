using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Model;
using ERN_Builder.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ERN_Builder.ViewModel
{
	public partial class SignViewModel : ObservableObject
	{
		private readonly SignService _service;
		[ObservableProperty]
		private ObservableCollection<Sign> signs = new();
		[ObservableProperty]
		private Sign selected;

		public SignViewModel(SignService service)
		{
			_service = service;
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
				"Удалить выбранный знак?",
				"Подтверждение",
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
				MessageBox.Show(ex.Message, "Ошибка удаления");
			}
		}

	}
}
