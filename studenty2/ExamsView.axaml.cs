using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Threading.Tasks;

namespace studenty2.Views
{
    public partial class ExamsView : UserControl
    {
        private ObservableCollection<ExamItem> _exams = new();
        private ObservableCollection<ExamItem> _filtered = new();
        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public ExamsView()
        {
            InitializeComponent();
            LoadData();

            var addBtn = this.FindControl<Button>("AddBtn");
            var editBtn = this.FindControl<Button>("EditBtn");
            var deleteBtn = this.FindControl<Button>("DeleteBtn");
            var searchBox = this.FindControl<TextBox>("SearchBox");
            var sortBox = this.FindControl<ComboBox>("SortComboBox");

            if (addBtn != null) addBtn.Click += AddClick;
            if (editBtn != null) editBtn.Click += EditClick;
            if (deleteBtn != null) deleteBtn.Click += DeleteClick;
            if (searchBox != null) searchBox.TextChanged += (s, e) => PerformSearch(searchBox.Text ?? "");
            if (sortBox != null) sortBox.SelectionChanged += (s, e) => PerformSearch(searchBox?.Text ?? "");
        }

        public void SetUserRole(string role)
        {
            var adminPanel = this.FindControl<StackPanel>("AdminPanel");
            if (adminPanel != null)
            {
                adminPanel.IsVisible = (role == "Преподаватель");
            }
        }

        private void LoadData()
        {
            _exams.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Id, Date, Code, RegNumber, TabNumber, Auditorium, Grade FROM Exams";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            _exams.Add(new ExamItem
                            {
                                Id = reader.GetInt32(0),
                                Date = reader.GetString(1),
                                Code = reader.GetInt32(2),
                                RegNumber = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                TabNumber = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                                Auditorium = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Grade = reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
                            });
                }
                _filtered = new ObservableCollection<ExamItem>(_exams);
                ApplySort();

                var grid = this.FindControl<DataGrid>("ExamsGrid");
                if (grid != null) grid.ItemsSource = _filtered;

                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Загружено экзаменов: {_exams.Count}";
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void ApplySort()
        {
            var sortBox = this.FindControl<ComboBox>("SortComboBox");
            int idx = sortBox?.SelectedIndex ?? 0;
            var sorted = idx == 1 ? _filtered.OrderBy(e => e.Auditorium) :
                         idx == 2 ? _filtered.OrderByDescending(e => e.Auditorium) :
                         _filtered.OrderBy(e => e.Id);
            var grid = this.FindControl<DataGrid>("ExamsGrid");
            if (grid != null) grid.ItemsSource = new ObservableCollection<ExamItem>(sorted);
        }

        private void PerformSearch(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                _filtered = new ObservableCollection<ExamItem>(_exams);
            else
                _filtered = new ObservableCollection<ExamItem>(_exams.Where(e =>
                    e.Date.ToLower().Contains(text.ToLower()) ||
                    e.Auditorium.ToLower().Contains(text.ToLower())));
            ApplySort();

            var grid = this.FindControl<DataGrid>("ExamsGrid");
            if (grid != null) grid.ItemsSource = _filtered;

            var msg = this.FindControl<TextBlock>("MessageText");
            if (msg != null) msg.Text = $"Найдено: {_filtered.Count} из {_exams.Count}";
        }

        private async void AddClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Добавление экзамена",
                Width = 400,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "Дата (ГГГГ-ММ-ДД):", FontWeight = Avalonia.Media.FontWeight.Bold });
            var dateBox = new TextBox();
            stackPanel.Children.Add(dateBox);

            stackPanel.Children.Add(new TextBlock { Text = "Код:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var codeBox = new TextBox();
            stackPanel.Children.Add(codeBox);

            stackPanel.Children.Add(new TextBlock { Text = "Номер зачетки:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var regBox = new TextBox();
            stackPanel.Children.Add(regBox);

            stackPanel.Children.Add(new TextBlock { Text = "Табельный номер:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var tabBox = new TextBox();
            stackPanel.Children.Add(tabBox);

            stackPanel.Children.Add(new TextBlock { Text = "Аудитория:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var audBox = new TextBox();
            stackPanel.Children.Add(audBox);

            stackPanel.Children.Add(new TextBlock { Text = "Оценка:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var gradeBox = new TextBox();
            stackPanel.Children.Add(gradeBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Green, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = @"INSERT INTO Exams (Date, Code, RegNumber, TabNumber, Auditorium, Grade) 
                               VALUES (@Date, @Code, @RegNumber, @TabNumber, @Auditorium, @Grade)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Date", dateBox.Text);
                            cmd.Parameters.AddWithValue("@Code", int.Parse(codeBox.Text));
                            cmd.Parameters.AddWithValue("@RegNumber", int.Parse(regBox.Text));
                            cmd.Parameters.AddWithValue("@TabNumber", int.Parse(tabBox.Text));
                            cmd.Parameters.AddWithValue("@Auditorium", audBox.Text);
                            cmd.Parameters.AddWithValue("@Grade", int.Parse(gradeBox.Text));
                            cmd.ExecuteNonQuery();
                        }
                    }

                   
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        LoadData();
                        var grid = this.FindControl<DataGrid>("ExamsGrid");
                        if (grid != null)
                        {
                            grid.ItemsSource = _filtered;
                        }
                        var msg = this.FindControl<TextBlock>("MessageText");
                        if (msg != null) msg.Text = "✅ Экзамен добавлен!";
                    });

                    dialog.Close();
                }
                catch (Exception ex)
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        var msg = this.FindControl<TextBlock>("MessageText");
                        if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
                    });
                }
            };
            stackPanel.Children.Add(saveBtn);

            dialog.Content = stackPanel;
            await dialog.ShowDialog((Window)this.VisualRoot);
        }

        private async void EditClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("ExamsGrid");
            var selected = grid?.SelectedItem as ExamItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите экзамен!";
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование экзамена",
                Width = 400,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "Дата:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var dateBox = new TextBox { Text = selected.Date };
            stackPanel.Children.Add(dateBox);

            stackPanel.Children.Add(new TextBlock { Text = "Код:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var codeBox = new TextBox { Text = selected.Code.ToString() };
            stackPanel.Children.Add(codeBox);

            stackPanel.Children.Add(new TextBlock { Text = "Номер зачетки:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var regBox = new TextBox { Text = selected.RegNumber.ToString() };
            stackPanel.Children.Add(regBox);

            stackPanel.Children.Add(new TextBlock { Text = "Табельный номер:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var tabBox = new TextBox { Text = selected.TabNumber.ToString() };
            stackPanel.Children.Add(tabBox);

            stackPanel.Children.Add(new TextBlock { Text = "Аудитория:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var audBox = new TextBox { Text = selected.Auditorium };
            stackPanel.Children.Add(audBox);

            stackPanel.Children.Add(new TextBlock { Text = "Оценка:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var gradeBox = new TextBox { Text = selected.Grade.ToString() };
            stackPanel.Children.Add(gradeBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Orange, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = @"UPDATE Exams SET Date=@Date, Code=@Code, RegNumber=@RegNumber, 
                                       TabNumber=@TabNumber, Auditorium=@Auditorium, Grade=@Grade WHERE Id=@Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", selected.Id);
                            cmd.Parameters.AddWithValue("@Date", dateBox.Text);
                            cmd.Parameters.AddWithValue("@Code", int.Parse(codeBox.Text));
                            cmd.Parameters.AddWithValue("@RegNumber", int.Parse(regBox.Text));
                            cmd.Parameters.AddWithValue("@TabNumber", int.Parse(tabBox.Text));
                            cmd.Parameters.AddWithValue("@Auditorium", audBox.Text);
                            cmd.Parameters.AddWithValue("@Grade", int.Parse(gradeBox.Text));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    dialog.Close();
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = "✅ Экзамен обновлен!";
                }
                catch (Exception ex)
                {
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
                }
            };
            stackPanel.Children.Add(saveBtn);

            dialog.Content = stackPanel;
            await dialog.ShowDialog((Window)this.VisualRoot);
        }

        private async void DeleteClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("ExamsGrid");
            var selected = grid?.SelectedItem as ExamItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите экзамен!";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Exams WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"🗑 Удален экзамен ID: {selected.Id}";
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }
    }

    public class ExamItem
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public int Code { get; set; }
        public int RegNumber { get; set; }
        public int TabNumber { get; set; }
        public string Auditorium { get; set; } = "";
        public int Grade { get; set; }
    }
}