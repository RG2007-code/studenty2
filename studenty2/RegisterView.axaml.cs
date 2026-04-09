using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;

namespace studenty2.Views
{
    public partial class RegisterView : UserControl
    {
        private Window? _parentWindow;

        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public RegisterView()
        {
            InitializeComponent();

            var registerBtn = this.FindControl<Button>("RegisterBtn");
            var backBtn = this.FindControl<Button>("BackBtn");

            if (registerBtn != null) registerBtn.Click += RegisterButton_Click;
            if (backBtn != null) backBtn.Click += BackButton_Click;
        }

        private void RegisterButton_Click(object? sender, RoutedEventArgs e)
        {
            var fullNameBox = this.FindControl<TextBox>("FullNameBox");
            var emailBox = this.FindControl<TextBox>("EmailBox");
            var dateBox = this.FindControl<DatePicker>("DateOfBirthBox");
            var loginBox = this.FindControl<TextBox>("LoginBox");
            var passwordBox = this.FindControl<TextBox>("PasswordBox");
            var confirmBox = this.FindControl<TextBox>("ConfirmBox");
            var roleCombo = this.FindControl<ComboBox>("RoleComboBox");
            var message = this.FindControl<TextBlock>("MessageText");

            string fullName = fullNameBox?.Text ?? "";
            string email = emailBox?.Text ?? "";
            string login = loginBox?.Text ?? "";
            string password = passwordBox?.Text ?? "";
            string confirm = confirmBox?.Text ?? "";

            string dateOfBirth = "";
            if (dateBox?.SelectedDate != null)
            {
                dateOfBirth = dateBox.SelectedDate.Value.ToString("yyyy-MM-dd");
            }

            string role = "Студент";
            if (roleCombo?.SelectedItem is ComboBoxItem selectedRole)
            {
                string roleText = selectedRole.Content?.ToString() ?? "Студент";
                role = roleText.Replace("🎓 ", "").Replace("👨‍🏫 ", "");
            }

            
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                if (message != null)
                {
                    message.Text = "❌ Заполните все обязательные поля!";
                    message.Foreground = Avalonia.Media.Brushes.Red;
                }
                return;
            }

            if (password != confirm)
            {
                if (message != null)
                {
                    message.Text = "❌ Пароли не совпадают!";
                    message.Foreground = Avalonia.Media.Brushes.Red;
                }
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                   
                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @login";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@login", login);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            if (message != null)
                            {
                                message.Text = "Пользователь с таким логином уже существует!";
                                message.Foreground = Avalonia.Media.Brushes.Red;
                            }
                            return;
                        }
                    }

                    
                    string insertSql = @"INSERT INTO Users (Username, FullName, Email, IsActive, CreatedAt, DateOfBirth) 
                                         VALUES (@login, @fullName, @email, 1, @createdAt, @dateOfBirth)";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@login", login);
                        insertCmd.Parameters.AddWithValue("@fullName", fullName);
                        insertCmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : (object)email);
                        insertCmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        insertCmd.Parameters.AddWithValue("@dateOfBirth", string.IsNullOrWhiteSpace(dateOfBirth) ? DBNull.Value : (object)dateOfBirth);
                        insertCmd.ExecuteNonQuery();
                    }

                    
                    int roleId = (role == "Преподаватель") ? 2 : 1;
                    string insertAuthSql = @"INSERT INTO Authorizations (login_auth, pass_auth, role_id) 
                                             VALUES (@login, @password, @roleId)";
                    using (SqlCommand authCmd = new SqlCommand(insertAuthSql, conn))
                    {
                        authCmd.Parameters.AddWithValue("@login", login);
                        authCmd.Parameters.AddWithValue("@password", password);
                        authCmd.Parameters.AddWithValue("@roleId", roleId);
                        authCmd.ExecuteNonQuery();
                    }

                    if (message != null)
                    {
                        message.Text = "Регистрация успешна!";
                        message.Foreground = Avalonia.Media.Brushes.Green;
                    }

                    
                    if (fullNameBox != null) fullNameBox.Text = "";
                    if (emailBox != null) emailBox.Text = "";
                    if (loginBox != null) loginBox.Text = "";
                    if (passwordBox != null) passwordBox.Text = "";
                    if (confirmBox != null) confirmBox.Text = "";
                    if (dateBox != null) dateBox.SelectedDate = null;

                   
                    Task.Delay(2000).ContinueWith(_ =>
                    {
                        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                        {
                            BackButton_Click(sender, e);
                        });
                    });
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

        private void BackButton_Click(object? sender, RoutedEventArgs e)
        {
            _parentWindow = this.Parent as Window;
            if (_parentWindow == null)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                _parentWindow = topLevel as Window;
            }

            if (_parentWindow != null)
            {
                _parentWindow.Content = new LoginView();
            }
        }
    }
}