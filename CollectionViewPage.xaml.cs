using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;
using _OCTOSTORE_MODERN.Models;
using _OCTOSTORE_MODERN.Services;

namespace _OCTOSTORE_MODERN
{
    public sealed partial class CollectionViewPage : Page
    {
        public ObservableCollection<StoreApp> CollectionApps { get; private set; }
        private string _publisherName = "";

        public CollectionViewPage()
        {
            this.InitializeComponent();

            CollectionApps = new ObservableCollection<StoreApp>();
            CollectionAppsGrid.ItemsSource = CollectionApps;

            Loaded += CollectionViewPage_Loaded;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _publisherName = (e.Parameter as string) ?? "";
            PublisherTitleText.Text = string.IsNullOrEmpty(_publisherName)
                ? "Collection"
                : _publisherName;
        }

        private async void CollectionViewPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                List<StoreApp> allApps = await StoreApi.GetAppsAsync();

                var filtered = allApps
                    .Where(a => a.Publisher == _publisherName)
                    .OrderBy(a => a.Name)
                    .ToList();

                CollectionApps.Clear();
                foreach (StoreApp app in filtered)
                    CollectionApps.Add(app);

                PublisherSubtitleText.Text = filtered.Count + " app" +
                    (filtered.Count == 1 ? "" : "s") +
                    " published by " + _publisherName;
            }
            catch (Exception ex)
            {
                MessageDialog dlg = new MessageDialog(ex.Message, "Collection error");
                dlg.ShowAsync();
            }
        }

        private void CollectionAppsGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            StoreApp app = e.ClickedItem as StoreApp;
            if (app != null)
                Frame.Navigate(typeof(PDP), app.Id);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(CollectionsPage));
        }

        private void SearchBox_QuerySubmitted(
            SearchBox sender,
            SearchBoxQuerySubmittedEventArgs args)
        {
            string query = (args.QueryText ?? "").Trim();
            Frame.Navigate(typeof(TopChartsPage), query);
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