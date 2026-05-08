using System.Windows.Input;
using WpfApplication = global::System.Windows.Application;

namespace InnovateTaskManagerApp.Application.Commands
{
    public class AsyncDelegateCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;

        public AsyncDelegateCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return !_isExecuting && (_canExecute?.Invoke() ?? true);
        }

        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            try
            {
                _isExecuting = true;
                RaiseCanExecuteChanged();
                await _execute();
            }
            finally
            {
                _isExecuting = false;
                RaiseCanExecuteChanged();
            }
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            if (WpfApplication.Current?.Dispatcher == null)
            {
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (WpfApplication.Current.Dispatcher.CheckAccess())
            {
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            WpfApplication.Current.Dispatcher.Invoke(() =>
                CanExecuteChanged?.Invoke(this, EventArgs.Empty));
        }
    }
}