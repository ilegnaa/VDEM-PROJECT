using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class GetDriveTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DRIVE_TYPE> DriveTypeMaster { get; set; }

        public GetDriveTypeListOP()
        {
            DriveTypeMaster = new List<TB_M_DRIVE_TYPE>();
        }
    }
}
