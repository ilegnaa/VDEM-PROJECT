using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ExportSpecCheckItemMaster
{
    [DataContract]
    public class GetExportSpecCheckItemDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }
        public GetExportSpecCheckItemDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
