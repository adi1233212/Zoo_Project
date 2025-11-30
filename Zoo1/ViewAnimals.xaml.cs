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

namespace Zoo1
{
    public partial class ViewAnimals : Page
    {
        public ViewAnimals()
        {
            InitializeComponent();
            AnimalsListBox.ItemsSource = ZooData.Animals;
        }

        private void BackHome_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new MainWindow());
        }
    }
}
