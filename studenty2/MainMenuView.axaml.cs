using Avalonia.Controls;
using Avalonia.Interactivity;

namespace studenty2.Views
{
    public partial class MainMenuView : UserControl
    {
        private Window? _parentWindow;
        private string _userRole = "Студент";

        public MainMenuView()
        {
            InitializeComponent();

            var studentsBtn = this.FindControl<Button>("StudentsBtn");
            var examsBtn = this.FindControl<Button>("ExamsBtn");
            var disciplinesBtn = this.FindControl<Button>("DisciplinesBtn");
            var teachersBtn = this.FindControl<Button>("TeachersBtn");
            var logoutBtn = this.FindControl<Button>("LogoutBtn");

            if (studentsBtn != null) studentsBtn.Click += (s, e) => ShowStudents();
            if (examsBtn != null) examsBtn.Click += (s, e) => ShowExams();
            if (disciplinesBtn != null) disciplinesBtn.Click += (s, e) => ShowDisciplines();
            if (teachersBtn != null) teachersBtn.Click += (s, e) => ShowTeachers();
            if (logoutBtn != null) logoutBtn.Click += LogoutClick;

            ShowStudents();
        }

        public void SetUserRole(string role)
        {
            _userRole = role;

            var content = this.FindControl<ContentControl>("MainContent");
            if (content?.Content is StudentsView sv) sv.SetUserRole(role);
            else if (content?.Content is ExamsView ev) ev.SetUserRole(role);
            else if (content?.Content is DisciplinesView dv) dv.SetUserRole(role);
            else if (content?.Content is TeachersView tv) tv.SetUserRole(role);
        }

        private void ShowStudents()
        {
            var content = this.FindControl<ContentControl>("MainContent");
            if (content != null)
            {
                var view = new StudentsView();
                view.SetUserRole(_userRole);
                content.Content = view;
            }
        }

        private void ShowExams()
        {
            var content = this.FindControl<ContentControl>("MainContent");
            if (content != null)
            {
                var view = new ExamsView();
                view.SetUserRole(_userRole);
                content.Content = view;
            }
        }

        private void ShowDisciplines()
        {
            var content = this.FindControl<ContentControl>("MainContent");
            if (content != null)
            {
                var view = new DisciplinesView();
                view.SetUserRole(_userRole);
                content.Content = view;
            }
        }

        private void ShowTeachers()
        {
            var content = this.FindControl<ContentControl>("MainContent");
            if (content != null)
            {
                var view = new TeachersView();
                view.SetUserRole(_userRole);
                content.Content = view;
            }
        }

        private void LogoutClick(object? sender, RoutedEventArgs e)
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