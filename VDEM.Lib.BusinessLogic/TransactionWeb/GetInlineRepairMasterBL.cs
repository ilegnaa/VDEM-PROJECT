using System;
using System.Collections.Generic;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetInlineRepairMasterBL:BusinessLogicBC
    {
        public GetInlineRepairMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public  int GetInlineRepairMaster(ref GetInlineRepairMasterIP ip, ref GetInlineRepairMasterOP op)
        {
            List<TB_M_PLANT_MASTER> plantMaster = new List<TB_M_PLANT_MASTER> ();
            whereCondition = "Where PK_ID>0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref plantMaster);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = plantMaster;

            List<TB_M_DIVISION_MASTER> divisionMaster = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref divisionMaster);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = divisionMaster;

            List<TB_M_USER_MASTER> userMaster = new List<TB_M_USER_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref userMaster);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.userMaster = userMaster;

            if (ip.Scantype == "Vehicle" || ip.Scantype== "SubAssy")
            {
                List<TB_M_DEFECT_RESP_MASTER> defectrespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref defectrespMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.defectrespMaster = defectrespMaster;
                if(ip.Scantype== "SubAssy")
                {
                    VW_R_SUBASSEMBLY tmpsubassy = new VW_R_SUBASSEMBLY();
                    whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER='"+ip.VIN+"'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    op.subAssyData = tmpsubassy;
                    if (tmpsubassy.PK_ID_VEHICLE != 0)
                    {
                        VW_R_VEHICLE vehicleData = new VW_R_VEHICLE();
                        whereCondition = "Where PK_ID=" + tmpsubassy.PK_ID_VEHICLE;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleData);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        op.vehicleData = vehicleData;
                    }
                }
                else
                {
                    VW_R_VEHICLE vehicleData = new VW_R_VEHICLE();
                    whereCondition = "Where VIN='" + ip.VIN + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleData);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    op.vehicleData = vehicleData;
                }
                
            }
            else
            {
                List<TB_M_LINE_MASTER> lineMaster = new List<TB_M_LINE_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref lineMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.lineMaster = lineMaster;

                List<TB_M_GROUP_MASTER> groupMaster = new List<TB_M_GROUP_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref groupMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.groupMaster = groupMaster;

                List<TB_M_PROCESS_MASTER> processMaster = new List<TB_M_PROCESS_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref processMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.processMaster = processMaster;
                List<TB_M_SHIFT_MASTER> shiftMaster = new List<TB_M_SHIFT_MASTER>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref shiftMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.shiftMaster = shiftMaster;
                List<TB_M_PROCESS_GROUP_MAP> processgroupMaster = new List<TB_M_PROCESS_GROUP_MAP>();
                whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref processgroupMaster);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.processgroupMaster = processgroupMaster;

            }

            return rc;
        }
    }
}