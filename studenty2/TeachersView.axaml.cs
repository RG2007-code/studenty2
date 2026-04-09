using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System;
using System.Threading.Tasks;

namespace studenty2.Views
{
    public partial class TeachersView : UserControl
    {
        private ObservableCollection<TeacherItem> _teachers = new();
        private ObservableCollection<TeacherItem> _filtered = new();
        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public TeachersView()
        {
            InitializeComponent();
            LoadData();

            var addBtn = this.FindControl<Button>("AddBtn");
            var editBtn = this.FindControl<Button>("EditBtn");
            var deleteBtn = this.FindControl<Button>("DeleteBtn");
            var photoBtn = this.FindControl<Button>("PhotoBtn");
            var viewPhotoBtn = this.FindControl<Button>("ViewPhotoBtn");
            var searchBox = this.FindControl<TextBox>("SearchBox");
            var sortBox = this.FindControl<ComboBox>("SortBox");

            if (addBtn != null) addBtn.Click += AddClick;
            if (editBtn != null) editBtn.Click += EditClick;
            if (deleteBtn != null) deleteBtn.Click += DeleteClick;
            if (photoBtn != null) photoBtn.Click += PhotoClick;
            if (viewPhotoBtn != null) viewPhotoBtn.Click += ViewPhotoClick;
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
            _teachers.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"SELECT e.Id, e.FullName, p.Name as PositionName, e.Salary, d.Name as DepartmentName, e.Photo 
                                   FROM Employees e
                                   LEFT JOIN Positions p ON e.PositionId = p.Id
                                   LEFT JOIN Departments d ON e.DepartmentId = d.Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            _teachers.Add(new TeacherItem
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                PositionName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Salary = reader.GetDecimal(3),
                                DepartmentName = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Photo = reader.IsDBNull(5) ? null : (byte[])reader.GetValue(5)
                            });
                }
                _filtered = new ObservableCollection<TeacherItem>(_teachers);
                ApplySort();

                var grid = this.FindControl<DataGrid>("TeachersGrid");
                if (grid != null) grid.ItemsSource = _filtered;

                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"✅ Загружено преподавателей: {_teachers.Count}";
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void ApplySort()
        {
            var sortBox = this.FindControl<ComboBox>("SortBox");
            int idx = sortBox?.SelectedIndex ?? 0;
            var sorted = idx == 1 ? _filtered.OrderBy(t => t.FullName) :
                         idx == 2 ? _filtered.OrderByDescending(t => t.FullName) :
                         _filtered.OrderBy(t => t.Id);
            var grid = this.FindControl<DataGrid>("TeachersGrid");
            if (grid != null) grid.ItemsSource = new ObservableCollection<TeacherItem>(sorted);
        }

        private void PerformSearch(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                _filtered = new ObservableCollection<TeacherItem>(_teachers);
            else
                _filtered = new ObservableCollection<TeacherItem>(_teachers.Where(t =>
                    t.FullName.ToLower().Contains(text.ToLower()) ||
                    t.PositionName.ToLower().Contains(text.ToLower()) ||
                    t.DepartmentName.ToLower().Contains(text.ToLower())));
            ApplySort();

            var grid = this.FindControl<DataGrid>("TeachersGrid");
            if (grid != null) grid.ItemsSource = _filtered;

            var msg = this.FindControl<TextBlock>("MessageText");
            if (msg != null) msg.Text = $"🔍 Найдено: {_filtered.Count} из {_teachers.Count}";
        }

        private async void AddClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Добавление преподавателя",
                Width = 400,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var nameBox = new TextBox();
            stackPanel.Children.Add(nameBox);

            stackPanel.Children.Add(new TextBlock { Text = "Должность:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var posBox = new TextBox();
            stackPanel.Children.Add(posBox);

            stackPanel.Children.Add(new TextBlock { Text = "Зарплата:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var salaryBox = new TextBox();
            stackPanel.Children.Add(salaryBox);

            stackPanel.Children.Add(new TextBlock { Text = "Кафедра:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var deptBox = new TextBox();
            stackPanel.Children.Add(deptBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Green, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        int? positionId = null;
                        if (!string.IsNullOrWhiteSpace(posBox.Text))
                        {
                            string findPosSql = "SELECT Id FROM Positions WHERE Name = @Name";
                            using (SqlCommand findCmd = new SqlCommand(findPosSql, conn))
                            {
                                findCmd.Parameters.AddWithValue("@Name", posBox.Text);
                                var result = findCmd.ExecuteScalar();
                                if (result != null) positionId = Convert.ToInt32(result);
                            }
                        }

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

                        string sql = @"INSERT INTO Employees (FullName, PositionId, Salary, DepartmentId) 
                                       VALUES (@FullName, @PositionId, @Salary, @DepartmentId)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@FullName", nameBox.Text);
                            cmd.Parameters.AddWithValue("@PositionId", positionId.HasValue ? (object)positionId.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@Salary", decimal.Parse(salaryBox.Text));
                            cmd.Parameters.AddWithValue("@DepartmentId", deptId.HasValue ? (object)deptId.Value : DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    dialog.Close();
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = "✅ Преподаватель добавлен!";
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

        private async void EditClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("TeachersGrid");
            var selected = grid?.SelectedItem as TeacherItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите преподавателя!";
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование преподавателя",
                Width = 400,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var nameBox = new TextBox { Text = selected.FullName };
            stackPanel.Children.Add(nameBox);

            stackPanel.Children.Add(new TextBlock { Text = "Должность:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var posBox = new TextBox { Text = selected.PositionName };
            stackPanel.Children.Add(posBox);

            stackPanel.Children.Add(new TextBlock { Text = "Зарплата:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var salaryBox = new TextBox { Text = selected.Salary.ToString() };
            stackPanel.Children.Add(salaryBox);

            stackPanel.Children.Add(new TextBlock { Text = "Кафедра:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var deptBox = new TextBox { Text = selected.DepartmentName };
            stackPanel.Children.Add(deptBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Orange, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        int? positionId = null;
                        if (!string.IsNullOrWhiteSpace(posBox.Text))
                        {
                            string findPosSql = "SELECT Id FROM Positions WHERE Name = @Name";
                            using (SqlCommand findCmd = new SqlCommand(findPosSql, conn))
                            {
                                findCmd.Parameters.AddWithValue("@Name", posBox.Text);
                                var result = findCmd.ExecuteScalar();
                                if (result != null) positionId = Convert.ToInt32(result);
                            }
                        }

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

                        string sql = @"UPDATE Employees SET FullName=@FullName, PositionId=@PositionId, 
                                       Salary=@Salary, DepartmentId=@DepartmentId WHERE Id=@Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", selected.Id);
                            cmd.Parameters.AddWithValue("@FullName", nameBox.Text);
                            cmd.Parameters.AddWithValue("@PositionId", positionId.HasValue ? (object)positionId.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@Salary", decimal.Parse(salaryBox.Text));
                            cmd.Parameters.AddWithValue("@DepartmentId", deptId.HasValue ? (object)deptId.Value : DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    dialog.Close();
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = "✅ Преподаватель обновлен!";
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
            var grid = this.FindControl<DataGrid>("TeachersGrid");
            var selected = grid?.SelectedItem as TeacherItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите преподавателя!";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Employees WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"🗑 Удален: {selected.FullName}";
            }
            catch (Exception ex)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"Ошибка: {ex.Message}";
            }
        }

        private async void PhotoClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("TeachersGrid");
            var selected = grid?.SelectedItem as TeacherItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите преподавателя!";
                return;
            }

            var dialog = new OpenFileDialog();
            dialog.Title = "Выберите фото";
            dialog.Filters.Add(new FileDialogFilter { Name = "Images", Extensions = { "jpg", "png", "jpeg", "bmp" } });

            var result = await dialog.ShowAsync((Window)this.VisualRoot);
            if (result != null && result.Length > 0)
            {
                byte[] photoBytes = File.ReadAllBytes(result[0]);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Employees SET Photo = @Photo WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", selected.Id);
                        cmd.Parameters.AddWithValue("@Photo", photoBytes);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "✅ Фото добавлено!";
            }
        }

        private async void ViewPhotoClick(object? sender, RoutedEventArgs e)
        {
            var grid = this.FindControl<DataGrid>("TeachersGrid");
            var selected = grid?.SelectedItem as TeacherItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите преподавателя!";
                return;
            }

            if (selected.Photo == null || selected.Photo.Length == 0)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "❌ У преподавателя нет фото!";
                return;
            }

            var photoWindow = new Window
            {
                Title = $"Фото - {selected.FullName}",
                Width = 500,
                Height = 550,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            using var ms = new MemoryStream(selected.Photo);
            var bitmap = new Bitmap(ms);

            var image = new Image
            {
                Source = bitmap,
                Width = 450,
                Height = 450,
                Stretch = Avalonia.Media.Stretch.Uniform
            };

            var stackPanel = new StackPanel();
            stackPanel.Children.Add(image);

            var closeBtn = new Button
            {
                Content = "Закрыть",
                Background = Avalonia.Media.Brushes.Gray,
                Foreground = Avalonia.Media.Brushes.White,
                Width = 100,
                Height = 40,
                Margin = new Avalonia.Thickness(0, 20, 0, 0)
            };
            closeBtn.Click += (s, args) => photoWindow.Close();
            stackPanel.Children.Add(closeBtn);

            photoWindow.Content = stackPanel;
            await photoWindow.ShowDialog((Window)this.VisualRoot);
        }
    }

    public class TeacherItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string PositionName { get; set; } = "";
        public decimal Salary { get; set; }
        public string DepartmentName { get; set; } = "";
        public byte[]? Photo { get; set; }
    }
}