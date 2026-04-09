using Avalonia.Controls;
using System.Threading.Tasks;

namespace studenty2
{
    public static class MessageBox
    {
        public static async Task<MessageBoxResult> Show(Window parent, string text, string title, MessageBoxButtons buttons)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
            stackPanel.Children.Add(new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap });

            var buttonPanel = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };

            var result = MessageBoxResult.None;

            if (buttons == MessageBoxButtons.YesNo)
            {
                var yesBtn = new Button { Content = "Да", Width = 60 };
                yesBtn.Click += (s, e) => { result = MessageBoxResult.Yes; dialog.Close(); };
                var noBtn = new Button { Content = "Нет", Width = 60 };
                noBtn.Click += (s, e) => { result = MessageBoxResult.No; dialog.Close(); };
                buttonPanel.Children.Add(yesBtn);
                buttonPanel.Children.Add(noBtn);
            }
            else
            {
                var okBtn = new Button { Content = "OK", Width = 60 };
                okBtn.Click += (s, e) => { result = MessageBoxResult.Ok; dialog.Close(); };
                buttonPanel.Children.Add(okBtn);
            }

            stackPanel.Children.Add(buttonPanel);
            dialog.Content = stackPanel;

            await dialog.ShowDialog(parent);
            return result;
        }
    }

    public enum MessageBoxResult
    {
        None, Ok, Yes, No
    }

    public enum MessageBoxButtons
    {
        OK, YesNo
    }
}