using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRListMasterIP : InputDto
    {
        public GetIQPRListMasterIP()
        {

        }
        [DataMember]
        public int DivisionID { get; set; }
    }
}
