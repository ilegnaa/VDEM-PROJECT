using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class PutDriveTypeEditIP : InputDto
    {
        [DataMember]
        public TB_M_DRIVE_TYPE  DriveTypeMaster { get; set; }

        public PutDriveTypeEditIP()
        {
            DriveTypeMaster = new TB_M_DRIVE_TYPE();
        }
    }
}
