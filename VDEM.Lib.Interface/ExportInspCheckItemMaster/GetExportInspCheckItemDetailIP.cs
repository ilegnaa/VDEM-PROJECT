using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class GetExportInspCheckItemDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string checkItemImagePath { get; set; }
        public GetExportInspCheckItemDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            checkItemImagePath = string.Empty;
        }
    }
}
