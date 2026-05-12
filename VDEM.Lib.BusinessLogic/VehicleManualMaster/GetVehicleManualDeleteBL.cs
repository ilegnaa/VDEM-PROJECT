using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleManualMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.VehicleManualMaster
{
    public class GetVehicleManualDeleteBL : BusinessLogicBC
    {
        public GetVehicleManualDeleteBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch delete of specific Vehicle Manual.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetVehicleManualDelete(ref GetVehicleManualDeleteIP ip, ref GetVehicleManualDeleteOP op)
        {
            DataSet tmpData = new DataSet();
            List<string> QuerLists = new List<string>();
            string pkIds = string.Join(",", ip.pkId);
            QuerLists.Add("SELECT COUNT(*) as tmpCheckItem from TB_M_CHECK_ITEM_SFX_PR_MAP WHERE PK_ID_MANUAL in ( " + pkIds + " ) AND IS_ACTIVE = 1");
            QuerLists.Add("select Count(*) as tmpSpecMap from TB_M_SPEC_CHECKLIST_MAPPING where PK_ID_MANUAL in ( " + pkIds + " ) and IS_ACTIVE = 1");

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
                        op.returnMessage = "This Manual is referenced to Check item mapping";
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
                        op.returnMessage = "This Manual is referenced to spec mapping";
                    }
                }

                if (isReturn == true)
                {
                    op.returnValue = -2;
                    return -2;
                }
            }

            TB_M_MANUAL_SFX_MAP tmpMap = new TB_M_MANUAL_SFX_MAP();
            string mapCondition = "where PK_ID IN (" + pkIds + ")";
            rc = dbc.Select(ref errorMessage, mapCondition, ref tmpMap);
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
