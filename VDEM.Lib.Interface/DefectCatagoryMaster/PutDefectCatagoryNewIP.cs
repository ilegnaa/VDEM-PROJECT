using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class PutDefectCatagoryNewIP : InputDto
    {
        [DataMember]
        public TB_M_DEFECT_CATAGORY_MASTER defectCatagoryMaster { get; set; }

        public PutDefectCatagoryNewIP()
        {
            defectCatagoryMaster = new TB_M_DEFECT_CATAGORY_MASTER();
        }
    }
}
