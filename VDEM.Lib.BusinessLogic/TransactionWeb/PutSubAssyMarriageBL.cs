using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutSubAssyMarriageBL:BusinessLogicBC
    {
        public PutSubAssyMarriageBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PutSubAssyMarriage(ref PutSubAssyMarriageNewIP ip,ref PutSubAssyMarriageNewOP op)
        {
            TB_M_PROCESS_MASTER processvalue = new TB_M_PROCESS_MASTER();
            whereCondition = "WHERE PK_ID =" + ip.PK_ID_PROCESS;
            rc = dbc.Select(ref errorMessage, whereCondition, ref processvalue);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
        //    if (ip.isMarriageCondition)
        //    {
        //        decimal PK_ID_SUBASSEMBLY = 0;
        //        if (ip.SubAssyPartNo != "")
        //        {
        //            TB_R_SUBASSEMBLY tmpsubassembly = new TB_R_SUBASSEMBLY();
        //            whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER='" + ip.SubAssyPartNo + "'";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassembly);
        //            if (rc < 0)
        //            {
        //                log.Error("Error: " + errorMessage);
        //                op.returnMessage = errorMessage;
        //                op.returnValue = rc;
        //                return rc;
        //            }
        //            if (tmpsubassembly.PK_ID == 0)
        //            {
        //                op.returnMessage = "Please Scan the valid SubAssembly Part No ";
        //                op.returnValue = -10;
        //                return rc;
        //            }
        //            else
        //            {
        //                if (tmpsubassembly.PK_ID_VEHICLE != 0)
        //                {
        //                    TB_R_VEHICLE tmpvehicle = new TB_R_VEHICLE();
        //                    whereCondition = "Where PK_ID=" + tmpsubassembly.PK_ID_VEHICLE;
        //                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
        //                    if (rc < 0)
        //                    {
        //                        log.Error("Error:" + errorMessage);
        //                        op.returnMessage = errorMessage;
        //                        op.returnValue = rc;
        //                        return rc;
        //                    }
        //                    op.returnMessage = "The Defect can't be closed as the Sub-Assembly Part is already linked to VIN:" + tmpvehicle.VIN;
        //                    op.returnValue = -10;
        //                    return rc;
        //                }
        //                PK_ID_SUBASSEMBLY = tmpsubassembly.PK_ID;
        //            }
        //        }
        //        if(PK_ID_SUBASSEMBLY != 0)
        //        {
        //            string SqlQuery = @"
        //                         UPDATE TB_R_SUBASSEMBLY SET PK_ID_VEHICLE={0} WHERE PK_ID={1}
        //                         UPDATE TB_R_VEHICLE_QUEUE SET PK_ID_VEHICLE={0},IS_ACTIVE=0 WHERE PK_ID_SUBASSY={1}
        //                         UPDATE TB_R_VEH_ENTRY_COUNT SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
        //                         UPDATE TB_R_VEH_PR_SCAN_HIST SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
        //                         UPDATE TB_R_VEH_DEFECT_H SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
        //                         UPDATE TB_R_HENKATEN_DETAILS
        //                                SET 
        //                                    START_PK_ID_VEHICLE = CASE 
        //                                        WHEN START_PK_ID_SUB_ASSY = {1} THEN {0} 
        //                                        ELSE START_PK_ID_VEHICLE 
        //                                    END,
        //                                    END_PK_ID_VEHICLE = CASE 
        //                                        WHEN END_PK_ID_SUB_ASSY = {1} THEN {0} 
        //                                        ELSE END_PK_ID_VEHICLE 
        //                                    END
        //                                WHERE 
        //                                    START_PK_ID_SUB_ASSY = {1} 
        //                                    OR END_PK_ID_SUB_ASSY = {1} 
        //                        UPDATE TB_R_HENKATEN_VEHICLE_MAP SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSY={1}

        //                        UPDATE TB_R_VEH_DEFECT_H SET PK_ID_SUBASSEMBLY={1},IS_CLOSED=1 WHERE PK_ID_VEHICLE={0} AND PK_ID={2}
        //                        INSERT INTO TB_R_VEH_DEFECT_D(PK_ID_VEH_DEFECT,PK_ID_LINE,REINSPECTION_DECISION,CREATED_BY,CREATED_DATE)
								//VALUES({2},{3},'RE-INSPECTION COMPLETE',{4},GETDATE())

        //                         ";
        //            List<string> param = new List<string>();
        //            param.Add(ip.vehiclePKID.ToString());
        //            param.Add(PK_ID_SUBASSEMBLY.ToString());
        //            param.Add(ip.PK_ID_VEH_DEFECT.ToString());
        //            param.Add(processvalue.PK_ID_LINE.ToString());
        //            param.Add(ip.createdby);
        //            SqlQuery = String.Format(SqlQuery, param.ToArray());
        //            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
        //            if (rc < 0)
        //            {
        //                log.Error("Error:" + errorMessage);
        //                op.returnMessage = errorMessage;
        //                op.returnValue = rc;
        //                return rc;
        //            }
        //        }
        //        return rc;
        //    }
        //    else
           // {
                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                ipd.vehicleVIN = ip.vehicleVIN;
                ipd.shiftId = ip.shiftId;
                ipd.processCode = processvalue.PROCESS_CODE;
                ipd.lineCode = ip.linecode;
                ipd.userId = ip.createdby;
                ipd.DefectshopCode = ip.shopcode;
                ipd.DivisionId = (int)ip.divisionid;
                ipd.QIdivisionId = ip.QIdivisionId;
                ipd.subAssyMarriageDefects = new List<SubAssyMarriageDefectDetails>
                {
                    new SubAssyMarriageDefectDetails
                    {
                        subAssyPartID = (int)ip.SubPartMasterPkId,
                        defectDescription = !ip.isMarriageCondition?ip.defectDescription:"",
                        SUB_ASSY_PART_NUM = ip.isMarriageCondition?ip.SubAssyPartNo:""
                    }
                }; 
                PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                PostInspectionDefectsDetailsBL bl = new PostInspectionDefectsDetailsBL(ref dbc);
                rc = bl.PostInspectionDefectsDetails(ref ipd, ref opd);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
           // }
        }
    }
}
