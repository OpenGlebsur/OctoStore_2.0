using System;
using System.IO;
using System.Net.Http;
using Windows.Management.Deployment;
using Windows.Storage;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace _OCTOSTORE_MODERN
{
    public sealed partial class PDP : Page
    {
        // URL di esempio per il download dell'appx (sostituisci con il link reale del tuo server)
        private const string AppxDownloadUrl = "https://example.com";
        private const string LocalFileName = "viber_temp_install.appx";

        public PDP()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Gestisce il click sul pulsante "Install"
        /// </summary>
        private async void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            // Disabilitiamo il pulsante per evitare click multipli durante l'operazione
            var installButton = sender as Button;
            if (installButton != null) installButton.IsEnabled = false;

            try
            {
                // FASE 1: Notifica inizio download
                await ShowMessageAsync("Download iniziato. Il file verrà salvato nella cartella Immagini...");

                // FASE 2: Download del file nella cartella Pictures
                StorageFolder picturesFolder = KnownFolders.PicturesLibrary;
                StorageFile targetFile = await picturesFolder.CreateFileAsync(LocalFileName, CreationCollisionOption.ReplaceExisting);

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(AppxDownloadUrl, HttpCompletionOption.ResponseHeadersRead);
                    response.EnsureSuccessStatusCode();

                    using (var stream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = await targetFile.OpenStreamForWriteAsync())
                    {
                        await stream.CopyToAsync(fileStream);
                    }
                }

                // FASE 3: Notifica inizio installazione
                await ShowMessageAsync("Download completato con successo. Avvio dell'installazione del pacchetto...");

                // FASE 4: Installazione tramite PackageManager
                PackageManager packageManager = new PackageManager();
                Uri packageUri = new Uri(targetFile.Path);

                // Avvia la distribuzione asincrona
                var deploymentResult = await packageManager.AddPackageAsync(
                    packageUri,
                    null,
                    DeploymentOptions.None
                );

                // Installazione riuscita
                await ShowMessageAsync("Installazione completata con successo! L'applicazione è ora presente nel sistema.");
            }
            catch (Exception ex)
            {
                // Gestione errori (es. rete assente, certificato non valido, permessi mancanti)
                await ShowMessageAsync($"Si è verificato un errore:\n{ex.Message}\n\nNota: Verifica che la Modalità Sviluppatore sia attiva nelle impostazioni di Windows.");
            }
            finally
            {
                // Riabilitiamo il pulsante al termine di tutto il processo
                if (installButton != null) installButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Gestisce il pulsante Indietro della barra di navigazione
        /// </summary>
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame.CanGoBack)
            {
                this.Frame.GoBack();
            }
        }

        /// <summary>
        /// Helper veloce per mostrare messaggi di dialogo a schermo
        /// </summary>
        private async System.Threading.Tasks.Task ShowMessageAsync(string message)
        {
            MessageDialog dialog = new MessageDialog(message);
            await dialog.ShowAsync();
        }
    }
}
