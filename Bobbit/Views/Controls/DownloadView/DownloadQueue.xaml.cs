using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Bobbit.Services;
using Bobbit.ViewModels;

namespace Bobbit.Views.Controls.DownloadView
{
    /// <summary>
    /// Interaction logic for DownloadQueue.xaml
    /// </summary>
    public partial class DownloadQueue : UserControl
    {
        public DownloadQueue()
        {
            InitializeComponent();
        }

        private void ListView_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("UniformResourceLocator") ||
                e.Data.GetDataPresent(DataFormats.Text) ||
                e.Data.GetDataPresent(DataFormats.UnicodeText))
            {
                e.Effects = DragDropEffects.Link;
            }
            else
                e.Effects = DragDropEffects.None;

            e.Handled = true;
        }

        private void ListView_Drop(object sender, DragEventArgs e)
        {
            string droppedUrl = string.Empty;

            try
            {
                if (e.Data.GetDataPresent("UniformResourceLocator"))
                {
                    object urlData = e.Data.GetData("UniformResourceLocator");

                    if (urlData is MemoryStream stream)
                    {
                        using (StreamReader reader = new StreamReader(stream, Encoding.ASCII))
                        {
                            droppedUrl = reader.ReadToEnd().Split('\0')[0].Trim(); // remove null terminating chars

                            if (DataContext is DownloadViewModel vm && droppedUrl != null)
                            {
                                if (vm.QueueDownload.CanExecute(droppedUrl))
                                {
                                    vm.Url = droppedUrl;
                                    vm.QueueDownload.Execute(droppedUrl);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to load dropped url", this);
            }
        }
    }
}
