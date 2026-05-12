using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class GetShiftDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SHIFT_MASTER shiftMaster { get; set; }

        public GetShiftDetailOP()
        {
            shiftMaster = new TB_M_SHIFT_MASTER();
        }
    }
}
