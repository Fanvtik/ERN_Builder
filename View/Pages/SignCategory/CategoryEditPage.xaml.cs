using ERN_Builder.ViewModel.SignCategories;
using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class CategoryEditPage : Page
    {
        public CategoryEditPage(CategoryEditViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}
