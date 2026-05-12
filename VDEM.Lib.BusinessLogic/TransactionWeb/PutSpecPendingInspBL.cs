using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using VDEM.Lib.BusinessLogic.BcpMaster;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutSpecPendingInspBL : BusinessLogicBC
    {
        public PutSpecPendingInspBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update a defect.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecPendingInsp(ref PutSpecPendingInspIP ip, ref PutSpecPendingInspOP op)
        {
            PutTransactionWebNewIP ipdc = new PutTransactionWebNewIP();
            ipdc.vehDefect.PK_ID_VEH_DEFECT = ip.vehdefPkId;
            ipdc.vehDefect.PK_ID_RESP_SHOP = null;
            ipdc.vehDefect.PK_ID_RANK = null;
            ipdc.vehDefect.PK_ID_LINE = Convert.ToDecimal(ip.linePkid);
            ipdc.vehDefect.REINSPECTION_DECISION = ip.reInspDecision;
            ipdc.vehDefect.ACTUAL_VALUE = ip.actualValue;
            ipdc.vehDefect.REMARKS = ip.Remarks;
            ipdc.vehDefect.REPAIRED_BY = string.Empty;
            ipdc.vehDefect.CREATED_BY = ip.createdby;
            ipdc.vehDefect.UPDATE_BY = ip.createdby;
            ipdc.Remarks = ip.Remarks;
            ipdc.respProcessId = Convert.ToInt32(ip.processId);
            ipdc.resplineId = Convert.ToInt32(ip.linePkid);

            PutTransactionWebNewOP opdc = new PutTransactionWebNewOP();
            PutTransactionWebNewBL bl = new PutTransactionWebNewBL(ref dbc);
            rc = bl.PutTransactionWebNew(ref ipdc, ref opdc);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            TB_R_VEH_DEFECT_H DefectHtable = new TB_R_VEH_DEFECT_H();
            if (ip.vehdefPkId != 0)
            {
                whereCondition = "Where PK_ID=" + ip.vehdefPkId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref DefectHtable);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            if (ip.isDefect == true || ip.specFamilyInspectionDetails.Count > 0 || ip.subAssyMarriageDefects.Count>0||ip.subAssyMarriagePendingDefects.Count>0 || DefectHtable.DECLARATION_TYPE==(decimal)Enumerators.VehicleInspection.DeclarationType.PendingCriteriaInspection)
            {
                List<TB_M_DIVISION_MASTER> tmpdiv = new List<TB_M_DIVISION_MASTER>();
                whereCondition = "Where PK_ID=" + ip.divisionid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdiv);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                List<TB_M_DEFECT_RESP_MASTER> tmpdefectresp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = "Where PK_ID=" + tmpdiv[0].PK_ID_DEFECT_RESP_SHOP;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectresp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                
                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                ipd.vehicleVIN = ip.vehicleVIN;
                ipd.shiftId = ip.shiftId;
                ipd.processCode = ip.processCode;
                ipd.lineCode = ip.lineCode;
                ipd.userId = ip.createdby;
                ipd.specInspectionDetails = ip.specInspectionDetails;
                ipd.areaInspectionDetails = ip.areaInspectionDetails;
                ipd.specFamilyInspectionDetails = ip.specFamilyInspectionDetails;
                ipd.DivisionId = (int)ip.divisionid;
                ipd.DefectshopCode = tmpdefectresp[0].DEFECT_RESP_SHOP_CD;
                ipd.subAssyMarriageDefects = ip.subAssyMarriageDefects;
                ipd.subAssyMarriagePendingDefects = ip.subAssyMarriagePendingDefects;
                ipd.QIdivisionId = ip.QIdivisionId;
                if (DefectHtable.PK_ID != 0 && DefectHtable.DECLARATION_TYPE==8)
                {
                    ipd.checkItemId = DefectHtable.PK_ID_CHECKITEM;
                }

                PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                PostInspectionDefectsDetailsBL bl1 = new PostInspectionDefectsDetailsBL(ref dbc);
                rc = bl1.PostInspectionDefectsDetails(ref ipd, ref opd);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            if (ip.isProcessDefect)
            {
                List<TB_R_VEH_PR_SCAN_HIST> tmpVehicle = new List<TB_R_VEH_PR_SCAN_HIST>();
                whereCondition = "WHERE PK_ID_VEHICLE = " + ip.vehiclePKID + " and PK_ID_PROCESS = " + ip.processId + " and ACTION_INITIATED = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpVehicle.Count == 0)
                {
                    TB_R_VEH_ENTRY_COUNT tmpEntry = new TB_R_VEH_ENTRY_COUNT();
                    whereCondition = "WHERE PK_ID_VEHICLE = " + ip.vehiclePKID + " and PK_ID_LINE = " + ip.orgLine;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntry);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    TB_R_VEH_PR_SCAN_HIST tmpDefect = new TB_R_VEH_PR_SCAN_HIST();
                    tmpDefect.VEHICLE_ENTRY = tmpEntry.ENTRY_COUNT == 0 ? 1 : Convert.ToDecimal(tmpEntry.ENTRY_COUNT);
                    tmpDefect.PK_ID_VEHICLE = ip.vehiclePKID;
                    tmpDefect.PK_ID_PROCESS = ip.processId;
                    tmpDefect.LINE_CODE = ip.orgLineCd;
                    tmpDefect.PK_ID_LINE = ip.orgLine;
                    tmpDefect.ACTION_INITIATED = 1;
                    tmpDefect.SCANNED_DATE = DateTime.Now;
                    tmpDefect.SCANNED_BY = ip.createdby;
                    tmpDefect.SCAN_TYPE = "WEB";
                    tmpDefect.PK_ID_DIVISION = ip.divisionid;

                    rc = dbc.Save(ref errorMessage, ref tmpDefect);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    List<decimal> scanIds = tmpDefect.PK_ID!=0? new List<decimal> { tmpDefect.PK_ID }: new List<decimal>();
                    if (scanIds.Count > 0)
                    {
                        PutBCPNewBL bl1 = new PutBCPNewBL(ref dbc);
                        var value = bl1.UpdateProcessSchedule(scanIds, Convert.ToDecimal(ip.vehiclePKID));
                        if (value.rc < 0)
                        {
                            op.returnMessage = value.errorMessage;
                            op.returnValue = value.rc;
                            return value.rc;
                        }
                    }

                }
            }

            return rc;
        }
    }
}
