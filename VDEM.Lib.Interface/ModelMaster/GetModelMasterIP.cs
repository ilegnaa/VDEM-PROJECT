using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    public class GetModelMasterIP : InputDto
    {
        [DataMember]
        public int divisionId { get; set; }

        public GetModelMasterIP()
        {
         divisionId =0;
        }
    }
}
