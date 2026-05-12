using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System.Collections.Generic;

namespace VDEM.Lib.Interface.AppSettings
{
    [DataContract]
    public class GetAppSettingsOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_APP_SETTINGS> appMaster { get; set; }

        public GetAppSettingsOP()
        {
            appMaster = new List<TB_M_APP_SETTINGS>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }
}
