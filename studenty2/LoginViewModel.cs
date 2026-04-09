using System.Threading.Tasks;
using System.Windows.Input;

namespace studenty2
{
    public class LoginViewModel : ViewModelBase
    {
        private string _username = "";
        private string _password = "";
        private string _errorMessage = "";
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

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel()
        {
            _dbService = new DatabaseService();
            LoginCommand = new RelayCommand(async _ => await Login(), _ => CanLogin());
            GoToRegisterCommand = new RelayCommand(_ => GoToRegister());
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !IsLoading;
        }

        private async Task Login()
        {
            IsLoading = true;
            ErrorMessage = "";

            try
            {
                var user = await _dbService.AuthenticateAsync(Username, Password);
                if (user != null)
                {
                    ErrorMessage = $"Добро пожаловать, {user.FullName}!";
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль!";
                }
            }
            catch
            {
                ErrorMessage = "Ошибка подключения к базе данных!";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoToRegister()
        {
            
        }
    }
}