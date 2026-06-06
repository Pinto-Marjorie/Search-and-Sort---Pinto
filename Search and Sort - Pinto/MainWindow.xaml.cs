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

namespace Search_and_Sort___Pinto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Employee> Employees { get; }
        public List<Employee> Cart { get; }
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();
            // Initialized Data 
            Employees = new List<Employee>();
            {

            }
            Cart = new List<Employee>();
            {

            }
            this.DataContext = this;

            availableitems.ItemsSource = Employees;
            shoppingcart.ItemsSource = Cart;
        }





        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Id.Text != "" && Name.Text != "" && Description.Text != "" && Price.Text != "")
                {
                    Employees.Add(new Employee
                    {
                        Id = int.Parse(Id.Text),
                        Name = Name.Text,
                        Description = Description.Text,
                        Price = decimal.Parse(Price.Text)

                    });
                    availableitems.Items.Refresh();
                    //empty the textboxes after adding
                    Id.Text = "";
                    Name.Text = "";
                    Description.Text = "";
                    Price.Text = "";
                }
                else
                    MessageBox.Show("Please fill in all fields correctly.");
                {

                }
            }
            catch
            {
                MessageBox.Show("Please fill in all fields correctly.");
            }
            this.DataContext = this;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            {
                if (availableitems.SelectedItem is Employee selectedEmployee)
                {
                    string message =
                        $"Remove this item?\n\n" +
                        $"ID: {selectedEmployee.Id}\n" +
                        $"Name: {selectedEmployee.Name}\n" +
                        $"Department: {selectedEmployee.Description}\n" +
                        $"Salary: {selectedEmployee.Price:C}";

                    MessageBoxResult result = MessageBox.Show(
                        message,
                        "Confirm Remove From Items",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        Employees.Remove(selectedEmployee);
                        availableitems.Items.Refresh();

                        MessageBox.Show("Removed from cart successfully!");
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to remove from the items.");
                }

            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            {
                Id.Clear();
                Name.Clear();
                Description.Clear();
                Price.Clear();
            }
        }



        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            //Add product from available list
            try
            {
                //selecting an item to be added to cart
                Employee selectedEmployee = availableitems.SelectedItem as Employee;

                if (selectedEmployee != null)
                {
                    Cart.Add(selectedEmployee);
                    shoppingcart.Items.Refresh();
                    availableitems.Items.Refresh();
                    MessageBox.Show("Added to cart successfully!");
                }

                else
                {
                    MessageBox.Show("Error. Please try again.");
                }
                Id.Clear();
                Name.Clear();
                Description.Clear();
                Price.Clear();
                this.DataContext = this;

            }
            catch
            {
                MessageBox.Show("Error. Please Try Again!");
            }

            this.DataContext = this;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            //Remove product from cart
            {
                if (shoppingcart.SelectedItem is Employee selectedEmployee)
                {
                    string message =
                        $"Are you sure you want to remove this item from the cart?\n\n" +
                        $"ID: {selectedEmployee.Id}\n" +
                        $"Name: {selectedEmployee.Name}\n" +
                        $"Department: {selectedEmployee.Description}\n" +
                        $"Salary: {selectedEmployee.Price:C}";

                    MessageBoxResult result = MessageBox.Show(
                        message,
                        "Confirm Remove From Cart",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        Cart.Remove(selectedEmployee);
                        shoppingcart.Items.Refresh();
                        MessageBox.Show("Removed from cart successfully!");
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to remove from the cart.");
                }
            }
        }



        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {

            {
                string keyword = Search.Text.ToLower();

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    availableitems.ItemsSource = Employees;
                    return;
                }

                List<Employee> searchResult = new List<Employee>();

                // Linear Search
                foreach (Employee employee in Employees)
                {
                    if (employee.Name.ToLower().Contains(keyword) ||
                        employee.Description.ToLower().Contains(keyword) ||
                        employee.Id.ToString().Contains(keyword) ||
                        employee.Price.ToString().Contains(keyword))
                    {
                        searchResult.Add(employee);
                    }
                }

                availableitems.ItemsSource = searchResult;
            }

        }

        private void Sortby_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Sortby.SelectedItem == null)
                return;

            string selectedSort =
                (Sortby.SelectedItem as ComboBoxItem).Content.ToString();

            List<Employee> sortedList;

            switch (selectedSort)
            {
                case "Name: A-Z":
                    sortedList = Employees
                        .OrderBy(x => x.Name)
                        .ToList();
                    break;

                case "Name: Z-A":
                    sortedList = Employees
                        .OrderByDescending(x => x.Name)
                        .ToList();
                    break;

                case "Price: Low to High":
                    sortedList = Employees
                        .OrderBy(x => x.Price)
                        .ToList();
                    break;

                case "Price: High to Low":
                    sortedList = Employees
                        .OrderByDescending(x => x.Price)
                        .ToList();
                    break;

                case "ID Ascednding":
                    sortedList = Employees
                        .OrderBy(x => x.Id)
                        .ToList();
                    break;

                case "ID Descending":
                    sortedList = Employees
                        .OrderByDescending(x => x.Id)
                        .ToList();
                    break;

                default:
                    sortedList = Employees;
                    break;
            }

            availableitems.ItemsSource = sortedList;
            availableitems.Items.Refresh();
        }
    }
}





