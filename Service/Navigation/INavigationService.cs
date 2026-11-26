using System.Windows.Controls;

namespace ERN_Builder.Service
{
	public interface INavigationService
	{
		void SetFrame(Frame frame);
		void NavigateTo<T>(object? param=null) where T : Page;
	}
}