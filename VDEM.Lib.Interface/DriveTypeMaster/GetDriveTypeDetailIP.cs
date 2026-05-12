using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class GetDriveTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDriveTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
