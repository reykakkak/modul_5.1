using System.Collections.ObjectModel;
using System.Windows;

namespace WpfTaskManager
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<TaskItem> Tasks { get; set; } = new ObservableCollection<TaskItem>();

        public MainWindow()
        {
            InitializeComponent();

            lbTasks.ItemsSource = Tasks;

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string taskText = txtTask.Text.Trim();
            if (!string.IsNullOrEmpty(taskText))
            {
                Tasks.Add(new TaskItem { Text = taskText, IsCompleted = false });
                txtTask.Clear();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Удаляем выбранные задачи
            for (int i = lbTasks.SelectedItems.Count - 1; i >= 0; i--)
            {
                Tasks.Remove((TaskItem)lbTasks.SelectedItems[i]);
            }
        }
    }

    public class TaskItem
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}