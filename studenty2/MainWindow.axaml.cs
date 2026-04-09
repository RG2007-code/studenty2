using Avalonia.Controls;
using studenty2.Views;

namespace studenty2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Content = new LoginView();
        }
    }
}