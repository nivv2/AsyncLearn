
using System.Windows.Input;

namespace ViewModels;

public class TaskItemViewModel : BaseViewModel
{
    private CancellationTokenSource _cts = new();

    private int _taskId;
    public int TaskId
    {
        get => _taskId;
        set
        {
            _taskId = value;
            OnPropertyChanged();
        }
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set
        {
            _progress = value;
            OnPropertyChanged();
        }
    }

    private string _statusText = "Waiting...";
    public string StatusText
    {
        get => _statusText;
        set
        {
            _statusText = value;
            OnPropertyChanged();
        }
    }

    private bool _isCancelEnabled = true;
    public bool IsCancelEnabled
    {
        get => _isCancelEnabled;
        set
        {
            _isCancelEnabled = value;
            OnPropertyChanged();
        }
    }

    public ICommand CancelCommand { get; }

    public TaskItemViewModel()
    {
        CancelCommand = new Command(CancelTask);
    }

    private void CancelTask()
    {
        if (!_cts.IsCancellationRequested)
        {
            _cts.Cancel();
            IsCancelEnabled = false;
        }
    }

    public async Task<bool> RunAsync()
    {
        try
        {
            StatusText = "Running...";

            for (int i = 1; i <= 100; i++)
            {
                if (_cts.IsCancellationRequested)
                {
                    StatusText = "Cancelled";
                    return false;
                }

                await Task.Delay(50);

                Progress = i / 100.0;
            }

            StatusText = "Completed";
            IsCancelEnabled = false;

            return true;
        }
        finally
        {
            _cts.Dispose();
        }
    }
}
