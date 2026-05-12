using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class GetHenkathenAppliedCriteriasIP : InputDto
    {
        [DataMember]
        public int pk_Id_Henkaten { get; set; }

        public GetHenkathenAppliedCriteriasIP()
        {
           pk_Id_Henkaten = 0;
        }
    }
}
