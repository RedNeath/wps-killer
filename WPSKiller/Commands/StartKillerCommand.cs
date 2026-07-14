using System;
using System.Windows.Input;

namespace WPSKiller.Commands
{
    internal class StartKillerCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter == null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }

            var commandParameter = (CommandParameter)parameter;
            if (commandParameter.KillerThread.IsAlive())
            {
                return; // Already running
            }

            // Might fail at restart if the thread class doesn't allow
            // starting again a thread that stopped.
            commandParameter.KillerThread.Start();
        }
    }
}
