using ERN_Builder.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
namespace ERN_Builder.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для SignPage.xaml
    /// </summary>
    public partial class SignPage : Page
    {
        public SignPage(SignViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            Loaded += async (_, _) => await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
