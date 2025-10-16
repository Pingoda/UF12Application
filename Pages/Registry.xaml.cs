using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using UF12Application.BLogic;
using UF12Application.DataModel;
using Windows.Storage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// Il modello di elemento Pagina vuota è documentato all'indirizzo https://go.microsoft.com/fwlink/?LinkId=234238

namespace UF12Application.Pages
{
    /// <summary>
    /// Pagina vuota che può essere usata autonomamente oppure per l'esplorazione all'interno di un frame.
    /// </summary>
    public sealed partial class Registry : Page
    {
        List<Anag> listAnag = [];
        public Registry()
        {
            this.InitializeComponent();
           // _ = ReadAnagFile();
        }

        private async Task ReadAnagFile()
        {
            StatusOperation.Text= await ReadAnagData();
        }

        private async Task<string> ReadAnagData()
        {
            string anagResult = string.Empty;
            var anag = new List<Anag>();

            StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

            try
            {
                StorageFile storageFile = await storageFolder.GetFileAsync("Anag.txt");
                var rows = await FileIO.ReadLinesAsync(storageFile);

                foreach (var row in rows)
                {
                    var fields = row.Split(';');
                    anag.Add(new Anag()
                    {
                        Enrollment = fields[0],
                        FullName = fields[1],
                        Email = fields[2],
                        Phone = fields[3]
                    });

                    anagResult += $"{row}\n";
                }
            }
            catch (Exception ex)
            {
                await LogHandler.Write(ex);
            }

            return anagResult;
        }
        private void btnInsertRegistry_Click(object sender, RoutedEventArgs e)
        {
            var anag = new Anag();
            anag.Enrollment = txtEnrollment.Text;
            anag.FullName = txtFullName.Text;
            anag.Email = txtEmail.Text;
            anag.Phone = txtPhone.Text;
            listAnag.Add(anag);
            //lvwRegistry.ItemsSource = listAnag;

            StatusOperation.Text = $"Inserito {anag.FullName}";

            //Anag anag = new("matr01", "Claudio Orloff", "c.orloff@example.com", "12345");
            //Anag anag2 = new("matr02", "Martin Orloff", "c.martin@example.com", "12234234345");

            //listAnag.Add(anag);
            //listAnag.Add(anag2);

            //foreach(Anag anag1 in listAnag)
            //{
            //    StatusOperation.Text += anag1.FullName + ";\n";
            //}

            ////Metodo alternativo per carica una lista
            //List<Anag> listAnag2 =
            //    [
            //    new("matr03", "Claudio Orloff", "c.orloff@example.com", "12345"),
            //    new("matr04", "Martin Orloff", "c.martin@example.com", "12234234345")
            //    ];

            //anag.SaveAnag(listAnag);
            //StatusOperation.Text = $"Inserito {anag.FullName}";
        }

        private async void btnSaveJsonANag_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
                StorageFile storageFile = await storageFolder.CreateFileAsync("Anag.json", CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(storageFile, JsonConvert.SerializeObject(listAnag));
                StatusOperation.Text = "SERIALIZZAZIONE JSONNO OK";
            }
            catch (Exception ex)
            {
                StatusOperation.Text = " ERRORE IMPROVVISO SU JSON";
            }
        }

        private void btnSaveXMLANag_Click(object sender, RoutedEventArgs e)
        {
            SaveAnagXML(listAnag);
        }

        private async void SaveAnagXML(List<Anag> listAnag)
        {
            try
            {
                // Crea l'oggetto XDocument per rappresentare il file XML
                var xmlDoc = new XDocument(
                    new XDeclaration("1.0", "utf-8", "yes"),
                    new XElement("Anagrafiche")
                );

                // Aggiungi ogni oggetto Anag come elemento XML
                foreach (var anag in listAnag)
                {
                    var anagElement = new XElement("Anagrafica",
                        new XElement("Enrollment", anag.Enrollment),
                        new XElement("FullName", anag.FullName),
                        new XElement("Email", anag.Email),
                        new XElement("Phone", anag.Phone)
                    );
                    xmlDoc.Root.Add(anagElement);
                }

                // Salva il file XML nella cartella locale dell'applicazione
                StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
                StorageFile storageFile = await storageFolder.CreateFileAsync("Anag.xml", CreationCollisionOption.ReplaceExisting);
                
                // Converte l'XDocument in stringa e lo salva
                await FileIO.WriteTextAsync(storageFile, xmlDoc.ToString());
                
                StatusOperation.Text = "SERIALIZZAZIONE XML OK";
            }
            catch (Exception ex)
            {
                StatusOperation.Text = "ERRORE DURANTE LA SERIALIZZAZIONE XML";
                await LogHandler.Write(ex);
            }
        }

        private async void btnReadJsJSONAnag_Click(object sender, RoutedEventArgs e)
        {
            StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
            StorageFile storageFile = await storageFolder.GetFileAsync("Anag.json");
            string jsonText = await FileIO.ReadTextAsync(storageFile);
            listAnag = JsonConvert.DeserializeObject<List<Anag>>(jsonText);
            StatusOperation.Text = jsonText;
        }

        private async void btnReadXMLAnag_Click(object sender, RoutedEventArgs e)
        {
            StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
            StorageFile storageFile = await storageFolder.GetFileAsync("Anag.xml");
            try
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Anag>));

                using (Stream stream = await storageFile.OpenStreamForReadAsync())
                {
                    listAnag = ((List<Anag>)xmlSerializer.Deserialize(stream));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
    public class AnagLocal
    {
        public string Enrollment { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }


    }
}
