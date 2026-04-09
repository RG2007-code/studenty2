using System;

namespace studenty2
{
    public class NavigationService
    {
        private static NavigationService? _instance;
        public static NavigationService Instance => _instance ??= new NavigationService();

        public event Action<ViewModelBase>? CurrentViewModelChanged;

        private NavigationService() { }

        public void NavigateTo<T>() where T : ViewModelBase, new()
        {
            var viewModel = new T();
            CurrentViewModelChanged?.Invoke(viewModel);
        }
    }
}