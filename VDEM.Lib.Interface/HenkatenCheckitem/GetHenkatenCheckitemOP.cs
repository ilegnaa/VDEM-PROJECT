using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
namespace VDEM.Lib.Interface.HenkatenCheckitem
{
    [DataContract]
    public class GetHenkatenCheckitemOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CRITICAL_CHECKITEMS> tB_M_CRITICAL_CHECKITEMS { get; set; }
        [DataMember]
        public bool IsInspectionProcessNotManaged { get; set; }
        public GetHenkatenCheckitemOP()
        {
            tB_M_CRITICAL_CHECKITEMS = new List<TB_M_CRITICAL_CHECKITEMS>();
            IsInspectionProcessNotManaged = false;
        }

    }
}
