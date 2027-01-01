using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using _OCTOSTORE_MODERN.Models;
using _OCTOSTORE_MODERN.Services;

namespace _OCTOSTORE_MODERN
{
    public sealed partial class CollectionsPage : Page
    {
        private ObservableCollection<CollectionItem> _collections =
            new ObservableCollection<CollectionItem>();

        public CollectionsPage()
        {
            this.InitializeComponent();
            CollectionsGrid.ItemsSource = _collections;
            Loaded += CollectionsPage_Loaded;
        }

        private async void CollectionsPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                List<StoreApp> allApps = await StoreApi.GetAppsAsync();

                _collections.Clear();

                var groups = allApps
                    .Where(a => !string.IsNullOrWhiteSpace(a.Publisher))
                    .GroupBy(a => a.Publisher)
                    .OrderByDescending(g => g.Count())
                    .ThenBy(g => g.Key);

                foreach (var group in groups)
                {
                    List<StoreApp> items = group.Take(4).ToList();

                    CollectionItem ci = new CollectionItem();
                    ci.Name = group.Key;
                    ci.Count = group.Count();
                    ci.Icon1Url = items.Count > 0 ? items[0].IconUrl : null;
                    ci.Icon2Url = items.Count > 1 ? items[1].IconUrl : null;
                    ci.Icon3Url = items.Count > 2 ? items[2].IconUrl : null;
                    ci.Icon4Url = items.Count > 3 ? items[3].IconUrl : null;

                    _collections.Add(ci);
                }
            }
            catch (Exception ex)
            {
                MessageDialog dlg = new MessageDialog(ex.Message, "Collections error");
                dlg.ShowAsync();
            }
        }

        private void CollectionsGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            CollectionItem item = e.ClickedItem as CollectionItem;
            if (item != null)
            {
                Frame.Navigate(typeof(CollectionViewPage), item.Name);
            }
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
            else if (tag == "Collections") { }
            else if (tag == "Account") Frame.Navigate(typeof(AccountPage));
        }
    }
}