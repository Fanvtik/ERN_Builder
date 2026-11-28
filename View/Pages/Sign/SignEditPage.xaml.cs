using ERN_Builder.Interface.Navigation;
using ERN_Builder.ViewModel.Signs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ERN_Builder.View.Pages.Sign
{
    /// <summary>
    /// Логика взаимодействия для SignEditWindow.xaml
    /// </summary>
    public partial class SignEditPage : Page,INavigationAware
    {
        SignEditViewModel _viewModel;
		public SignEditPage(SignEditViewModel vm)
        {
            DataContext= vm;
            _viewModel = vm;
			InitializeComponent();
           
        }

		public async Task OnNavigateToAsync(object? param = null)
		{
			int? id = param as int?;

			await _viewModel.InitAsync(id);
		}
	}
}
