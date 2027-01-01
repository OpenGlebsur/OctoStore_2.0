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
    public sealed partial class TopChartsPage : Page
    {
        public ObservableCollection<StoreApp> ChartApps { get; private set; }

        private List<StoreApp> _allApps = new List<StoreApp>();
        private string _searchQuery = "";
        private string _sortMode = "Featured";
        private bool _loaded;

        public TopChartsPage()
        {
            this.InitializeComponent();

            ChartApps = new ObservableCollection<StoreApp>();
            ChartsGrid.ItemsSource = ChartApps;

            Loaded += TopChartsPage_Loaded;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _searchQuery = (e.Parameter as string) ?? "";
        }

        private async void TopChartsPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_loaded) return;
            _loaded = true;

            try
            {
                _allApps = await StoreApi.GetAppsAsync();
                ApplyList();
            }
            catch (Exception ex)
            {
                MessageDialog dlg = new MessageDialog(
                    ex.Message, "Top charts error");
                dlg.ShowAsync();
            }
        }

        private void ApplyList()
        {
            IEnumerable<StoreApp> source = _allApps;

            string q = (_searchQuery ?? "").Trim();

            if (q.Length > 0)
            {
                source = source.Where(a =>
                    Contains(a.Name, q) ||
                    Contains(a.Description, q) ||
                    Contains(a.Publisher, q) ||
                    Contains(a.Category, q));
            }

            IEnumerable<StoreApp> ordered;

            if (_sortMode == "Name")
            {
                ordered = source
                    .OrderBy(a => a.Name ?? "");
            }
            else if (_sortMode == "Category")
            {
                ordered = source
                    .OrderBy(a => a.Category ?? "")
                    .ThenBy(a => a.Name ?? "");
            }
            else
            {
                // Default: Featured first, then alphabetical
                ordered = source
                    .OrderByDescending(a => a.Featured)
                    .ThenBy(a => a.Name ?? "");
            }

            ChartApps.Clear();
            foreach (StoreApp app in ordered)
                ChartApps.Add(app);
        }

        private static bool Contains(string value, string query)
        {
            return !string.IsNullOrEmpty(value) &&
                   value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void ChartsGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            StoreApp app = e.ClickedItem as StoreApp;
            if (app != null)
                Frame.Navigate(typeof(PDP), app.Id);
        }

        // ---------------------------------------------------------
        // Search box (if you add one to TopChartsPage.xaml)
        // ---------------------------------------------------------
        private void SearchBox_QuerySubmitted(
            SearchBox sender,
            SearchBoxQuerySubmittedEventArgs args)
        {
            _searchQuery = (args.QueryText ?? "").Trim();
            ApplyList();
        }

        // ---------------------------------------------------------
        // Sort switcher — call from buttons in TopChartsPage.xaml
        // ---------------------------------------------------------
        private void Sort_Featured_Click(object sender, RoutedEventArgs e)
        {
            _sortMode = "Featured";
            ApplyList();
        }

        private void Sort_Name_Click(object sender, RoutedEventArgs e)
        {
            _sortMode = "Name";
            ApplyList();
        }

        private void Sort_Category_Click(object sender, RoutedEventArgs e)
        {
            _sortMode = "Category";
            ApplyList();
        }

        // ---------------------------------------------------------
        // Back + top-bar navigation
        // ---------------------------------------------------------
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(MainPage));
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
            else if (tag == "TopCharts") { /* already here */ }
            else if (tag == "Categories") Frame.Navigate(typeof(CategoriesPage));
            else if (tag == "Collections") Frame.Navigate(typeof(CollectionsPage));
            else if (tag == "Account") Frame.Navigate(typeof(AccountPage));
        }
    }
}