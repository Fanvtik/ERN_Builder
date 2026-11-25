using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class CategoryPage : Page
    {
        public CategoryPage()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.NavigationService?.Navigate(new CategoryEditPage());
        }
    }
}
