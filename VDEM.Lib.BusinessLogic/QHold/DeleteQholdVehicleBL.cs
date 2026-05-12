using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.QHold;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class DeleteQholdVehicleBL : BusinessLogicBC
    {
        public DeleteQholdVehicleBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int DeleteQholdVehicle(ref DeleteQholdVehicleIP ip, ref DeleteQholdVehicleOP op)
        {            
            List<TB_M_QHOLDLOG_VIN> tmpmap = new List<TB_M_QHOLDLOG_VIN>();
            string pkIds = string.Join(",", ip.pkid.Select(id => $"'{id}'"));
            string whereCondition = $"WHERE PK_ID IN ({pkIds})"; 
            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            
            
            foreach (var item in tmpmap)
            {
                List<TB_M_QHOLDLOG_VIN> tmpVehicle = new List<TB_M_QHOLDLOG_VIN>();
                string vinWhereCondition = $"WHERE VIN = '{item.VIN}' AND PK_ID = '{item.PK_ID}' AND QHOLD_APPLY_STATUS = 'Applied'";
                rc = dbc.Select(ref errorMessage, vinWhereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var vehicle in tmpVehicle)
                {
                    vehicle.QHOLD_APPLY_STATUS = "Deleted";
                    vehicle.UPDATE_BY = ip.userId;
                    vehicle.UPDATE_DATE = DateTime.Now;
                    vehicle.SHIFT_NAME = ip.shiftName;
                    vehicle.DELETE_REASON = ip.reason;

                }
                rc = dbc.Save(ref errorMessage, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                List<TB_R_VEHICLE> vehicleDetails = new List<TB_R_VEHICLE>();
                string vehicleWhereCondition = $"WHERE VIN = '{item.VIN}'";
                rc = dbc.Select(ref errorMessage, vehicleWhereCondition, ref vehicleDetails);
                if (rc < 0)
                {
                    log.Error("Error fetching PK_ID from TB_R_VEHICLE: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (vehicleDetails.Count == 0)
                {
                    log.Error("No records found for VIN: " + item.VIN);
                    op.returnMessage = "No records found for the specified VIN.";
                    op.returnValue = -1; // Return -1 to indicate no record was found
                    return -1;
                }
                int pkIdVehicle = Convert.ToInt32(vehicleDetails.First().PK_ID);

                

                List<TB_R_VEH_DEFECT_H> defectHeaders = new List<TB_R_VEH_DEFECT_H>();
                string defectHeaderWhere = $"WHERE PK_ID_QHOLD_NO = {item.PK_ID_REASON} AND PK_ID_VEHICLE = {pkIdVehicle}";
                rc = dbc.Select(ref errorMessage, defectHeaderWhere, ref defectHeaders);
                if (rc < 0)
                {
                    log.Error("Error fetching TB_R_VEH_DEFECT_H: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (var header in defectHeaders)
                {
                    string lineCode = header.DEFECT_NO.Substring(0, 2);
                    List<TB_M_LINE_MASTER> lineMaster = new List<TB_M_LINE_MASTER>();
                    string lineMasterWhereCondition = $"WHERE LINE_CODE = '{lineCode}'";
                    rc = dbc.Select(ref errorMessage, lineMasterWhereCondition, ref lineMaster);

                    if (rc < 0 || lineMaster.Count == 0)
                    {
                        log.Error($"Error fetching line master PK_ID for LINE_CODE '{lineCode}': {errorMessage}");
                        op.returnMessage = lineMaster.Count == 0
                            ? $"No records found in Line Master for LINE_CODE: {lineCode}"
                            : errorMessage;
                        op.returnValue = rc < 0 ? rc : -1; // If error or no records found, return appropriate code
                        return op.returnValue;
                    }

                    int lineMasterPkId = Convert.ToInt32(lineMaster.First().PK_ID);
                    List<TB_M_REASON_QHOLD> reasonQholdList = new List<TB_M_REASON_QHOLD>();
                    string reasonQholdWhereCondition = $"WHERE PK_ID = {item.PK_ID_REASON}";
                    rc = dbc.Select(ref errorMessage, reasonQholdWhereCondition, ref reasonQholdList);

                    if (rc < 0 || reasonQholdList.Count == 0)
                    {
                        log.Error($"Error fetching DEFECT_RESP_SHOP from TB_M_REASON_QHOLD for PK_ID_REASON '{header.PK_ID_REASON}': {errorMessage}");
                        op.returnMessage = reasonQholdList.Count == 0
                            ? $"No records found in TB_M_REASON_QHOLD for PK_ID_REASON: {header.PK_ID_REASON}"
                            : errorMessage;
                        op.returnValue = rc < 0 ? rc : -1; // If error or no records found, return appropriate code
                        return op.returnValue;
                    }
                    string defectRespShopName = reasonQholdList.First().DEFECT_RESP_SHOP;
                    List<TB_M_DEFECT_RESP_MASTER> defectRespMasterList = new List<TB_M_DEFECT_RESP_MASTER>();
                    string defectRespMasterWhereCondition = $"WHERE DEFECT_RESP_SHOP_NAME = '{defectRespShopName}'";
                    rc = dbc.Select(ref errorMessage, defectRespMasterWhereCondition, ref defectRespMasterList);

                    if (rc < 0 || defectRespMasterList.Count == 0)
                    {
                        log.Error($"Error fetching PK_ID from TB_M_DEFECT_RESP_MASTER for DEFECT_RESP_SHOP_NAME '{defectRespShopName}': {errorMessage}");
                        op.returnMessage = defectRespMasterList.Count == 0
                            ? $"No records found in TB_M_DEFECT_RESP_MASTER for DEFECT_RESP_SHOP_NAME: {defectRespShopName}"
                            : errorMessage;
                        op.returnValue = rc < 0 ? rc : -1; // If error or no records found, return appropriate code
                        return op.returnValue;
                    }
                    int defectRespShopPkId = Convert.ToInt32(defectRespMasterList.First().PK_ID);

                    List<TB_R_VEH_DEFECT_D> defectDetails = new List<TB_R_VEH_DEFECT_D>();
                    string defectWhereCondition = $"WHERE PK_ID_VEH_DEFECT = {header.PK_ID}";
                    rc = dbc.Select(ref errorMessage, defectWhereCondition, ref defectDetails);

                    if (rc < 0)
                    {
                        log.Error("Error fetching TB_R_VEH_DEFECT_D: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    string deleteReason = tmpVehicle.FirstOrDefault()?.DELETE_REASON ?? string.Empty;
                    if (defectDetails.Count == 0)
                    {
                        TB_R_VEH_DEFECT_D newDefectDetail = new TB_R_VEH_DEFECT_D
                        {
                            PK_ID_VEH_DEFECT = header.PK_ID,
                            PK_ID_RESP_SHOP = defectRespShopPkId,
                            PK_ID_LINE = lineMasterPkId,
                            REPAIRED_BY = null,
                            ACTUAL_VALUE = null,
                            REINSPECTION_COUNT = null,
                            REMARKS = deleteReason,
                            REINSPECTION_DECISION = "Not a Defect",
                            CREATED_BY = ip.userId,
                            CREATED_DATE = DateTime.Now,
                            UPDATE_BY = null,
                            UPDATE_DATE = DateTime.Now,
                            PK_ID_RANK = null
                        };

                        rc = dbc.Save(ref errorMessage, ref newDefectDetail);

                        if (rc < 0)
                        {
                            log.Error("Error inserting into TB_R_VEH_DEFECT_D: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    else
                    {
                        foreach (var detail in defectDetails)
                        {
                            detail.REINSPECTION_DECISION = "Not a Defect";
                            detail.UPDATE_BY = ip.userId;
                            detail.UPDATE_DATE = DateTime.Now;
                        }

                        rc = dbc.Save(ref errorMessage, ref defectDetails);

                        if (rc < 0)
                        {
                            log.Error("Error updating TB_R_VEH_DEFECT_D: " + errorMessage);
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
 