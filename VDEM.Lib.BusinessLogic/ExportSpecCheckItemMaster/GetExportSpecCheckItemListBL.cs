using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportSpecCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ExportSpecCheckItemMaster
{
    public class ExportGetSpecCheckItemListBL : BusinessLogicBC
    {
        public ExportGetSpecCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCheckItemList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCheckItemList master data</returns>
        public int ExportGetSpecCheckItemList(ref GetExportSpecCheckItemListIP ip, ref GetExportSpecCheckItemListOP op)
        {
            
            string tempQuery = string.Empty;
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecCheckItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();

            whereCondition = "where PK_ID > 0 AND IS_ACTIVE = 1";

            if (ip.inspectionLinePkId != "ALL")
            {
                whereCondition += " and PK_ID_INSPECTION_LINE = " + ip.inspectionLinePkId;
            }
            if (ip.divisionPkId != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.divisionPkId;
            }
            if (ip.modelPkId != "ALL")
            {
                whereCondition += " and PK_ID_MODEL_CODE = " + ip.modelPkId;
            }
           
            tempQuery = whereCondition;           

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMaster = tmpSpecCheckItem;

            for (int i = 0; i < op.specCheckItemMaster.Count; i++)
            {
                List<TB_M_SPEC_CONDITION> tmCheckItemGrOpAbnormal = new List<TB_M_SPEC_CONDITION>();
                whereCondition = " Where PK_ID_SPEC_CHECKITEM = " + op.specCheckItemMaster[i].PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmCheckItemGrOpAbnormal.Count == 0)
                {
                    for (int j = 0; j < 1; j++)
                    {
                        CheckGroupPresnt ispresent = new CheckGroupPresnt();
                        ispresent.pkId = op.specCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isGroupPresent.Add(ispresent);
                    }
                }
            }

            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_SPEC_CHECKLIST_MASTER " + tempQuery;
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            op.RowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);

            return rc;
        }
    }
}
