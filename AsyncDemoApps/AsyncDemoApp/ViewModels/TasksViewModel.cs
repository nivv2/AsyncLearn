
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ViewModels;

public class TasksViewModel : BaseViewModel
{
    private int _taskCounter = 0;
    private int _completedTasksCount = 0;

    public ObservableCollection<TaskItemViewModel> Tasks { get; } = new();

    public int CompletedTasksCount
    {
        get => _completedTasksCount;
        set
        {
            _completedTasksCount = value;
            OnPropertyChanged();
        }
    }

    public ICommand StartTaskCommand { get; }
    public ICommand ClearAllCommand { get; }

    public TasksViewModel()
    {
        StartTaskCommand = new Command(async () => await StartNewTaskAsync());

        ClearAllCommand = new Command(async () => await ClearAllAsync());
    }

    private async Task StartNewTaskAsync()
    {
        _taskCounter++;

        var newTask = new TaskItemViewModel
        {
            TaskId = _taskCounter
        };

        Tasks.Add(newTask);

        bool completed = await newTask.RunAsync();

        if (completed)
        {
            CompletedTasksCount++;
        }
    }

    private async Task ClearAllAsync()
    {
        bool answer = await ShowConfirmAsync(
            "Clear Tasks",
            "Are you sure you want to clear all tasks?",
            "Yes",
            "No");

        if (answer)
        {
            Tasks.Clear();
        }
    }
}
