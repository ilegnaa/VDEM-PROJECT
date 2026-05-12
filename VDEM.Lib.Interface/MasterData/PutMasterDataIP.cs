using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.MasterData
{
    [DataContract]
    public class PutMasterDataIP : InputDto
    {
        [DataMember]
        public string applicationPath { get; set; }
        public PutMasterDataIP()
        {
            applicationPath = string.Empty;
        }
    }
}
