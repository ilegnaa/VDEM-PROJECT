using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenList
{
    [DataContract]
    public class GetHenkathenListOP : OutputDto
    {
        [DataMember]
        public List<HenkathenList> HenkathenList { get; set; }
        public GetHenkathenListOP()
        {
            HenkathenList = new List<HenkathenList>();
        }
    }
    [DataContract]
    public class HenkathenList
    {
        [DataMember]
        public decimal pkIdHenkathen { get; set; }
        [DataMember]
        public decimal pkIdProcess { get; set; }
        [DataMember]
        public string processName { get; set; }
        [DataMember]
        public string henkatenDescription { get; set; }
        [DataMember]
        public string henkatenRegNo { get; set; }

        public HenkathenList()
        {
            pkIdHenkathen = 0;
            processName = string.Empty;
            henkatenDescription = string.Empty;
            henkatenRegNo = string.Empty;
        }
    }
}
