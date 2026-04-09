using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace studenty2.Views
{
    public partial class DisciplinesView : UserControl
    {
        private ObservableCollection<DisciplineItem> _disciplines = new();
        private ObservableCollection<DisciplineItem> _filteredDisciplines = new();

        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public DisciplinesView()
        {
            InitializeComponent();
            LoadData();

            var addBtn = this.FindControl<Button>("AddBtn");
            var editBtn = this.FindControl<Button>("EditBtn");
            var deleteBtn = this.FindControl<Button>("DeleteBtn");
            var searchBox = this.FindControl<TextBox>("SearchBox");
            var sortCombo = this.FindControl<ComboBox>("SortComboBox");

            if (addBtn != null) addBtn.Click += AddClick;
            if (editBtn != null) editBtn.Click += EditClick;
            if (deleteBtn != null) deleteBtn.Click += DeleteClick;
            if (searchBox != null) searchBox.TextChanged += SearchTextChanged;
            if (sortCombo != null) sortCombo.SelectionChanged += SortCombo_SelectionChanged;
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
            _disciplines.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"SELECT d.Id, d.Name, d.Hours, dep.Name as DepartmentName 
                                   FROM Disciplines d
                                   LEFT JOIN Departments dep ON d.DepartmentId = dep.Id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _disciplines.Add(new DisciplineItem
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Hours = reader.GetInt32(2),
                                    DepartmentName = reader.IsDBNull(3) ? "" : reader.GetString(3)
                                });
                            }
                        }
                    }
                }

                _filteredDisciplines = new ObservableCollection<DisciplineItem>(_disciplines);
                ApplySort();
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void ApplySort()
        {
            var sortCombo = this.FindControl<ComboBox>("SortComboBox");
            var selectedIndex = sortCombo?.SelectedIndex ?? 0;

            IOrderedEnumerable<DisciplineItem> sorted;

            switch (selectedIndex)
            {
                case 1: 
                    sorted = _filteredDisciplines.OrderBy(d => d.Name);
                    break;
                case 2: 
                    sorted = _filteredDisciplines.OrderByDescending(d => d.Name);
                    break;
                default:
                    sorted = _filteredDisciplines.OrderBy(d => d.Id);
                    break;
            }

            var grid = this.FindControl<DataGrid>("DisciplinesGrid");
            if (grid != null)
            {
                grid.ItemsSource = new ObservableCollection<DisciplineItem>(sorted);
            }
        }

        private void SortCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            PerformSearch(this.FindControl<TextBox>("SearchBox")?.Text ?? "");
        }

        private void SearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            var searchBox = this.FindControl<TextBox>("SearchBox");
            if (searchBox != null)
            {
                PerformSearch(searchBox.Text ?? "");
            }
        }

        private void PerformSearch(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredDisciplines = new ObservableCollection<DisciplineItem>(_disciplines);
            }
            else
            {
                var filtered = _disciplines.Where(d =>
                    d.Name.ToLower().Contains(searchText.ToLower()) ||
                    d.DepartmentName.ToLower().Contains(searchText.ToLower())).ToList();

                _filteredDisciplines = new ObservableCollection<DisciplineItem>(filtered);
            }

            ApplySort();

            var msg = this.FindControl<TextBlock>("MessageText");
            if (msg != null) msg.Text = $"Найдено: {_filteredDisciplines.Count} из {_disciplines.Count}";
        }

        private async void AddClick(object? sender, RoutedEventArgs e)
        {
            var dialog = CreateEditDialog("Добавление дисциплины", null);
            await dialog.ShowDialog((Window)this.VisualRoot);
        }

        private async void EditClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("DisciplinesGrid");
            var selected = grid?.SelectedItem as DisciplineItem;
            if (selected == null) return;
            var dialog = CreateEditDialog("Редактирование дисциплины", selected);
            await dialog.ShowDialog((Window)this.VisualRoot);
        }

        private async void DeleteClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("DisciplinesGrid");
            var selected = grid?.SelectedItem as DisciplineItem;
            if (selected == null) return;

            
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Disciplines WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Удалена: {selected.Name}";
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }

        private Window CreateEditDialog(string title, DisciplineItem? discipline)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 400,
                Height = 350,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "Название:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var nameBox = new TextBox { Text = discipline?.Name ?? "" };
            stackPanel.Children.Add(nameBox);

            stackPanel.Children.Add(new TextBlock { Text = "Часы:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var hoursBox = new TextBox { Text = discipline?.Hours.ToString() ?? "" };
            stackPanel.Children.Add(hoursBox);

            stackPanel.Children.Add(new TextBlock { Text = "Кафедра:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var deptBox = new TextBox { Text = discipline?.DepartmentName ?? "" };
            stackPanel.Children.Add(deptBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Green, Foreground = Avalonia.Media.Brushes.White, Margin = new Avalonia.Thickness(0, 10, 0, 0), CornerRadius = new Avalonia.CornerRadius(8) };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        int? deptId = null;
                        if (!string.IsNullOrWhiteSpace(deptBox.Text))
                        {
                            string findDeptSql = "SELECT Id FROM Departments WHERE Name = @Name";
                            using (SqlCommand findCmd = new SqlCommand(findDeptSql, conn))
                            {
                                findCmd.Parameters.AddWithValue("@Name", deptBox.Text);
                                var result = findCmd.ExecuteScalar();
                                if (result != null) deptId = Convert.ToInt32(result);
                            }
                        }

                        if (discipline == null)
                        {
                            string sql = @"INSERT INTO Disciplines (Name, Hours, DepartmentId) VALUES (@Name, @Hours, @DepartmentId)";
                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Name", nameBox.Text);
                                cmd.Parameters.AddWithValue("@Hours", int.Parse(hoursBox.Text));
                                cmd.Parameters.AddWithValue("@DepartmentId", deptId.HasValue ? (object)deptId.Value : DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string sql = @"UPDATE Disciplines SET Name=@Name, Hours=@Hours, DepartmentId=@DepartmentId WHERE Id=@Id";
                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", discipline.Id);
                                cmd.Parameters.AddWithValue("@Name", nameBox.Text);
                                cmd.Parameters.AddWithValue("@Hours", int.Parse(hoursBox.Text));
                                cmd.Parameters.AddWithValue("@DepartmentId", deptId.HasValue ? (object)deptId.Value : DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    LoadData();
                    dialog.Close();
                }
                catch (Exception ex)
                {
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
                }
            };
            stackPanel.Children.Add(saveBtn);

            dialog.Content = stackPanel;
            return dialog;
        }
    }

    public class DisciplineItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Hours { get; set; }
        public string DepartmentName { get; set; } = "";
    }
}