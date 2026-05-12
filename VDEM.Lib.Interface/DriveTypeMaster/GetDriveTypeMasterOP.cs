using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class GetDriveTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DRIVE_TYPE> DriveTypeMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDriveTypeMasterOP()
        {
            DriveTypeMaster = new List<TB_M_DRIVE_TYPE>();
            plantMaster = new List<TB_M_PLANT_MASTER>();

        }
    }
}
