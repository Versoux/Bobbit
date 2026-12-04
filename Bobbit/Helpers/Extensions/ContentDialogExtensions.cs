// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.Helpers.Extensions
{
    public static class ContentDialogExtensions
    {
        public static async Task<ContentDialogResult> ConfirmResetAsync(this IContentDialogService dialogService)
        {
            return await dialogService.ShowAsync(new ContentDialog
            {
                Title = "Are you sure?",
                Content = "This cannot be undone",
                PrimaryButtonText = "Reset",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
            }, CancellationToken.None);
        }
    }
}
