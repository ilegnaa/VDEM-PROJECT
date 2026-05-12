using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityGroupMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    public class GetAbnormalityGroupListBL : BusinessLogicBC
    {
        public GetAbnormalityGroupListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Abnormal group master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing abnormal group master data</returns>
        public int GetAbnormalityGroupList(ref GetAbnormalityGroupListIP ip, ref GetAbnormalityGroupListOP op)
        {
            
            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();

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

            //if (ip.division != "ALL")
            //{
            //    whereCondition += " and PK_ID_DIVISION = " + ip.division;
            //}

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by ABNORMAL_GROUP_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalityGroupMaster = tmpAbnormalGroup;

            return rc;
        }
    }
}
