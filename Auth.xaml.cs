using MaybeNewMethod.Data;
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
using System.Windows.Shapes;

namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for Auth.xaml
    /// </summary>
    public partial class Auth : Window
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow wnd = new MainWindow(null);
            wnd.Closed += (s, args) => Show();
            wnd.Show();
            Hide();
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            var testUser = new User
            {
                IdRole = 1,
                Role = "Администратор",
                Surname = "Test",
                Name = "Test",
                LastName = "Test",
            };

            string login = Login.Text;
            string password = Password.Password;

            User user = DbHelper.Authorize(login, password);

            if (testUser != null) {
                MainWindow wnd = new MainWindow(testUser);
                wnd.Closed += (s, args) => Show();
                wnd.Show();
                Hide();
            }
            else
            {
                MessageBox.Show($"Введен неверный логин или пароль", "Ошибка авторизации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
