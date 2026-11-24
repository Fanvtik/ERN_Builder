using System.Windows;
using System.Windows.Controls;

namespace ERN_Builder.View.Pages.Sign
{
    public partial class GraphPage : Page
    {
        public GraphPage()
        {
            InitializeComponent();
        }

        private void OpenDetail_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new GraphDetailPage());
        }
    }
}