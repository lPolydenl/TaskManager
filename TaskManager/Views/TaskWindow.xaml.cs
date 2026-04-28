using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TaskManager.AppData;
using TaskManager.Models;

namespace TaskManager.Views
{
    /// <summary>
    /// Логика взаимодействия для TaskWindow.xaml
    /// </summary>
    public partial class TaskWindow : Window
    {
        private bool isNew;
        private Task task;

        public TaskWindow()
        {
            InitializeComponent();

            task = new Task();
            DataContext = task;

            isNew = true;

            LoadCombos();
        }

        public TaskWindow(Task existingTask)
        {
            InitializeComponent();

            task = existingTask;
            DataContext = task;

            isNew = false;

            LoadCombos();
        }

        private void LoadCombos()
        {
            PriorityBox.ItemsSource = AppConnect.tasksModel.Priority.ToList();
            StatusBox.ItemsSource = AppConnect.tasksModel.Status.ToList();
        }
        private void Save(object sender, RoutedEventArgs e)
        {
            if (isNew)
            {
                AppConnect.tasksModel.Task.Add(task);
            }

            AppConnect.tasksModel.SaveChanges();
            Close();

            
        }
    }
}
