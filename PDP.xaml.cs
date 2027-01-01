using System;
using System.Linq;
using System.Threading;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;
using _OCTOSTORE_MODERN.Models;
using _OCTOSTORE_MODERN.Services;

namespace _OCTOSTORE_MODERN
{
    public sealed partial class PDP : Page
    {
        public PDP()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            string appId = e.Parameter as string;
            if (appId == null) return;

            try
            {
                var apps = await StoreApi.GetAppsAsync();
                StoreApp app = apps.FirstOrDefault(a => a.Id == appId);
                DataContext = app;

                if (app == null)
                    StatusText.Text = "App not found.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Could not load app: " + ex.Message;
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(MainPage));
        }

        private async void Install_Click(object sender, RoutedEventArgs e)
        {
            StoreApp app = DataContext as StoreApp;
            if (app == null)
            {
                StatusText.Text = "No app selected.";
                return;
            }

            InstallButton.IsEnabled = false;
            ProgressBar.Visibility = Visibility.Visible;
            ProgressBar.Value = 0;
            StatusText.Text = "Starting download...";

            var progress = new Progress<DownloadProgress>(delegate (DownloadProgress p)
            {
                ProgressBar.Value = p.Percent;
                StatusText.Text = "Downloading " + p.Percent.ToString("0") + "%";
            });

            try
            {
                Windows.Storage.StorageFile file =
                    await DownloadService.DownloadAsync(app, progress, CancellationToken.None);

                StatusText.Text = "Download complete. Installing...";

                await DownloadService.InstallAsync(file);

                StatusText.Text = "Done. Follow any Windows installer prompts.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Install failed: " + ex.Message;
            }
            finally
            {
                InstallButton.IsEnabled = true;
                ProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private void Nav_Tapped(object sender, TappedRoutedEventArgs e)
        {
            TextBlock tb = sender as TextBlock;
            if (tb == null) return;
            string tag = tb.Tag as string;

            if (tag == "Home")
            {
                Frame.Navigate(typeof(MainPage));
                Frame.BackStack.Clear();
            }
            else if (tag == "TopCharts") Frame.Navigate(typeof(TopChartsPage));
            else if (tag == "Categories") Frame.Navigate(typeof(CategoriesPage));
            else if (tag == "Collections") Frame.Navigate(typeof(CollectionsPage));
            else if (tag == "Account") Frame.Navigate(typeof(AccountPage));
        }
    }
}