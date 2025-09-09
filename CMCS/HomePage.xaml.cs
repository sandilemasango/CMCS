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
using System.Windows.Controls;

namespace CMCS
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void GoLecturer(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.Navigate(new LecturerPage());
        }

        private void GoManager(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.Navigate(new ManagerPage());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

