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
    public sealed partial class CategoriesPage : Page
    {
        private List<StoreApp> _allApps = new List<StoreApp>();
        private ObservableCollection<string> _categories =
            new ObservableCollection<string>();

        public CategoriesPage()
        {
            this.InitializeComponent();
            CategoryGrid.ItemsSource = _categories;
            Loaded += CategoriesPage_Loaded;
        }

        private async void CategoriesPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _allApps = await StoreApi.GetAppsAsync();

                _categories.Clear();

                // Use the real Category field from the API
                var distinct = _allApps
                    .Where(a => !string.IsNullOrWhiteSpace(a.Category))
                    .Select(a => a.Category)
                    .Distinct()
                    .OrderBy(c => c);

                foreach (string c in distinct)
                    _categories.Add(c);
            }
            catch (Exception ex)
            {
                MessageDialog dlg = new MessageDialog(ex.Message, "Categories error");
                dlg.ShowAsync();
            }
        }

        private void CategoryGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            string category = e.ClickedItem as string;
            if (category == null) return;

            var filtered = _allApps
                .Where(a => a.Category == category)
                .ToList();

            CategoryAppsGrid.ItemsSource = filtered;
        }

        private void CategoryAppsGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            StoreApp app = e.ClickedItem as StoreApp;
            if (app != null)
                Frame.Navigate(typeof(PDP), app.Id);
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
            else if (tag == "Categories") { }
            else if (tag == "Collections") Frame.Navigate(typeof(CollectionsPage));
            else if (tag == "Account") Frame.Navigate(typeof(AccountPage));
        }
    }
}