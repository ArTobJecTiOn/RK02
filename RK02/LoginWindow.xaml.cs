using System.Linq;
using System.Windows;
using RK02.Models;
using MovieCatalogApp.Data;

namespace RK02
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginButton.Click += LoginButton_Click;
            GuestButton.Click += GuestButton_Click;
            ExitButton.Click += ExitButton_Click;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            var movieWindow = new MoviesWindow();
            movieWindow.Show();
            Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text?.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            var db = FakeDatabase.GetContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                MessageBox.Show ("Неверный логин или пароль");
                return;
            }

            var movieWindow = new MoviesWindow(user);
            movieWindow.Show();
            Close ();
        }
    }
}