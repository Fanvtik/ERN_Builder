using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using System.Windows;

namespace ERN_Builder.View.Windows
{
	public partial class AttachWindow : Window
	{
		private readonly ISignRepository _repository;

		public Sign? SelectedSign { get; private set; }

		public AttachWindow(ISignRepository repository)
		{
			InitializeComponent();
			_repository = repository;

			Loaded += SignSelectionWindow_Loaded;
		}

		private async void SignSelectionWindow_Loaded(
			object sender, RoutedEventArgs e)
		{
			try
			{
				SignsList.ItemsSource = await _repository.GetAllAsync();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Ошибка загрузки знаков",
					MessageBoxButton.OK,
					MessageBoxImage.Error);

				Close();
			}
		}

		private void Select_Click(object sender, RoutedEventArgs e)
		{
			if (SignsList.SelectedItem is not Sign sign)
			{
				MessageBox.Show("Выберите знак");
				return;
			}

			SelectedSign = sign;
			DialogResult = true;
		}
	}
}