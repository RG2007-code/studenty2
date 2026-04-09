using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.SqlClient;
using System;

namespace studenty2.Views
{
    public partial class LoginView : UserControl
    {
        private Window? _parentWindow;

        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public LoginView()
        {
            InitializeComponent();

            var loginBtn = this.FindControl<Button>("LoginButton");
            var registerBtn = this.FindControl<Button>("RegisterButton");

            if (loginBtn != null) loginBtn.Click += LoginButton_Click;
            if (registerBtn != null) registerBtn.Click += RegisterButton_Click;
        }

        private void LoginButton_Click(object? sender, RoutedEventArgs e)
        {
            var loginBox = this.FindControl<TextBox>("LoginTextBox");
            var passBox = this.FindControl<TextBox>("PasswordTextBox");
            var message = this.FindControl<TextBlock>("MessageText");

            string login = loginBox?.Text ?? "";
            string password = passBox?.Text ?? "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    
                    string sql = "SELECT role_id FROM Authorizations WHERE login_auth = @login AND pass_auth = @password";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int roleId = Convert.ToInt32(result);
                            string role = roleId == 2 ? "Преподаватель" : "Студент";

                            if (message != null)
                            {
                                message.Text = $"Добро пожаловать! Роль: {role}";
                                message.Foreground = Avalonia.Media.Brushes.Green;
                            }

                            _parentWindow = this.Parent as Window;
                            if (_parentWindow == null)
                            {
                                var topLevel = TopLevel.GetTopLevel(this);
                                _parentWindow = topLevel as Window;
                            }

                            if (_parentWindow != null)
                            {
                                var mainMenu = new MainMenuView();
                                mainMenu.SetUserRole(role);
                                _parentWindow.Content = mainMenu;
                            }
                        }
                        else
                        {
                            if (message != null)
                            {
                                message.Text = "Неверный логин или пароль!";
                                message.Foreground = Avalonia.Media.Brushes.Red;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (message != null)
                {
                    message.Text = $"Ошибка: {ex.Message}";
                    message.Foreground = Avalonia.Media.Brushes.Red;
                }
            }
        }

        private void RegisterButton_Click(object? sender, RoutedEventArgs e)
        {
            _parentWindow = this.Parent as Window;
            if (_parentWindow == null)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                _parentWindow = topLevel as Window;
            }

            if (_parentWindow != null)
            {
                _parentWindow.Content = new RegisterView();
            }
        }
    }
}