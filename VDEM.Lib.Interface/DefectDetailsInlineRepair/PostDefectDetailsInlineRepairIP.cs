using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.DefectDetailsInlineRepair
{
    [DataContract]
    public class PostDefectDetailsInlineRepairIP: InputDto
    {
        [DataMember]
        public double PK_ID_VEHICLE { get; set; }

        [DataMember]
        public double PK_ID_VEH_DEFECT_H { get; set; }

        public PostDefectDetailsInlineRepairIP()
        {
            PK_ID_VEHICLE = 0;
            PK_ID_VEH_DEFECT_H = 0;
        }
    }
}
