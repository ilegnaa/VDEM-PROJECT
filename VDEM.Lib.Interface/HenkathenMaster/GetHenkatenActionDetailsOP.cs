using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    [DataContract]
    public class GetHenkatenActionDetailsOP:OutputDto
    {
        [DataMember]
        public List<TB_R_HENKATEN_ACTION> henkatenaction { get; set; }

        public GetHenkatenActionDetailsOP()
        {
            henkatenaction = new List<TB_R_HENKATEN_ACTION>();
        }

    }
}
