using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    public class GetHenkathenMasterIP : InputDto
    {
        [DataMember]
        public bool isRequired { get; set; }
        [DataMember]
        public string hekatenId { get; set; }
        [DataMember]
        public bool Issubline { get; set; }
        public GetHenkathenMasterIP()
        {
            isRequired = false;
            hekatenId = string.Empty;
            Issubline = false;
        }
    }
}
