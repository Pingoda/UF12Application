using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace UF12Application.DataModel
{
    public class Anag
    {
        public Anag() { }
        public Anag(string enrollment,string fullName,string email, string phone)
        {
            this.Enrollment = enrollment;
            this.FullName = fullName;
            this.Email = email;
            this.Phone = phone;
        }

        [Key]
        public string Enrollment { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        string serializedList = string.Empty;

        public void SaveAnag(List<Anag> anag)
        {
            anag.ForEach(a =>
            {
                serializedList += a.Enrollment + ';';
                serializedList += a.FullName + ';';
                serializedList += a.Email + ";";
                serializedList += a.Phone + "\n";
            });

           _= WriteAnagFile(serializedList);
        }

        private async Task WriteAnagFile(string serializedList)
        {
            try
            {
                StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
                StorageFile storageFile = await storageFolder.CreateFileAsync("Anag.txt", CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(storageFile, serializedList);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
