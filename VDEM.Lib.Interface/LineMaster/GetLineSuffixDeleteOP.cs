using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineSuffixDeleteOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<object> deletedRecords { get; set; }
        public GetLineSuffixDeleteOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            deletedRecords = new List<object>();
        }
    }
}
