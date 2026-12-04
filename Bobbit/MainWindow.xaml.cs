using System.Diagnostics;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Bobbit.Models.Enums;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Bobbit.ViewModels;

namespace Bobbit
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FluentWindow
    {
        private readonly IContentDialogService dialogService = new ContentDialogService();
        private SettingsService settingsService = new SettingsService();
        private ISnackbarService snackbarService = new SnackbarService();
        private INotificationService notificationService;

        public MainWindow()
        {  
            settingsService.Load();

            ApplyTheme(); // load theme before window opens

            InitializeComponent();
            notificationService = new NotificationService(snackbarService);
            snackbarService.SetSnackbarPresenter(RootSnackbarPresenter);
            dialogService.SetDialogHost(RootContentDialogHost);
            DataContext = new MainWindowViewModel(settingsService, notificationService, dialogService);
        }

        private void ApplyTheme()
        {
            ApplicationTheme theme;
            string userTheme = settingsService.CurrentSettings.Appearance.Theme;
            var color = (Color)ColorConverter.ConvertFromString($"#{settingsService.CurrentSettings.Appearance.CustomAccentColor.Substring(1, 6)}");

            if (userTheme == "System")
            {
                ApplicationThemeManager.ApplySystemTheme();
                theme = ApplicationThemeManager.GetAppTheme();
            }

            else if (userTheme == "Light")
            {
                ApplicationThemeManager.Apply(ApplicationTheme.Light);
                theme = ApplicationThemeManager.GetAppTheme();
            }

            else if (userTheme == "Dark")
            {
                ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                theme = ApplicationThemeManager.GetAppTheme();
            }
            else { return; }

            if (settingsService.CurrentSettings.Appearance.UseCustomAccentColor)
                ApplicationAccentColorManager.Apply(color, theme);
            else
                ApplicationAccentColorManager.ApplySystemAccent();
        }
    }
}