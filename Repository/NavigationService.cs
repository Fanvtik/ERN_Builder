using ERN_Builder.Interface.Navigation;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace ERN_Builder.Service
{
    public class NavigationService : INavigationService
	{
		private readonly IServiceProvider _serviceProvider;
		private Frame? _frame;
		public NavigationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}
		public void SetFrame(Frame frame)
		{
			_frame = frame;
		}
		public void NavigateTo<T>(object? param = null) where T : Page
		{
			if (_frame == null) throw new InvalidOperationException("A frame is uninitialized");
			var page = _serviceProvider.GetRequiredService<T>();
				_frame.Navigate(page);
			if (page is INavigationAware nv)
			{
				page.Loaded += async (_, _) =>
				{
					await RunNavigationAsync(nv, param);
				};
			}
		}

        private static async Task RunNavigationAsync(INavigationAware nv, object? param)
        {
            try
            {
                await nv.OnNavigateToAsync(param);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString(), "Помилка переходу");
            }
        }
    }
}
