using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class PutModelColorAddEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_COLOR> deletedRecords { get; set; }

        public PutModelColorAddEditIP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            deletedRecords = new List<TB_M_MODEL_COLOR>();
        }
    }
}
