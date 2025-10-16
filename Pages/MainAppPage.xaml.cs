using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// Il modello di elemento Pagina vuota è documentato all'indirizzo https://go.microsoft.com/fwlink/?LinkId=234238

namespace UF12Application.Pages
{
    /// <summary>
    /// Pagina vuota che può essere usata autonomamente oppure per l'esplorazione all'interno di un frame.
    /// </summary>
    public sealed partial class MainAppPage : Page
    {
        public MainAppPage()
        {
            this.InitializeComponent();
        }

        private void btnAnag_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Navigate(typeof(Registry));
        }

        private void btnWebHttp_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Navigate(typeof (WebHttp));
        }

        private void btnDbManager_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnFileManager_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnLogManager_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LogManager));
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }

        private async void btnExit_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog contentDialog = new ContentDialog
            {
                Title = "CONFERMA CHIUSURA PROGRAMMA",
                Content= "Sicuro di volere chiudere e uscire dall'App?",
                PrimaryButtonText = "Si",
                CloseButtonText = "Annulla",
            };

            var result =  await contentDialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                Application.Current.Exit();
            }
        }
    }
}
