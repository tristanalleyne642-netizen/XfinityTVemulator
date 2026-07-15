using System.Windows;
using System.Windows.Controls;
using XfinityTVEmulator.Services;

namespace XfinityTVEmulator.Views
{
    public partial class LoginView : UserControl
    {
        private AuthService _authService;

        public LoginView()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage.Text = "Please enter username and password";
                return;
            }

            try
            {
                LoginButton.IsEnabled = false;
                LoginButton.Content = "Signing in...";

                bool success = await _authService.LoginAsync(username, password);

                if (success)
                {
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    mainWindow.MainFrame.Content = new TVGuideView();
                }
                else
                {
                    ErrorMessage.Text = "Invalid credentials. Please try again.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = $"Error: {ex.Message}";
            }
            finally
            {
                LoginButton.IsEnabled = true;
                LoginButton.Content = "Sign In";
            }
        }
    }
}