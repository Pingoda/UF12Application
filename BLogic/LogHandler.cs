using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UF12Application.DataModel;
using Windows.Storage;
using Windows.System;

namespace UF12Application.BLogic
{
    public static class LogHandler
    {
        public static async Task<bool> Write(Exception exception)
        {
            string outLog = exception.Message + '|'+ exception.StackTrace;
            bool result = false;

            try
            {
                StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

                StorageFile storageFile = await storageFolder.CreateFileAsync("Log.txt", CreationCollisionOption.ReplaceExisting);

                await FileIO.WriteTextAsync(storageFile, outLog);
                result = true;
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static async Task<bool> WriteAction(string message)
        {
            return true;
        }
    }
}
