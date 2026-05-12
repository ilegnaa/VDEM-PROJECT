using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectCatagoryMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    public class GetDefectCatagoryListBL : BusinessLogicBC
    {
        public GetDefectCatagoryListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch defectCatagory master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectCatagory master data</returns>
        public int GetDefectCatagoryList(ref GetDefectCatagoryListIP ip, ref GetDefectCatagoryListOP op)
        {
            
            List<TB_M_DEFECT_CATAGORY_MASTER> tmpDefectCatagory = new List<TB_M_DEFECT_CATAGORY_MASTER>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

           


            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

         
            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by DEFECT_CATAGORY_NAME ASC";
            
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
