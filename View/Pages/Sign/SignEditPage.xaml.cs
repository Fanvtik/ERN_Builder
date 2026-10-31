using ERN_Builder.ViewModel.Signs;
using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial class SignEditPage : Page
    {
        public SignEditPage(SignEditViewModel vm)
        {
            DataContext= vm;
            InitializeComponent();
            Loaded += async (_,_) => await vm.InitAsync();
        }
    }
}
