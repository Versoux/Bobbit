// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

//AI Assisted

using Bobbit.Models;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Bobbit.Services
{
    public class SettingsService
    {
        private readonly string _settingsPath;
        public AppSettings CurrentSettings { get; private set; } = new AppSettings();
        private string Snapshot() => JsonSerializer.Serialize(CurrentSettings, new JsonSerializerOptions { WriteIndented = true });


        public SettingsService()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            string folder = Path.Combine(appData, "Bobbit");

            Directory.CreateDirectory(folder);

            _settingsPath = Path.Combine(folder, "settings.json");
        }

        public async Task SaveAsync()
        {
            byte[] encrypted = Encrypt(Snapshot());
            await File.WriteAllBytesAsync(_settingsPath, encrypted);

            //LogService.LogDebug("Settings Saved.", this);
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(_settingsPath))
                {
                    LogService.LogDebug("Settings not found. Creating new settings file...", this);
                    CurrentSettings = new AppSettings();
                    return;
                }

                byte[] encrypted = File.ReadAllBytes(_settingsPath);
                string json = Decrypt(encrypted);
                CurrentSettings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();

                LogService.LogInformation("Settings loaded.", this);
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to load settings.", this);
                CurrentSettings = new AppSettings();
            }
        }

        private static byte[] Encrypt(string json)
        {
            byte[] data = Encoding.UTF8.GetBytes(json);

            return ProtectedData.Protect(data, DataProtectionScope.CurrentUser);
        }

        private static string Decrypt(byte[] encryptedJson)
        {
            byte[] data = ProtectedData.Unprotect(encryptedJson, DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(data);
        }

    }
}
