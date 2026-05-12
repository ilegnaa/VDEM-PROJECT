using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class GetAreaListOP : OutputDto
    {
        //[DataMember]
        //public List<TB_M_AREA_MASTER> areaMaster { get; set; }

        [DataMember]
        public List<AREA_MASTER> areaMaster { get; set; }

        public GetAreaListOP()
        {
            //areaMaster = new List<TB_M_AREA_MASTER>();
            areaMaster = new List<AREA_MASTER>();
        }
    }

    public class AREA_MASTER
    {
        public decimal PK_ID { get; set; }
        public string AREA_CODE { get; set; }
        public string AREA_NAME { get; set; }
        public decimal PK_ID_AREA_MAIN { get; set; }
        public string AREA_MAIN_NAME { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime UPDATE_DATE { get; set; }
    }

}
