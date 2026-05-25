// Views/LoginWindow.xaml.cs
using System.Security;
using System.Windows;
using System.Windows.Input;
using AuraStore.ViewModels;

namespace AuraStore.Views
{
    public partial class LoginWindow : Window
    {
        private LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;
            _viewModel.LoginSuccess += OnLoginSuccess;

            // Update ViewModel password when PasswordBox changes
            PasswordBox.PasswordChanged += (s, e) =>
            {
                _viewModel.Password = PasswordBox.Password;
            };

            RegisterPasswordBox.PasswordChanged += (s, e) =>
            {
                _viewModel.RegisterPassword = RegisterPasswordBox.Password;
            };

            ConfirmPasswordBox.PasswordChanged += (s, e) =>
            {
                _viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
            };
        }

        private void OnLoginSuccess(object sender, LoginSuccessEventArgs e)
        {
            var mainWindow = new MainWindow(e.User);
            mainWindow.Show();
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}