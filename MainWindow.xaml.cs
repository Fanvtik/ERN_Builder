using ERN_Builder.Interface.Navigation;
using ERN_Builder.VM;
using System.Windows;

namespace ERN_Builder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
	{

		public MainWindow(MainViewModel vm, INavigationService navigationService)
		{
			DataContext = vm;
			InitializeComponent();

			navigationService.SetFrame(MainFrame);
		}
	}
}