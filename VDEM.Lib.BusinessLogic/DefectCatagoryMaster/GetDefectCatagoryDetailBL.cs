using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectCatagoryMaster;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    public class GetDefectCatagoryDetailBL : BusinessLogicBC
    {
        public GetDefectCatagoryDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific defectCatagory.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectCatagory data</returns>
        public int GetDefectCatagoryDetail(ref GetDefectCatagoryDetailIP ip, ref GetDefectCatagoryDetailOP op)
        {
            
            TB_M_DEFECT_CATAGORY_MASTER tmpDefectCatagory = new TB_M_DEFECT_CATAGORY_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectCatagory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectCatagoryMaster = tmpDefectCatagory;
            return rc;
        }
    }
}
