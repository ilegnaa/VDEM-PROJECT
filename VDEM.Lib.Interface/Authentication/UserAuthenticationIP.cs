using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.Authentication
{
    [DataContract]
    public class UserAuthenticationIP : InputDto
    {
        [DataMember]
        public string userPassword { get; set; }
        [DataMember]
        public int pk_id_division { get; set; }


        public UserAuthenticationIP()
        {
            userId = string.Empty;
            source = string.Empty;
            deviceId = string.Empty;
            userPassword = string.Empty;
            pk_id_division = 0;
        }

    }
}
