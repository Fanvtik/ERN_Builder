using ERN_Builder.Model;
using ERN_Builder.Service;
using ERN_Builder.ViewModel.SignCategories;
using System.Windows;
using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class CategoryPage : Page
    {
        // через DI
        public CategoryPage(SignCategoriesViewModel vm)
        {
            DataContext = vm;
            InitializeComponent();

            Loaded += async (_, _) => await vm.LoadCommand.ExecuteAsync(null);
        }




    }
}
