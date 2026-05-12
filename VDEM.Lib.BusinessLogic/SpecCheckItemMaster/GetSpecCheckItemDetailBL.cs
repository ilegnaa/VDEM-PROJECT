using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.IO;
using System;
using System.Collections.Generic;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class GetSpecCheckItemDetailBL : BusinessLogicBC
    {
        public GetSpecCheckItemDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Spec CheckItem.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Spec CheckItem data</returns>
        public int GetSpecCheckItemDetail(ref GetSpecCheckItemDetailIP ip, ref GetSpecCheckItemDetailOP op)
        {
            
            TB_M_SPEC_CHECKLIST_MASTER tmpSpecCheckItem = new TB_M_SPEC_CHECKLIST_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_M_SPEC_CHECKLIST_MAPPING tmpSpecItem = new TB_M_SPEC_CHECKLIST_MAPPING();
            whereCondition = " Where PK_ID_SPEC_CHECK_ITEM = " + tmpSpecCheckItem.PK_ID + " and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecItem.PK_ID == 0)
            {
                op.isMapped = false;
            }

            op.specCheckItemMaster = tmpSpecCheckItem;
            return rc;
        }

        public int GetSpecCheckItems(ref GetSpecCheckItemDetailIP ip, ref GetSpecCheckItemDetailOP op)
        {
            

            DataTable tmpSpecItem = new DataTable();
            string SqlQuery = @"SELECT SPEC_CHECK_ITEM_NAME FROM TB_M_SPEC_CHECKLIST_MASTER WHERE PK_ID_DIVISION="+ ip.divisionPkId+"  order by SPEC_CHECK_ITEM_NAME";
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecItem.Rows != null && tmpSpecItem.Rows.Count > 0)
            {
                foreach (DataRow row in tmpSpecItem.Rows)
                {
                    op.specCheckItem.Add(row["SPEC_CHECK_ITEM_NAME"].ToString());
                }
            }
            return rc;
        }
    }
}
