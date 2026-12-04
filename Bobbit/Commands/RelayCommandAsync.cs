// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

//AI Assisted

using System.Windows.Input;

namespace Bobbit.Commands
{
    public class RelayCommandAsync : ICommand
    {
        private readonly Func<object?, Task> _execute;

        public RelayCommandAsync(Func<object?, Task> execute)
        {
            _execute = execute;
        }

        public bool CanExecute(object? parameter) => true;

        public async void Execute(object? parameter)
        {
            await _execute(parameter);
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
