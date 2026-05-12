using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class PutShiftNewOP : OutputDto
    {
        [DataMember]
        public TB_M_SHIFT_MASTER shiftMaster { get; set; }

        public PutShiftNewOP()
        {
            shiftMaster = new TB_M_SHIFT_MASTER();
        }
    }
}
