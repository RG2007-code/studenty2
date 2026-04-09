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
    public partial class StudentsView : UserControl
    {
        private ObservableCollection<StudentItem> _students = new();
        private ObservableCollection<StudentItem> _filtered = new();
        private string connectionString = "Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public StudentsView()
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
            _students.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Id, RegNumber, Number, FullName, GroupName, YearOfStudy, Photo FROM Students";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            _students.Add(new StudentItem
                            {
                                Id = reader.GetInt32(0),
                                RegNumber = reader.GetInt32(1),
                                Number = reader.GetString(2),
                                FullName = reader.GetString(3),
                                GroupName = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                YearOfStudy = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                                Photo = reader.IsDBNull(6) ? null : (byte[])reader.GetValue(6)
                            });
                }
                _filtered = new ObservableCollection<StudentItem>(_students);
                ApplySort();

                var grid = this.FindControl<DataGrid>("DataGrid");
                if (grid != null) grid.ItemsSource = _filtered;

                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = $"✅ Загружено студентов: {_students.Count}";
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
            var sorted = idx == 1 ? _filtered.OrderBy(s => s.FullName) :
                         idx == 2 ? _filtered.OrderByDescending(s => s.FullName) :
                         _filtered.OrderBy(s => s.Id);
            var grid = this.FindControl<DataGrid>("DataGrid");
            if (grid != null) grid.ItemsSource = new ObservableCollection<StudentItem>(sorted);
        }

        private void PerformSearch(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                _filtered = new ObservableCollection<StudentItem>(_students);
            else
                _filtered = new ObservableCollection<StudentItem>(_students.Where(s =>
                    s.FullName.ToLower().Contains(text.ToLower()) ||
                    s.Number.ToLower().Contains(text.ToLower()) ||
                    s.GroupName.ToLower().Contains(text.ToLower()) ||
                    s.RegNumber.ToString().Contains(text)));
            ApplySort();

            var grid = this.FindControl<DataGrid>("DataGrid");
            if (grid != null) grid.ItemsSource = _filtered;

            var msg = this.FindControl<TextBlock>("MessageText");
            if (msg != null) msg.Text = $"🔍 Найдено: {_filtered.Count} из {_students.Count}";
        }

        private async void AddClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Добавление студента",
                Width = 400,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var nameBox = new TextBox();
            stackPanel.Children.Add(nameBox);

            stackPanel.Children.Add(new TextBlock { Text = "Номер зачетки:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var regBox = new TextBox();
            stackPanel.Children.Add(regBox);

            stackPanel.Children.Add(new TextBlock { Text = "Специальность:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var numberBox = new TextBox();
            stackPanel.Children.Add(numberBox);

            stackPanel.Children.Add(new TextBlock { Text = "Группа:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var groupBox = new TextBox();
            stackPanel.Children.Add(groupBox);

            stackPanel.Children.Add(new TextBlock { Text = "Курс:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var yearBox = new TextBox();
            stackPanel.Children.Add(yearBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Green, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = @"INSERT INTO Students (RegNumber, Number, FullName, GroupName, YearOfStudy) 
                                       VALUES (@RegNumber, @Number, @FullName, @GroupName, @YearOfStudy)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@RegNumber", int.Parse(regBox.Text));
                            cmd.Parameters.AddWithValue("@Number", numberBox.Text);
                            cmd.Parameters.AddWithValue("@FullName", nameBox.Text);
                            cmd.Parameters.AddWithValue("@GroupName", groupBox.Text);
                            cmd.Parameters.AddWithValue("@YearOfStudy", int.Parse(yearBox.Text));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    dialog.Close();
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = "✅ Студент добавлен!";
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
            var grid = this.FindControl<DataGrid>("DataGrid");
            var selected = grid?.SelectedItem as StudentItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите студента!";
                return;
            }

            var dialog = new Window
            {
                Title = "Редактирование студента",
                Width = 400,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            stackPanel.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var nameBox = new TextBox { Text = selected.FullName };
            stackPanel.Children.Add(nameBox);

            stackPanel.Children.Add(new TextBlock { Text = "Номер зачетки:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var regBox = new TextBox { Text = selected.RegNumber.ToString() };
            stackPanel.Children.Add(regBox);

            stackPanel.Children.Add(new TextBlock { Text = "Специальность:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var numberBox = new TextBox { Text = selected.Number };
            stackPanel.Children.Add(numberBox);

            stackPanel.Children.Add(new TextBlock { Text = "Группа:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var groupBox = new TextBox { Text = selected.GroupName };
            stackPanel.Children.Add(groupBox);

            stackPanel.Children.Add(new TextBlock { Text = "Курс:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var yearBox = new TextBox { Text = selected.YearOfStudy.ToString() };
            stackPanel.Children.Add(yearBox);

            var saveBtn = new Button { Content = "Сохранить", Background = Avalonia.Media.Brushes.Orange, Foreground = Avalonia.Media.Brushes.White };
            saveBtn.Click += async (s, args) =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = @"UPDATE Students SET RegNumber=@RegNumber, Number=@Number, FullName=@FullName, 
                                       GroupName=@GroupName, YearOfStudy=@YearOfStudy WHERE Id=@Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", selected.Id);
                            cmd.Parameters.AddWithValue("@RegNumber", int.Parse(regBox.Text));
                            cmd.Parameters.AddWithValue("@Number", numberBox.Text);
                            cmd.Parameters.AddWithValue("@FullName", nameBox.Text);
                            cmd.Parameters.AddWithValue("@GroupName", groupBox.Text);
                            cmd.Parameters.AddWithValue("@YearOfStudy", int.Parse(yearBox.Text));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    dialog.Close();
                    var msg = this.FindControl<TextBlock>("MessageText");
                    if (msg != null) msg.Text = "✅ Студент обновлен!";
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
            var grid = this.FindControl<DataGrid>("DataGrid");
            var selected = grid?.SelectedItem as StudentItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите студента!";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Students WHERE Id = @Id";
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
            var grid = this.FindControl<DataGrid>("DataGrid");
            var selected = grid?.SelectedItem as StudentItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите студента!";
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
                    string sql = "UPDATE Students SET Photo = @Photo WHERE Id = @Id";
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
            var grid = this.FindControl<DataGrid>("DataGrid");
            var selected = grid?.SelectedItem as StudentItem;
            if (selected == null)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "⚠️ Выберите студента!";
                return;
            }

            if (selected.Photo == null || selected.Photo.Length == 0)
            {
                var msg = this.FindControl<TextBlock>("MessageText");
                if (msg != null) msg.Text = "❌ У студента нет фото!";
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

    public class StudentItem
    {
        public int Id { get; set; }
        public int RegNumber { get; set; }
        public string Number { get; set; } = "";
        public string FullName { get; set; } = "";
        public string GroupName { get; set; } = "";
        public int YearOfStudy { get; set; }
        public byte[]? Photo { get; set; }
    }
}