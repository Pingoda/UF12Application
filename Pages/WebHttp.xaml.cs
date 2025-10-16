using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net.Http;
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
    public sealed partial class WebHttp : Page
    {
        public WebHttp()
        {
            this.InitializeComponent();
        }

        private void btnTestWebHttp_Click(object sender, RoutedEventArgs e)
        {
            // scrivi codice per la chiamata HTTP su https://jsonplaceholder.typicode.com/posts/1
            
            HttpClient httpClient = new();
            //https://jsonplaceholder.typicode.com/comments?postId=1
            // https://jsonplaceholder.typicode.com/posts/1
            var response = httpClient.GetAsync("https://jsonplaceholder.typicode.com/comments?postId=1").Result;
            var content = response.Content.ReadAsStringAsync().Result;
            txtResult.Text = content;
        }
    }
}
