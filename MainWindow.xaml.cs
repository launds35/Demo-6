using MaybeNewMethod.Data;
using MaybeNewMethod.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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


namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool IsAdmin = false;
        private List<Product> Products;

        public MainWindow(User user)
        {
            InitializeComponent();
            if (user == null) 
            {
                InitGuestWindow();
            }
            else
            {
                InitRoleWindow(user);
            }
            InitFilterBox();
            Loaded += (_, __) => LoadItems();
        }
        
        private void LoadItems()
        {
            Products = DbHelper.GetProducts();
            RefreshItems();
        }

        private void InitFilterBox()
        {
            var list = DbHelper.GetCBItems("Supplier");
            list.Insert(0, new ComboBoxItems { Id = 0, Name="Без фильтра" });
            FilterBox.ItemsSource = list;
            FilterBox.SelectedValuePath = "Id";
            FilterBox.DisplayMemberPath = "Name";
            FilterBox.SelectedIndex = 0;
        }

        private void RefreshItems()
        {
            ProductPanel.Children.Clear();


            if (Products == null)
                return;

            IEnumerable<Product> products = Products;

            string search = SearchBox.Text;
            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                p.Article.ToLower() == search.ToLower() || 
                p.Description.ToLower() == search.ToLower() || 
                p.ProductName.ToLower() == search.ToLower() || 
                p.Fabric.ToLower() == search.ToLower() ||
                p.Category.ToLower() == search.ToLower() ||
                p.Supplier.ToLower() == search.ToLower()
                );
            }

            if(SortBox.SelectedIndex > 0 && SortBox.SelectedValue != null)
            {
                int supplierId = SortBox.SelectedIndex;
                products = products.Where(p =>  p.SupplierId == supplierId);
            }

            switch (FilterBox.SelectedIndex)
            {
                case 1:
                    products = products.OrderBy(p => p.Amount);
                    break;
                case 2:
                    products = products.OrderByDescending(p => p.Amount);
                    break;
            }


            foreach (Product product in products)
            {
                var item = new ProductItem(product, IsAdmin);
                item.Editing += LoadItems;
                ProductPanel.Children.Add(item);
            }
        }

        private void InitGuestWindow()
        {
            FullNameLabel.Visibility = Visibility.Collapsed;
            AddButton.Visibility = Visibility.Collapsed;
            SearchBox.Visibility = Visibility.Collapsed;
            SortBox.Visibility = Visibility.Collapsed;
            FilterBox.Visibility = Visibility.Collapsed;
            SearchLabel.Visibility = Visibility.Collapsed;
            SortLabel.Visibility = Visibility.Collapsed;
            FilterLabel.Visibility = Visibility.Collapsed;
            ExitButton.Content = "Назад";
        }

        private void InitRoleWindow(User user)
        {
            Title += $" ({user.Role})";
            FullNameLabel.Content = user.Surname + " " + user.Name + " " + user.LastName;
            switch (user.IdRole)
            {
                case 1:
                    IsAdmin = true;
                    break;
                case 2:
                    AddButton.Visibility = Visibility.Collapsed;
                    break;
                case 3:
                    AddButton.Visibility = Visibility.Collapsed;
                    SearchBox.Visibility = Visibility.Collapsed;
                    SortBox.Visibility = Visibility.Collapsed;
                    FilterBox.Visibility = Visibility.Collapsed;
                    SearchLabel.Visibility = Visibility.Collapsed;
                    SortLabel.Visibility = Visibility.Collapsed;
                    FilterLabel.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddEditProductWindow wnd = new AddEditProductWindow(null)
            {
                Owner = Application.Current.MainWindow
            };
            wnd.Closed += (s, args) => LoadItems();
            wnd.ShowDialog();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshItems();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshItems();
        }

        private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshItems();
        }
    }
}
