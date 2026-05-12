using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DriveTypeMaster
{
    [DataContract]
    public class GetDriveTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }


        public GetDriveTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
