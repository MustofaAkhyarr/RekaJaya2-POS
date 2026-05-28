using OptikRekajaya.Models;
using OptikRekajaya.Services;
using System.Windows;
using System.Windows.Input;

namespace OptikRekajaya.Views
{
    public partial class LoginWindow : Window
    {
        private readonly UserService _userService = new();

        public LoginWindow()
        {
            InitializeComponent();
            TxtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e) => TryLogin();

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) TryLogin();
        }

        private void TryLogin()
        {
            var username = TxtUsername.Text.Trim();
            var password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username dan password tidak boleh kosong.");
                return;
            }

            var user = _userService.Login(username, password);
            if (user == null)
            {
                ShowError("Username atau password salah.");
                TxtPassword.Clear();
                return;
            }

            var mainWindow = new MainWindow(user);
            mainWindow.Show();
            Close();
        }

        private void ShowError(string msg)
        {
            TxtError.Text = msg;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
