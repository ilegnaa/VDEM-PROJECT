using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DivisionMaster
{
    [DataContract]
    public class PutDivisionEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DIVISION_MASTER divisionMaster { get; set; }

        public PutDivisionEditOP()
        {
            divisionMaster = new TB_M_DIVISION_MASTER();
        }
    }
}
