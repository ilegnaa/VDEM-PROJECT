using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class PutAreaMainEditIP : InputDto
    {
        [DataMember]
        public TB_M_AREA_MAIN areaMainMaster { get; set; }

        public PutAreaMainEditIP()
        {
            areaMainMaster = new TB_M_AREA_MAIN();
        }
    }
}
