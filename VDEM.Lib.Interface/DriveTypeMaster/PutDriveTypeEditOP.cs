using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class PutDriveTypeEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DRIVE_TYPE DriveTypeMaster { get; set; }

        public PutDriveTypeEditOP()
        {
            DriveTypeMaster = new TB_M_DRIVE_TYPE();
        }
    }
}
