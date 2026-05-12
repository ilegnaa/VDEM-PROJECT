using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModalColorDeleteOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<object> deletedRecords { get; set; }
        public GetModalColorDeleteOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            deletedRecords = new List<object>();
        }
    }
}
