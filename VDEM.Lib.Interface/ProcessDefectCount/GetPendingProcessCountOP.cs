using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.ProcessDefectCount
{
    public class GetPendingProcessCountOP : OutputDto
    {
        [DataMember]
        public int DefectCount { get; set; }
        [DataMember]
        public bool isAPIResponseValid { get; set; }


        public GetPendingProcessCountOP()
        {
            isAPIResponseValid = false;
            DefectCount = 0;

        }
    }
}
