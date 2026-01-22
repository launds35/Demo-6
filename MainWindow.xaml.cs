using MaybeNewMethod.Models;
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

namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool IsAdmin = false;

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
            LoadItems();
        }
        
        private void LoadItems()
        {

            RefreshItems();
        }

        private void RefreshItems()
        {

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
