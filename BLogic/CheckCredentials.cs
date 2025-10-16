using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UF12Application.DataModel;
using Windows.UI.Text.Core;

namespace UF12Application.BLogic
{
    public class CheckCredentials
    {
        public bool IsLogged = false;
        public bool IsNewUserOK = false;
        
        public CheckCredentials(Credential credential, List<Credential> _credentials) 
        {
            bool userExist = false;
            // Se nuovo, carica lista credenziali, verificando che non esista già
            // Version1
            ////if (credential.IsNewUser)
            ////{
            ////    for (int i = 0; i < _credentials.Count; i++)
            ////    {                                   
            ////        userExist =_credentials[i].Username.ToLower() 
            ////            == credential.Username.ToLower();
            ////        if (userExist)
            ////        {
            ////            break;
            ////        }
            ////    }

            ////    if(!userExist)
            ////        _credentials.Add(credential);

            ////    UserFound = userExist;
            ////    return;
            ////}
            // ***** FINE VERSIONE 1

            // VERSIONE 2, sempre se utente nuovo
            if (credential.IsNewUser)
            {
                userExist = _credentials.Find(c =>
                    c.Username.ToLower() == credential.Username.ToLower()) != null;

                if (!userExist)
                {
                    _credentials.Add(credential);
                    IsNewUserOK=true;
                }
                return;
                // FINE VERSIONE 2
            }

            IsLogged = true;
        }

    }
}
