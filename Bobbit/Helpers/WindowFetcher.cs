// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

//AI Generated

using System.IO;
using System.Runtime.InteropServices;

namespace Bobbit.Helpers
{
    public class WindowFetcher
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;

        public static bool OpenExistingWindow(string folderPath)
        {
            Type? shellType = Type.GetTypeFromProgID("Shell.Application");

            if (shellType is null)
                return false;

            dynamic? shell = Activator.CreateInstance(shellType);

            if (shell is null)
                return false;

            try
            {
                string targetPath = Path.GetFullPath(folderPath).TrimEnd(Path.DirectorySeparatorChar);

                foreach (dynamic window in shell.Windows())
                {
                    try
                    {
                        string locationUrl = window.LocationURL;

                        if (!Uri.TryCreate(locationUrl, UriKind.Absolute, out Uri? uri) || !uri.IsFile)
                            continue;

                        string currentPath = Path.GetFullPath(uri.LocalPath).TrimEnd(Path.DirectorySeparatorChar);

                        if (string.Equals( targetPath, currentPath,StringComparison.OrdinalIgnoreCase))
                        {
                            IntPtr handle = new((long)window.HWND);

                            ShowWindow(handle, SW_RESTORE);
                            SetForegroundWindow(handle);

                            return true;
                        }
                    }
                    catch
                    {
                        // skip Explorer windows that cannot be inspected
                    }
                }
            }
            finally
            {
                Marshal.FinalReleaseComObject(shell);
            }

            return false;
        }
    }
}
