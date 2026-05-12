using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionWebMultipleBL : BusinessLogicBC
    {
        public PutTransactionWebMultipleBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create multiple TransactionWeb master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransactionWebMultiple(ref PutTransactionWebMultipleIP ip, ref PutTransactionWebMultipleOP op)
        {
            List<TB_R_VEH_DEFECT_D> tmpDefect = new List<TB_R_VEH_DEFECT_D>();

            foreach (TB_R_VEH_DEFECT_D item in ip.vehDefect)
            {
                item.CREATED_DATE = DateTime.Now;
                item.UPDATE_DATE = DateTime.Now;
            }

            tmpDefect = ip.vehDefect;

            rc = dbc.Save(ref errorMessage, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.vehDefect[0].REINSPECTION_DECISION == "RE-INSPECTION COMPLETE")
            {
                List<string> updateQuery = new List<string>();

                foreach (var item in ip.vehDefect)
                {
                    string InsertQry = @"UPDATE TB_R_VEH_DEFECT_H SET IS_CLOSED = 'True', UPDATE_BY = '{1}', UPDATE_DATE = GETDATE() where PK_ID = {0}";

                    List<string> param = new List<string>();
                    param.Add(item.PK_ID_VEH_DEFECT.ToString());
                    param.Add(item.UPDATE_BY);

                    InsertQry = string.Format(InsertQry, param.ToArray());

                    updateQuery.Add(InsertQry);
                }

                rc = dbc.ExecuteSql(ref errorMessage, updateQuery);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (ip.isProcessDefect)
                {
                    ///CHECK SCAN HISTORY
                    List<TB_R_VEH_PR_SCAN_HIST> tmpVehicle = new List<TB_R_VEH_PR_SCAN_HIST>();
                    whereCondition = "WHERE PK_ID_VEHICLE = " + ip.vehiclePKID + " and ACTION_INITIATED = 1";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_R_VEH_ENTRY_COUNT> tmpEntry = new List<TB_R_VEH_ENTRY_COUNT>();
                    whereCondition = "WHERE PK_ID_VEHICLE = " + ip.vehiclePKID ;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntry);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_R_VEH_PR_SCAN_HIST> tmpScan = new List<TB_R_VEH_PR_SCAN_HIST>();

                    foreach (var item in ip.AllAreaDefects)
                    {
                        var result = tmpVehicle.Where(x => x.PK_ID_PROCESS == item.processId).ToList();
                        
                        if (result.Count == 0) 
                        {
                            TB_R_VEH_PR_SCAN_HIST Singleitem = new TB_R_VEH_PR_SCAN_HIST();
                            var entryValue = tmpEntry.SingleOrDefault(x => x.PK_ID_LINE == item.orgLine).ENTRY_COUNT;

                            Singleitem.VEHICLE_ENTRY = entryValue == 0 ? 1 : Convert.ToDecimal(entryValue);
                            Singleitem.PK_ID_VEHICLE = ip.vehiclePKID;
                            Singleitem.PK_ID_PROCESS = item.processId;
                            Singleitem.LINE_CODE = item.orgLineCd;
                            Singleitem.PK_ID_LINE = item.orgLine;
                            Singleitem.ACTION_INITIATED = 1;
                            Singleitem.SCANNED_DATE = DateTime.Now;
                            Singleitem.SCANNED_BY = ip.vehDefect[0].UPDATE_BY;
                            Singleitem.SCAN_TYPE = "WEB";
                            tmpScan.Add(Singleitem);
                        }
                    }

                    if (tmpScan.Count > 0)
                    {
                        rc = dbc.Save(ref errorMessage, ref tmpScan);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                }
            }

            return rc;
        }
    }
}
