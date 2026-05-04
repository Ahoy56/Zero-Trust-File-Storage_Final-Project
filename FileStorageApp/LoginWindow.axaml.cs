using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;   // allows for the list to function
using System.Linq;                  
using System.Threading.Tasks;

namespace FileStorageApp
{
    public partial class LoginWindow : Window
    {
        private int attemptsLeft = 3;

        private List<User> users = new List<User>
        {
            new User { Username = "admin", Password = "1234", Role = "Admin" },
            new User { Username = "bob", Password = "1111", Role = "User" },
            new User { Username = "alice", Password = "2222", Role = "Viewer" }
        };

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            var usernameBox = this.FindControl<TextBox>("UsernameBox");
            var passwordBox = this.FindControl<TextBox>("PasswordBox");
            var errorText = this.FindControl<TextBlock>("ErrorText");

            string username = usernameBox.Text;
            string password = passwordBox.Text;

            var user = users.FirstOrDefault(u =>
                u.Username == username && u.Password == password);

            if (user == null)
            {
                attemptsLeft--;

                if (attemptsLeft > 0)
                {
                    errorText.Text = "Incorrect login. Attempts left: " + attemptsLeft;
                }
                else
                {
                    for (int i = 7; i >= 0; i--)
                    {
                        errorText.Text = "Too many attempts. Closing in " + i + "...";
                        await Task.Delay(1000);
                    }

                    Close();
                }

                return;
            }

            var mainWindow = new MainWindow(user.Username, user.Role);
            mainWindow.Show();
            this.Close();
        }
    }
}
