using Avalonia.Controls;
using System;
using System.Windows.Input;

namespace WPSKiller.Commands
{
    internal class ExitCommand : ICommand
    {
        private TrayIcon _trayIcon;
        public event EventHandler? CanExecuteChanged;

        public ExitCommand(TrayIcon trayIcon)
        {
            _trayIcon = trayIcon;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            // Theoretically not even needed since the thread is a
            // background thread
            var stopCommand = new StopKillerCommand();
            stopCommand.Execute(parameter);

            _trayIcon.Dispose();
            Environment.Exit(0);
        }
    }
}
