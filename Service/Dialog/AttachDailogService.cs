using ERN_Builder.Interface.Dialog;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using ERN_Builder.View.Windows;
using ERN_Builder.ViewModel.Graphs;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;


namespace ERN_Builder.Service.Dialog
{
	public class AttachDailogService : IAttachDialog
	{
		private readonly IServiceProvider _serviceProvider;

		public AttachDailogService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public Task<bool> ShowAsync(Model.Graph.Node node)
		{
			var viewModel = ActivatorUtilities.CreateInstance<AttachViewModel>(
				_serviceProvider, node);

			var window = new AttachWindow(viewModel)
			{
				Owner = Application.Current?.MainWindow
			};

			return Task.FromResult(window.ShowDialog() == true);
		}
	}
}
