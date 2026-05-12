using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.Authentication
{
    [DataContract]
    public class ChangeUserPasswordIP : InputDto
    {
        [DataMember]
        public string oldPassword { get; set; }

        [DataMember]
        public string newPassword { get; set; }
        public ChangeUserPasswordIP()
        {
            userId = string.Empty;
            source = string.Empty;
            deviceId = string.Empty;
            oldPassword = string.Empty;
            newPassword = string.Empty;
        }
    }
}
