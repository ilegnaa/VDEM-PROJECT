using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenList
{
    [DataContract]
    public class GetHenkathenListIP : InputDto
    {
        [DataMember]
        public int pkIdLine { get; set; }
        [DataMember]
        public int pkIdGroup { get; set; }
        [DataMember]
        public int pkIdProcess { get; set; }

        public GetHenkathenListIP() 
        {
            pkIdLine = 0;
            pkIdGroup = 0;
            pkIdProcess= 0;
        }
    }
}
