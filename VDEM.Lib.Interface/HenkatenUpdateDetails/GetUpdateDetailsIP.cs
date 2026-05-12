using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenUpdateDetails
{
    [DataContract]
    public class GetUpdateDetailsIP : InputDto
    {
        [DataMember]
        public double pk_Id_Henkaten { get; set; }

        public GetUpdateDetailsIP()
        {
            pk_Id_Henkaten = 0;
        }
    }
}
