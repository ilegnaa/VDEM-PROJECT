using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class GetDefinedHenkathenListOP : OutputDto
    {

        [DataMember]
        public List<DEFINED_HENKATHEN_MASTER> definedHenkathenMaster { get; set; }

        public GetDefinedHenkathenListOP()
        {
            definedHenkathenMaster = new List<DEFINED_HENKATHEN_MASTER>();
        }
    }

    public class DEFINED_HENKATHEN_MASTER
    {
        public decimal PK_ID { get; set; }
        public string HENKATHEN_CATEGORY_NAME { get; set; }
        public string HENKATHEN_CONDITION_NAME { get; set; }
        public string DEFINED_HENKATHEN_NAME { get; set; }
        public string HENKATHEN_DESCRIPTION { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime? UPDATE_DATE { get; set; }
        public bool IS_MOBILE_STATUS {  get; set; }
    }

}
