// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.Models.Interfaces
{
    public interface INotificationService
    {
        void Info(string title, string message, int seconds = 3);
        void Warning(string title, string message, int seconds = 3);
        void Error(string title, string message, int seconds = 3);
        void Success(string title, string message, int seconds = 3);
    }

    public class NotificationService : INotificationService
    {
        private readonly ISnackbarService _snackbar;
        public NotificationService(ISnackbarService snackbar) => _snackbar = snackbar;

        public void Info(string title, string message, int seconds = 3) => _snackbar.Show(title, message, ControlAppearance.Info, new SymbolIcon(SymbolRegular.Info20), TimeSpan.FromSeconds(seconds));
        public void Warning(string title, string message, int seconds = 3) => _snackbar.Show(title, message, ControlAppearance.Caution, new SymbolIcon(SymbolRegular.Warning20), TimeSpan.FromSeconds(seconds));
        public void Error(string title, string message, int seconds = 3) => _snackbar.Show(title, message, ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Dismiss20), TimeSpan.FromSeconds(seconds));
        public void Success(string title, string message, int seconds = 3) => _snackbar.Show(title, message, ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark20), TimeSpan.FromSeconds(seconds));
    }
}
