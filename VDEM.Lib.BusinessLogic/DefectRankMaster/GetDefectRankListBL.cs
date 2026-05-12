using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectRankMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DefectRankMaster
{
    public class GetDefectRankListBL : BusinessLogicBC
    {
        public GetDefectRankListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch defectRank master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing defectRank master data</returns>
        public int GetDefectRankList(ref GetDefectRankListIP ip, ref GetDefectRankListOP op)
        {
            
            List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();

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

            whereCondition += " order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRankMaster = tmpDefectRank;

            return rc;
        }
    }
}
