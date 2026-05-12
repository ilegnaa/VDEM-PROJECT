using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.InlineDefect
{
    public class GetInlineDefectIP : InputDto
    {
        [DataMember]
        public double PK_ID_VEH_DEFECT_H { get; set; } 
        [DataMember]
        public double PK_ID_SPEC_CHECK_ITEM { get; set; }
         [DataMember]
        public decimal suffixId { get; set; }
         [DataMember]
        public decimal ColorId { get; set; }
         
         [DataMember]
        public decimal ManualId { get; set; }


        public GetInlineDefectIP()
        {
            PK_ID_VEH_DEFECT_H = 0;
            PK_ID_SPEC_CHECK_ITEM = 0;
            suffixId = 0;
            ColorId = 0;
            ManualId = 0;
        }
    }
}
