using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using TaskManager.AppData;
using TaskManager.Models;
using TaskManager.Views;

namespace TaskManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Task> tasks;

        public ObservableCollection<Task> Tasks
        {
            get => tasks;
            set
            {
                tasks = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tasks)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public Task SelectedTask { get; set; }

        public void LoadTasks()
        {
            Tasks = new ObservableCollection<Task>(
                AppConnect.tasksModel.Task.ToList()
            );
        }

        public MainViewModel()
        {
            Tasks = new ObservableCollection<Task>(
                AppConnect.tasksModel.Task.ToList()
            );
        }
    }
}
