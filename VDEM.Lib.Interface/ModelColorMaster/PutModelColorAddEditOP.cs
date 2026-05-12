using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class PutModelColorAddEditOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        public PutModelColorAddEditOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
        }
    }
}
