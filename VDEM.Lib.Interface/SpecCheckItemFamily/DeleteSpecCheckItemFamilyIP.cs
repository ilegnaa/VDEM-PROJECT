using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class DeleteSpecCheckItemFamilyIP : InputDto
    {
        [DataMember]
        public string pkid { get; set; }

        public DeleteSpecCheckItemFamilyIP()
        {
            pkid = string.Empty;
        }
    }
}
