using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    [DataContract]
    public class GetHenkatenActionDetailsIP:InputDto
    {
        [DataMember]
        public string HenkatenId { get;set; }

        public GetHenkatenActionDetailsIP()
        {
            HenkatenId=string.Empty;
        }
    }
}
