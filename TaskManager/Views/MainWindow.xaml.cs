using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TaskManager.AppData;
using TaskManager.Models;
using TaskManager.ViewModels;
using TaskManager.Views;

namespace TaskManager
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppConnect.tasksModel = new TasksEntities1();
            DataContext = new MainViewModel();
        }

        public void OpenTaskWindow(object sender, MouseButtonEventArgs e)
        {
            Task selectedTask = (Task)((ListView)sender).SelectedItem;

            if (selectedTask != null)
            {
                TaskWindow window = new TaskWindow(selectedTask);
                window.ShowDialog();
            }
        }

        private void AddTask(object sender, RoutedEventArgs e)
        {
            TaskWindow window = new TaskWindow();
            window.ShowDialog();


            var vm = (MainViewModel)DataContext;
            vm.LoadTasks();
        }
        private void DeleteTask(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)DataContext;
            var task = vm.SelectedTask;

            if (task == null)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            AppConnect.tasksModel.Task.Remove(task);
            AppConnect.tasksModel.SaveChanges();

            vm.LoadTasks();
        }
    }
}
