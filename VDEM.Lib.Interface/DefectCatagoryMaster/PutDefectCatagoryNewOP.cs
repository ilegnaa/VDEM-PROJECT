using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectCatagoryMaster
{
    [DataContract]
    public class PutDefectCatagoryNewOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_CATAGORY_MASTER defectCatagoryMaster { get; set; }

        public PutDefectCatagoryNewOP()
        {
            defectCatagoryMaster = new TB_M_DEFECT_CATAGORY_MASTER();
        }
    }
}
