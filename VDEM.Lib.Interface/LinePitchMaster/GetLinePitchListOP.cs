using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class GetLinePitchListOP : OutputDto
    {
        [DataMember]
        public List<LINE_PITCH> linePitchMaster { get; set; }

        public GetLinePitchListOP()
        {
            linePitchMaster = new List<LINE_PITCH>();
        }
    }

    public class LINE_PITCH
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_COMPANY { get; set; }
        public decimal PK_ID_PLANT { get; set; }
        public decimal PK_ID_DIVISION { get; set; }
        public decimal PK_ID_DEPT { get; set; }
        public decimal PK_ID_LINE { get; set; }
        public string LINE_NAME { get; set; }
        public string PITCH_NAME { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime UPDATE_DATE { get; set; }
    }

}
