using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UF12Application.BLogic;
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
    public sealed partial class LogManager : Page
    {
        public LogManager()
        {
            this.InitializeComponent();
        }

        private async void btnTest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = 1;
                Console.WriteLine(x/0);
            }
            catch (Exception ex)
            {
                await LogHandler.Write(ex);
                
            }
        }
    }
}
