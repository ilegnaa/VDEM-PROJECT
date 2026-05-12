using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelColorMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ModelColorMaster
{
    public class GetModalColorDeleteBL : BusinessLogicBC
    {
        public GetModalColorDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch delete of specific model color.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetModalColorDelete(ref GetModalColorDeleteIP ip, ref GetModalColorDeleteOP op)
        {
            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();

            string pkIds = string.Join(",", ip.pkId);

            QuerLists.Add("SELECT COUNT(*) as tmpCheckItem from TB_M_CHECK_ITEM_SFX_PR_MAP WHERE PK_ID_COLOR in ( " + pkIds + " ) AND IS_ACTIVE = 1  AND END_SCHEDULE_PK_ID IS NULL");
            QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_COLOR in ( " + pkIds + " ) and IS_ACTIVE = 1  AND END_SCHEDULE_PK_ID IS NULL");

            rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);

            if (tmpData.Tables.Count > 0)
            {
                bool isReturn = false;
                if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpCheckItem"]) > 0)
                {
                    isReturn = true;
                    if (op.returnMessage != null)
                    {
                        op.returnMessage = op.returnMessage + ", Check item mapping";
                    }
                    else
                    {
                        op.returnMessage = "This Color is referenced to Check item mapping";
                    }
                }

                if (Convert.ToInt32(tmpData.Tables["Table2"].Rows[0]["tmpSpecMap"]) > 0)
                {
                    isReturn = true;
                    if (op.returnMessage != null)
                    {
                        op.returnMessage = op.returnMessage + ", spec mapping";
                    }
                    else
                    {
                        op.returnMessage = "This Color is referenced to spec mapping";
                    }
                }

                if (isReturn == true)
                {
                    op.returnValue = -2;
                    return -2;
                }
            }

            TB_M_MODEL_COLOR tmp = new TB_M_MODEL_COLOR();
            string con = "where PK_ID IN (" + pkIds + ")";
            log.Info("whereCondition :  " + con);
            rc = dbc.Select(ref errorMessage, con, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var deletedRecords = new List<object>();
            foreach (var pkId in ip.pkId)
            {
                var deletedRecord = new
                {
                    PK_ID = pkId,
                    IS_ACTIVE = false,
                    UPDATE_DATE = DateTime.Now,
                };
                deletedRecords.Add(deletedRecord);
            }

            op.deletedRecords = deletedRecords;
            op.returnValue = 1;
            return rc;
        }
    }
}