using System.Windows;
using System.Windows.Media;

namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void UpdateLoginButton()
        {
            btnLogin.IsEnabled =
                !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                !string.IsNullOrWhiteSpace(pwdPassword.Password);
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsername.Text == "student" &&
                pwdPassword.Password == "wpf2026")
            {
                var profile = new ProfileWindow(txtUsername.Text);
                profile.Show();
                Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
                tbLoginStatus.Foreground = Brushes.Red;

                pwdPassword.Clear();
                pwdPassword.Focus();
            }
        }
    }
}
