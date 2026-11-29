using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using ERN_Builder.ViewModel.Graphs;
using System.Windows;

namespace ERN_Builder.View.Windows
{
	public partial class AttachWindow : Window
	{
		private readonly AttachViewModel _viewModel;

		public AttachWindow(AttachViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = viewModel;

			viewModel.CloseAction = Close;

			Loaded += async (_, _) =>
				await viewModel.LoadAsync();
		}
	}
}