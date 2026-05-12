using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionWebNewBL : BusinessLogicBC
    {
        public PutTransactionWebNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new TransactionWeb master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransactionWebNew(ref PutTransactionWebNewIP ip, ref PutTransactionWebNewOP op)
        {
            decimal PK_ID_SUBASSEMBLY = 0;
            List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
            whereCondition = "WHERE PK_ID = " + ip.vehDefect.PK_ID_VEH_DEFECT.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (ip.familyDefect == true && (ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect"))
            {
                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                ipd.vehicleVIN = ip.vehicleVIN;
                ipd.shiftId = ip.shiftId;
                ipd.processCode = ip.processCode;
                ipd.lineCode = ip.lineCode;
                ipd.userId = ip.vehDefect.UPDATE_BY;
                ipd.specFamilyInspectionDetails = ip.specFamilyInspectionDetails;
                ipd.DivisionId = Convert.ToInt32(tmpDefectH[0].PK_ID_DIVISION);
                PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                PostInspectionDefectsDetailsBL bl1 = new PostInspectionDefectsDetailsBL(ref dbc);
                ipd.Inspection_Decision = ip.vehDefect.REINSPECTION_DECISION;
                rc = bl1.PostInspectionDefectsDetails(ref ipd, ref opd);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                return rc;
            }
            if (ip.SubassyPart != "")
            {
                TB_R_SUBASSEMBLY tmpsubassembly = new TB_R_SUBASSEMBLY();
                whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER='" + ip.SubassyPart + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassembly);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpsubassembly.PK_ID == 0)
                {
                    op.returnMessage = "Repair Action Failed!.Please Scan the valid SubAssembly Part No ";
                    op.returnValue = -10;
                    return rc;
                }
                else
                {
                    if (tmpsubassembly.PK_ID_VEHICLE != 0)
                    {
                        TB_R_VEHICLE tmpvehicle1 = new TB_R_VEHICLE();
                        whereCondition = "Where PK_ID=" + tmpsubassembly.PK_ID_VEHICLE;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle1);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.returnMessage = "The Defect can't be closed as the Sub-Assembly Part is already linked to VIN:" + tmpvehicle1.VIN;
                        op.returnValue = -10;
                        return rc;
                    }
                    PK_ID_SUBASSEMBLY = tmpsubassembly.PK_ID;
                }
            }

            if (tmpDefectH.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.vehDefect.PK_ID_VEH_DEFECT.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpDefectH[0].IS_CLOSED == true)
            {
                op.returnMessage = "Defect No: " + ip.vehDefect.PK_ID_VEH_DEFECT.ToString() + " is already closed by:" + tmpDefectH[0].UPDATE_BY;
                op.returnValue = -5;
                return -5;
            }

            if ((ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect" || ip.vehDefect.REINSPECTION_DECISION=="Repair Complete" ||
                ip.vehDefect.REINSPECTION_DECISION.Contains("RE-INSPECTION COMPLETE") == true) && ip.isEdit == false)
            {
                tmpDefectH[0].IS_CLOSED = true;
                tmpDefectH[0].UPDATE_DATE = DateTime.Now;
                tmpDefectH[0].UPDATE_BY = ip.vehDefect.UPDATE_BY;
                tmpDefectH[0].PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                tmpDefectH[0].PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;
                rc = dbc.Save(ref errorMessage, ref tmpDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                
            }
            else if ((ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect" || ip.vehDefect.REINSPECTION_DECISION == "Repair Complete" ||
                ip.vehDefect.REINSPECTION_DECISION.Contains("RE-INSPECTION COMPLETE") == true) && ip.isEdit == true)
            {
                tmpDefectH[0].ABNORMILITY_CONDITION = ip.abCondition;
                tmpDefectH[0].DEFECT_CATAGORY = ip.defCategory;
                tmpDefectH[0].PK_ID_AREA = Convert.ToDecimal(ip.areaPkId);
                tmpDefectH[0].VEHICLE_AREA = ip.areaMain;
                tmpDefectH[0].VEHICLE_ZONE = ip.zone;
                tmpDefectH[0].IS_CLOSED = true;
                tmpDefectH[0].UPDATE_DATE = DateTime.Now;
                tmpDefectH[0].UPDATE_BY = ip.vehDefect.UPDATE_BY;

                tmpDefectH[0].PK_ID_CONDITION = Convert.ToDecimal(ip.abConditionPkId);
                tmpDefectH[0].PK_ID_DEFECT_CATAGORY = Convert.ToDecimal(ip.defCategoryPkId);
                tmpDefectH[0].PK_ID_VEHICLE_ZONE = Convert.ToDecimal(ip.zonePkId);
                tmpDefectH[0].PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                tmpDefectH[0].PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;

                rc = dbc.Save(ref errorMessage, ref tmpDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (PK_ID_SUBASSEMBLY != 0)
                {
                    PutMarriageDetails(PK_ID_SUBASSEMBLY, tmpDefectH[0], ref op, ref ip);
                }
            }
            else if (ip.isEdit == true)
            {
                tmpDefectH[0].ABNORMILITY_CONDITION = ip.abCondition;
                tmpDefectH[0].DEFECT_CATAGORY = ip.defCategory;
                tmpDefectH[0].PK_ID_AREA = Convert.ToDecimal(ip.areaPkId);
                tmpDefectH[0].VEHICLE_AREA = ip.areaMain;
                tmpDefectH[0].VEHICLE_ZONE = ip.zone;
                tmpDefectH[0].UPDATE_DATE = DateTime.Now;
                tmpDefectH[0].UPDATE_BY = ip.vehDefect.UPDATE_BY;

                tmpDefectH[0].PK_ID_CONDITION = Convert.ToDecimal(ip.abConditionPkId);
                tmpDefectH[0].PK_ID_DEFECT_CATAGORY = Convert.ToDecimal(ip.defCategoryPkId);
                tmpDefectH[0].PK_ID_VEHICLE_ZONE = Convert.ToDecimal(ip.zonePkId);
                tmpDefectH[0].PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                tmpDefectH[0].PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;

                rc = dbc.Save(ref errorMessage, ref tmpDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                
            }
            if (!String.IsNullOrEmpty(tmpDefectH[0].PK_ID_DEFECT_REF.ToString()) && tmpDefectH[0].PK_ID_DEFECT_REF.ToString()!="0")
            {
                List<TB_R_VEH_DEFECT_H> tmpprevDefectH = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = "WHERE PK_ID = " + tmpDefectH[0].PK_ID_DEFECT_REF.ToString();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpprevDefectH);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if ((ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect" ||
                ip.vehDefect.REINSPECTION_DECISION.Contains("RE-INSPECTION COMPLETE") == true) && ip.isEdit == false)
                {
                    tmpprevDefectH[0].IS_CLOSED = true;
                    tmpprevDefectH[0].UPDATE_DATE = DateTime.Now;
                    tmpprevDefectH[0].UPDATE_BY = ip.vehDefect.UPDATE_BY;
                    tmpprevDefectH[0].PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                    tmpprevDefectH[0].PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;
                    rc = dbc.Save(ref errorMessage, ref tmpprevDefectH);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                else if ((ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect" ||
                ip.vehDefect.REINSPECTION_DECISION.Contains("RE-INSPECTION COMPLETE") == true) && ip.isEdit == true)
                {
                    tmpprevDefectH[0].ABNORMILITY_CONDITION = ip.abCondition;
                    tmpprevDefectH[0].DEFECT_CATAGORY = ip.defCategory;
                    tmpprevDefectH[0].PK_ID_AREA = Convert.ToDecimal(ip.areaPkId);
                    tmpprevDefectH[0].VEHICLE_AREA = ip.areaMain;
                    tmpprevDefectH[0].VEHICLE_ZONE = ip.zone;
                    tmpprevDefectH[0].IS_CLOSED = true;
                    tmpprevDefectH[0].UPDATE_DATE = DateTime.Now;
                    tmpprevDefectH[0].UPDATE_BY = ip.vehDefect.UPDATE_BY;

                    tmpprevDefectH[0].PK_ID_CONDITION = Convert.ToDecimal(ip.abConditionPkId);
                    tmpprevDefectH[0].PK_ID_DEFECT_CATAGORY = Convert.ToDecimal(ip.defCategoryPkId);
                    tmpprevDefectH[0].PK_ID_VEHICLE_ZONE = Convert.ToDecimal(ip.zonePkId);
                    tmpprevDefectH[0].PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                    tmpprevDefectH[0].PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;

                    rc = dbc.Save(ref errorMessage, ref tmpprevDefectH);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }  
            }

            List<TB_R_VEH_DEFECT_D> tmpDefect = new List<TB_R_VEH_DEFECT_D>();
            ip.vehDefect.PK_ID_RESP_SHOP = ip.vehDefect.PK_ID_RESP_SHOP == 0 ? null : ip.vehDefect.PK_ID_RESP_SHOP;
            ip.vehDefect.PK_ID_RANK = ip.vehDefect.PK_ID_RANK == 0 ? null : ip.vehDefect.PK_ID_RANK;
            ip.vehDefect.CREATED_DATE = DateTime.Now;
            ip.vehDefect.UPDATE_DATE = DateTime.Now;
            
            tmpDefect.Add(ip.vehDefect);

            rc = dbc.Save(ref errorMessage, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehDefect = tmpDefect[0];
            if ((ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok" || ip.vehDefect.REINSPECTION_DECISION == "Not a Defect")&& tmpDefectH[0].PK_ID_DEFECT_REF.ToString() != "0" && !String.IsNullOrEmpty(tmpDefectH[0].PK_ID_DEFECT_REF.ToString()))
            {
                TB_R_VEH_DEFECT_D tmpprevDefect = new TB_R_VEH_DEFECT_D();
                tmpprevDefect.PK_ID_VEH_DEFECT = tmpDefectH[0].PK_ID_DEFECT_REF;
                tmpprevDefect.PK_ID_LINE = ip.vehDefect.PK_ID_LINE;
                tmpprevDefect.REPAIRED_BY = ip.vehDefect.REPAIRED_BY;
                tmpprevDefect.ACTUAL_VALUE = ip.vehDefect.ACTUAL_VALUE;
                tmpprevDefect.REINSPECTION_COUNT = ip.vehDefect.REINSPECTION_COUNT;
                tmpprevDefect.REMARKS = ip.vehDefect.REMARKS;
                tmpprevDefect.REPAIRED_AUTH_BY = ip.vehDefect.REPAIRED_BY;
                if (ip.vehDefect.REINSPECTION_DECISION == "Confirmed Ok")
                {
                    tmpprevDefect.REINSPECTION_DECISION = "Repaired & Confirmed Ok";
                }
                else
                {
                    tmpprevDefect.REINSPECTION_DECISION = "Not a Defect";
                }
                tmpprevDefect.PK_ID_RESP_SHOP = ip.vehDefect.PK_ID_RESP_SHOP == 0 ? null : ip.vehDefect.PK_ID_RESP_SHOP;
                tmpprevDefect.PK_ID_RANK = ip.vehDefect.PK_ID_RANK == 0 ? null : ip.vehDefect.PK_ID_RANK;
                tmpprevDefect.CREATED_BY = ip.vehDefect.CREATED_BY;
                tmpprevDefect.CREATED_DATE = DateTime.Now;
                tmpprevDefect.UPDATE_BY = ip.vehDefect.UPDATE_BY;
                tmpprevDefect.UPDATE_DATE = DateTime.Now;
                rc = dbc.Save(ref errorMessage, ref tmpprevDefect);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            return rc;
        }
        public int PutMarriageDetails(decimal PK_ID_SUBASSEMBLY, TB_R_VEH_DEFECT_H tmpdefect, ref PutTransactionWebNewOP op, ref PutTransactionWebNewIP ip)
        {
            string SqlQuery = @"
                                 UPDATE TB_R_SUBASSEMBLY SET PK_ID_VEHICLE={0} WHERE PK_ID={1}
                                 UPDATE TB_R_VEHICLE_QUEUE SET PK_ID_VEHICLE={0},IS_ACTIVE=0 WHERE PK_ID_SUBASSY={1}
                                 UPDATE TB_R_VEH_ENTRY_COUNT SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_PR_SCAN_HIST SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_DEFECT_H SET PK_ID_SUBASSEMBLY={1},IS_CLOSED=1 WHERE PK_ID={2}
                                 UPDATE TB_R_VEH_DEFECT_H SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_HENKATEN_DETAILS
                                        SET 
                                            START_PK_ID_VEHICLE = CASE 
                                                WHEN START_PK_ID_SUB_ASSY = {1} THEN {0} 
                                                ELSE START_PK_ID_VEHICLE 
                                            END,
                                            END_PK_ID_VEHICLE = CASE 
                                                WHEN END_PK_ID_SUB_ASSY = {1} THEN {0} 
                                                ELSE END_PK_ID_VEHICLE 
                                            END
                                        WHERE 
                                            START_PK_ID_SUB_ASSY = {1} 
                                            OR END_PK_ID_SUB_ASSY = {1} 
                                UPDATE TB_R_HENKATEN_VEHICLE_MAP SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSY={1}
                                UPDATE TB_R_CRITICAL_CHECKITEMS SET PK_ID_VEHICLE={0} WHERE PK_ID_SUB_ASSY={1}
                                 ";
            List<string> param = new List<string>();
            param.Add(tmpdefect.PK_ID_VEHICLE.ToString());
            param.Add(PK_ID_SUBASSEMBLY.ToString());
            param.Add(tmpdefect.PK_ID.ToString());
            SqlQuery = String.Format(SqlQuery, param.ToArray());
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            PostInlineRepairDefectDetailsBL bl = new PostInlineRepairDefectDetailsBL(ref dbc);
            var value = bl.InsertSubAssyPendProcess(PK_ID_SUBASSEMBLY, tmpdefect.PK_ID_VEHICLE, tmpdefect.PK_ID_SUB_ASSY_PART, ip.vehDefect.UPDATE_BY);
            if (value.rc < 0)
            {
                op.returnMessage = value.errorMessage;
                op.returnValue = value.rc;
                return value.rc;
            }
            return rc;
        }
        public int PutTransactionWebUpdate(ref PutTransactionWebNewIP ip, ref PutTransactionWebNewOP op)
        {
            TB_R_VEH_DEFECT_D tmpDef = new TB_R_VEH_DEFECT_D();
            whereCondition = " Where PK_ID = '" + ip.vehDefect.PK_ID + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDef);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            string DefHpkid = tmpDef.PK_ID_VEH_DEFECT.ToString();

            try
            {
                if (tmpDef.REINSPECTION_DECISION == "Confirmed Ok" || tmpDef.REINSPECTION_DECISION == "Not a Defect" || tmpDef.REINSPECTION_DECISION=="Repair Complete")
                {
                    TB_R_VEH_DEFECT_D defectDTable = new TB_R_VEH_DEFECT_D();
                    defectDTable = tmpDef;
                    defectDTable.PK_ID = 0;
                    defectDTable.PK_ID_RESP_SHOP = ip.vehDefect.PK_ID_RESP_SHOP == 0 ? null : ip.vehDefect.PK_ID_RESP_SHOP;
                    defectDTable.PK_ID_RANK = ip.vehDefect.PK_ID_RANK == 0 ? null : ip.vehDefect.PK_ID_RANK;
                    defectDTable.REPAIRED_BY = ip.vehDefect.REPAIRED_BY;
                    defectDTable.REMARKS = ip.vehDefect.REMARKS;
                    defectDTable.REINSPECTION_COUNT = ip.vehDefect.REINSPECTION_COUNT;
                    defectDTable.ACTUAL_VALUE = ip.vehDefect.ACTUAL_VALUE;
                    defectDTable.UPDATE_DATE = DateTime.Now;
                    defectDTable.UPDATE_BY = ip.vehDefect.UPDATE_BY;
                    defectDTable.REPAIRED_AUTH_BY = ip.vehDefect.REPAIRED_AUTH_BY;
                    rc = dbc.Save(ref errorMessage, ref defectDTable);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if(ip.isEdit == true)
                    {
                        TB_R_VEH_DEFECT_H tmpDefectH = new TB_R_VEH_DEFECT_H();
                        whereCondition = "WHERE PK_ID = " + DefHpkid;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        tmpDefectH.ABNORMILITY_CONDITION = ip.abCondition;
                        tmpDefectH.DEFECT_CATAGORY = ip.defCategory;
                        tmpDefectH.PK_ID_AREA = Convert.ToDecimal(ip.areaPkId);
                        tmpDefectH.VEHICLE_AREA = ip.areaMain;
                        tmpDefectH.VEHICLE_ZONE = ip.zone;

                        tmpDefectH.PK_ID_CONDITION = Convert.ToDecimal(ip.abConditionPkId);
                        tmpDefectH.PK_ID_DEFECT_CATAGORY = Convert.ToDecimal(ip.defCategoryPkId);
                        tmpDefectH.PK_ID_VEHICLE_ZONE = Convert.ToDecimal(ip.zonePkId);
                        tmpDefectH.PK_ID_DEFECT_RESP_LINE = ip.resplineId;
                        tmpDefectH.PK_ID_DEFECT_RESP_PROCESS = ip.respProcessId;

                        rc = dbc.Save(ref errorMessage, ref tmpDefectH);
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
            catch (Exception ex)
            {
                log.Error("Error: " + ex.Message);
                op.returnMessage = "Failed";
                op.returnValue = -2;
                return rc;
            }

            return rc;
        }
    }
}
