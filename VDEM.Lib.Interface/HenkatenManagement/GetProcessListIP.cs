using Microsoft.AppCenter.Channel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;


namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class GetProcessListIP : InputDto
    {
        [DataMember]
        public int lineID { get; set; }
        [DataMember]
        public int groupID { get; set; }
        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public string Functional_Access { get; set; }


        public GetProcessListIP()
        {
            lineID = 0;
            groupID = 0;
            processID = 0;
            Functional_Access = string.Empty;
        }
    }
}
