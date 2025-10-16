using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UF12Application.BLogic;
using UF12Application.DataModel;
using UF12Application.Pages;
using Windows.Storage;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace UF12Application
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a <see cref="Frame">.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        List<Credential> Credentials = [];
        public MainPage()
        {
            InitializeComponent();
            // Carica la lista Credential dal file
            // Fix CS0029: Usa await per ottenere il risultato dalla Task
            _ = LoadCredentialsAsync();
        }

        // Metodo asincrono per caricare le credenziali
        private async Task LoadCredentialsAsync()
        {
            LogHandler.WriteAction("Start Lettura Credenziali");
            Credentials = await ReadUsersFile();
        }

        private void btnConfirm_Click(object sender, Windows.UI.Xaml.RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(pwdPassword.Password))
            {
                tbxError.Text = "Username e Password, sono obbligatori!";

                MessageDialog messageDialog = new(
                    "Username e Password, sono obbligatori!");

                _ = messageDialog.ShowAsync();
                return;
            }
            else
            {
                tbxError.Text = string.Empty;

                CheckCredentials checkCredentials =
                    new CheckCredentials
                    (new Credential()
                    {
                        Username = txtUsername.Text,
                        Password = pwdPassword.Password,
                        IsNewUser = chkNewUser.IsChecked.HasValue && chkNewUser.IsChecked.Value
                    }, Credentials);

                if (checkCredentials.IsNewUserOK)
                { _ = SaveUsersFile(); }

                if (checkCredentials.IsLogged)
                { Frame.Navigate(typeof(MainAppPage)); }
            }
        }

        private async Task<List<Credential>> ReadUsersFile()
        {
            var users = new List<Credential>();
            StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

            try
            {
                StorageFile storageFile = await storageFolder.GetFileAsync("users.txt");
                var rows = await FileIO.ReadLinesAsync(storageFile);

                foreach (var row in rows)
                {
                    var fields = row.Split(';');
                    users.Add(new Credential()
                    {
                        Username = fields[0],
                        Password = fields[1]
                    });
                }
            }
            catch (Exception ex)
            {
                await LogHandler.Write(ex);
            }

            return users;
        }
        private async Task SaveUsersFile()
        {
            var credentialsRows = Credentials.Select(c => $"{c.Username};{c.Password}");

            var rowsTest = string.Join(Environment.NewLine, credentialsRows);

            StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

            StorageFile storageFile = await storageFolder.CreateFileAsync("users.txt", CreationCollisionOption.ReplaceExisting);

            await FileIO.WriteTextAsync(storageFile, rowsTest);
        }


        private string EncryptPassword(Credential credential)
        {
            string result = string.Empty;
            SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(credential.Password);
            try
            {
                byte[] hash = sha256.ComputeHash(bytes);
                result = BitConverter.ToString(hash, 0, hash.Length).Replace("-", "");
            }
            catch (Exception ex)
            {

                throw;
            }

            return result;
        }
    }
}
