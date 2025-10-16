using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UF12Application.DataModel
{
    public class Credential
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsNewUser { get; set; }
    }
}
