using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectSummary
{
    [DataContract]
    public class GetDefectSummaryOP : OutputDto
    {
        [DataMember]
        public List<TB_R_DEFECT_SUMMARY> tB_M_DEFECT_SUMMARY { get; set; }
        [DataMember]
        public bool isAPIResponseValid { get; set; }


        public GetDefectSummaryOP()
        {
            isAPIResponseValid = false;


        }
    }
}
