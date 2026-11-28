using ERN_Builder.Interface.Dialog;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using ERN_Builder.View.Windows;
using System.Windows;


namespace ERN_Builder.Service.Dialog
{
	public class AttachDailogService:IAttachDialog
	{
		private readonly ISignRepository _repository;

		public AttachDailogService(ISignRepository repository)
		{
			_repository = repository;
		}

		public Task<Sign?> ShowAsync()
		{
			var window = new AttachWindow(_repository)
			{
				Owner = Application.Current?.MainWindow
			};

			var result = window.ShowDialog();

			return Task.FromResult(
				result == true ? window.SelectedSign : null);
		}
	}
}
