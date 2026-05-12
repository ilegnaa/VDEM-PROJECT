using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.Authentication
{
    [DataContract]
    public class ChangeUserPasswordOP : OutputDto
    {
        [DataMember]
        public string userId { get; set; }
        public ChangeUserPasswordOP()
        {
            userId = string.Empty;
        }
    }
}
