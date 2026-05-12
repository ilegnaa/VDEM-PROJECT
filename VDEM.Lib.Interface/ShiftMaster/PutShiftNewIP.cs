using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class PutShiftNewIP : InputDto
    {
        [DataMember]
        public TB_M_SHIFT_MASTER shiftMaster { get; set; }

        public PutShiftNewIP()
        {
            shiftMaster = new TB_M_SHIFT_MASTER();
        }
    }
}
