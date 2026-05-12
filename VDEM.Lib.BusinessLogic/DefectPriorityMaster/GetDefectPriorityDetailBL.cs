using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectPriorityMaster;
using System;

namespace VDEM.Lib.BusinessLogic.DefectPriorityMaster
{
    public class GetDefectPriorityDetailBL : BusinessLogicBC
    {
        public GetDefectPriorityDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific DefectPriority.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing DefectPriority data</returns>
        public int GetDefectPriorityDetail(ref GetDefectPriorityDetailIP ip, ref GetDefectPriorityDetailOP op)
        {
            
            TB_M_DEFECT_PRIORITY_MASTER tmpDefectPriority = new TB_M_DEFECT_PRIORITY_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectPriorityMaster = tmpDefectPriority;

            System.IO.FileInfo syncFile = new System.IO.FileInfo( ip.defPriorImagePath + tmpDefectPriority.PK_ID + "_defPr" + ".jpg");

            if (syncFile.Exists)
            {
                byte[] filebyteArr = System.IO.File.ReadAllBytes( ip.defPriorImagePath + tmpDefectPriority.PK_ID + "_defPr" + ".jpg");
                op.defPriorityImage = Convert.ToBase64String(filebyteArr);
            }

            return rc;
        }
    }
}
