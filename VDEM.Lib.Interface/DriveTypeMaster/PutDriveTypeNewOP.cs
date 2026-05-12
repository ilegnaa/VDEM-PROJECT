using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class PutDriveTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_DRIVE_TYPE DriveTypeMaster { get; set; }

        public PutDriveTypeNewOP()
        {
            DriveTypeMaster = new TB_M_DRIVE_TYPE();
        }
    }
}
