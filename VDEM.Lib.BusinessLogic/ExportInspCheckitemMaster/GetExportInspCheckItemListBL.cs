using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportInspCheckItemMaster;
using System.Collections.Generic;
using System.Data;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster
{
    public class GetExportInspCheckItemListBL : BusinessLogicBC
    {
        public GetExportInspCheckItemListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetExportInspCheckItemList(ref GetexportInspCheckItemListIP ip, ref GetExportInspCheckItemListOP op)
        {
            string tempQuery = string.Empty;
            List<TB_M_INSP_CHECKITEM> tmpInspCheckItem = new List<TB_M_INSP_CHECKITEM>();

            whereCondition = "where PK_ID > 0 AND IS_ACTIVE = 1";
            if (ip.inspectionLinePkId != "ALL")
            {
                whereCondition += " and PK_ID_INSPECTION_LINE = " + ip.inspectionLinePkId;
            }
            if (ip.modelPkId != "ALL")
            {
                whereCondition += " and PK_ID_MODEL_CODE = " + ip.modelPkId;
            }
            if (ip.divisionPkId != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.divisionPkId;
            }

            tempQuery = whereCondition;
            whereCondition += " order by VEHICLE_INSPECTION_CHECK_ITEM ASC ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspCheckItemMaster = tmpInspCheckItem;

            for (int i = 0; i < op.inspCheckItemMaster.Count; i++)
            {
                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                whereCondition = " Where PK_ID_INSP_CHEKITEM = " + op.inspCheckItemMaster[i].PK_ID;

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
                        ispresent.pkId = op.inspCheckItemMaster[i].PK_ID;
                        ispresent.isPresent = true;
                        op.isGroupPresent.Add(ispresent);
                    }
                }
            }

            DataTable oData = new DataTable();
            string strQuery = "select Count(*) as tmpRow from TB_M_INSP_CHECKITEM " + tempQuery;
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
