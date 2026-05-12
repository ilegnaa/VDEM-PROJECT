using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class PutAreaMainNewIP : InputDto
    {
        [DataMember]
        public TB_M_AREA_MAIN areaMainMaster { get; set; }

        public PutAreaMainNewIP()
        {
            areaMainMaster = new TB_M_AREA_MAIN();
        }
    }
}
