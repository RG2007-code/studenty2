using System.Threading.Tasks;
using System.Windows.Input;

namespace studenty2
{
    public class RegisterViewModel : ViewModelBase
    {
        private string _username = "";
        private string _password = "";
        private string _confirmPassword = "";
        private string _fullName = "";
        private string _message = "";
        private bool _isLoading;
        private readonly DatabaseService _dbService;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand RegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public RegisterViewModel()
        {
            _dbService = new DatabaseService();
            RegisterCommand = new RelayCommand(async _ => await Register(), _ => CanRegister());
            GoToLoginCommand = new RelayCommand(_ => GoToLogin());
        }

        private bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !string.IsNullOrWhiteSpace(FullName) &&
                   Password == ConfirmPassword &&
                   !IsLoading;
        }

        private async Task Register()
        {
            IsLoading = true;
            Message = "";

            try
            {
                var (success, message) = await _dbService.RegisterUserAsync(Username, Password, FullName);

                if (success)
                {
                    Message = "✅ Регистрация успешна! Теперь войдите в систему.";
                   
                    Username = "";
                    Password = "";
                    ConfirmPassword = "";
                    FullName = "";
                }
                else
                {
                    Message = $"❌ {message}";
                }
            }
            catch
            {
                Message = "❌ Ошибка подключения к базе данных!";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoToLogin()
        {
            
            var mainWindow = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
            if (mainWindow != null)
            {
                mainWindow.DataContext = new LoginViewModel();
            }
        }
    }
}