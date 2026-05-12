using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectCatagoryMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    public class GetDefectCatagoryMasterBL : BusinessLogicBC
    {
        public GetDefectCatagoryMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch defectCatagory master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectCatagory master data</returns>
        public int GetDefectCatagoryMaster(ref GetDefectCatagoryMasterIP ip, ref GetDefectCatagoryMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

           
            List<TB_M_DEFECT_CATAGORY_MASTER> tmpDefectCatagory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_CATAGORY_NAME ASC";
            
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
