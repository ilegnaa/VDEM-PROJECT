using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class GetDriveTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DRIVE_TYPE DriveTypeMaster { get; set; }

        public GetDriveTypeDetailOP()
        {
            DriveTypeMaster = new TB_M_DRIVE_TYPE();
        }
    }
}
