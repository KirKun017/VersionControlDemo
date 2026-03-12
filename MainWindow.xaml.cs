using System.Windows;

namespace VersionControlDemo
{
    public partial class MainWindow : Window
    {
        private int _taskCount = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string taskText = TaskInputBox.Text.Trim();

            if (string.IsNullOrEmpty(taskText))
            {
            }
            StatusLabel.Text = "Ошибка: введите текст задачи!";
            StatusLabel.Foreground = System.Windows.Media.Brushes.Red;
            return;
            _taskCount++;
            TaskListBox.Items.Add($"{_taskCount}. {taskText}");
            TaskInputBox.Clear();
            TaskInputBox.Focus();
            StatusLabel.Text = $"Добавлена задача #{_taskCount}";
            StatusLabel.Foreground = System.Windows.Media.Brushes.Green;
        }
    }
}