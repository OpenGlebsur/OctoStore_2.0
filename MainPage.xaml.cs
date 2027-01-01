using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using _OCTOSTORE_MODERN.Models;
using _OCTOSTORE_MODERN.Services;

namespace _OCTOSTORE_MODERN
{
    public sealed partial class MainPage : Page
    {
        public ObservableCollection<StoreApp> Featured { get; private set; }
        public ObservableCollection<StoreApp> Apps { get; private set; }
        public ObservableCollection<CollectionItem> Collections { get; private set; }

        private List<StoreApp> _allApps = new List<StoreApp>();
        private bool _loaded;

        public MainPage()
        {
            this.InitializeComponent();

            Featured = new ObservableCollection<StoreApp>();
            Apps = new ObservableCollection<StoreApp>();
            Collections = new ObservableCollection<CollectionItem>();

            DataContext = this;
            Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_loaded) return;
            _loaded = true;

            await LoadAppsAsync();
        }

        private async Task LoadAppsAsync()
        {
            try
            {
                _allApps = await StoreApi.GetAppsAsync();

                Featured.Clear();
                foreach (StoreApp app in _allApps.Where(a => a.Featured).Take(8))
                    Featured.Add(app);

                BuildCollections();
                ApplyFilter(string.Empty);
            }
            catch (Exception ex)
            {
                await new MessageDialog(ex.Message, "Could not load the store").ShowAsync();
            }
        }

        private void BuildCollections()
        {
            Collections.Clear();

            var groups = _allApps
                .Where(a => !string.IsNullOrWhiteSpace(a.Publisher))
                .GroupBy(a => a.Publisher)
                .Where(g => g.Count() >= 2)
                .Take(8);

            foreach (var group in groups)
            {
                List<StoreApp> items = group.Take(4).ToList();

                CollectionItem ci = new CollectionItem();
                ci.Name = group.Key;
                ci.Icon1Url = items.Count > 0 ? items[0].IconUrl : null;
                ci.Icon2Url = items.Count > 1 ? items[1].IconUrl : null;
                ci.Icon3Url = items.Count > 2 ? items[2].IconUrl : null;
                ci.Icon4Url = items.Count > 3 ? items[3].IconUrl : null;

                Collections.Add(ci);
            }
        }

        private void SearchBox_QuerySubmitted(
            SearchBox sender,
            SearchBoxQuerySubmittedEventArgs args)
        {
            ApplyFilter(args.QueryText);
        }

        private void ApplyFilter(string query)
        {
            if (Apps == null) return;

            query = (query ?? string.Empty).Trim();
            Apps.Clear();

            IEnumerable<StoreApp> filtered = _allApps;

            if (query.Length > 0)
            {
                filtered = filtered.Where(a =>
                    Contains(a.Name, query) ||
                    Contains(a.Description, query) ||
                    Contains(a.Publisher, query) ||
                    Contains(a.Category, query));
            }

            int limit = query.Length == 0 ? 6 : 12;

            foreach (StoreApp app in filtered.Take(limit))
                Apps.Add(app);
        }

        private static bool Contains(string value, string query)
        {
            return !string.IsNullOrEmpty(value) &&
                   value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void AppGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            StoreApp app = e.ClickedItem as StoreApp;
            if (app != null)
                Frame.Navigate(typeof(PDP), app.Id);
        }

        private void CollectionGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            CollectionItem item = e.ClickedItem as CollectionItem;
            if (item != null)
                Frame.Navigate(typeof(CollectionsPage), item.Name);
        }

        private void Nav_Tapped(object sender, TappedRoutedEventArgs e)
        {
            TextBlock tb = sender as TextBlock;
            if (tb == null) return;

            string tag = tb.Tag as string;

            if (tag == "Home")
            {
                // already here
            }
            else if (tag == "TopCharts") Frame.Navigate(typeof(TopChartsPage));
            else if (tag == "Categories") Frame.Navigate(typeof(CategoriesPage));
            else if (tag == "Collections") Frame.Navigate(typeof(CollectionsPage));
            else if (tag == "Account") Frame.Navigate(typeof(AccountPage));
        }
    }
}