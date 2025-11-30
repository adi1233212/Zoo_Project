using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    public partial class Add_Animal : Page
    {
        public Add_Animal()
        {
            InitializeComponent();
        }


        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Regex.IsMatch(AnimalNameTextBox.Text, @"\\d"))
                    throw new Exception("Animal name cannot contain numbers!");


                int id = int.Parse(IdTextBox.Text);
                int age = int.Parse(AgeTextBox.Text);


                if (BirthDatePicker.SelectedDate == null)
                    throw new Exception("Please choose a birth date!");


                Animal a = new Animal()
                {
                    Name = AnimalNameTextBox.Text,
                    Id = id,
                    Age = age,
                    BirthDate = BirthDatePicker.SelectedDate.Value,
                    City = CityTextBox.Text
                };


                ZooData.Animals.Add(a);
                MessageBox.Show("Animal added successfully!");
            }
            catch (FormatException)
            {
                MessageBox.Show("ID and Age must be numbers only!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void GoHome_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new MainWindow());
        }
    }
}

