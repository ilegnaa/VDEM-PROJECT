using System;
using System.Collections.Generic;
using System.Data;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PostInlineRepairDefectDetailsBL : BusinessLogicBC
    {
        public PostInlineRepairDefectDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int InlineRepairDefectDetails(ref PostInlineRepairDefectIP ip, ref PostInlineRepairDefectOP op)
        {
            try
            {
                TB_R_SUBASSEMBLY tmpsubassy = new TB_R_SUBASSEMBLY();
                TB_R_VEHICLE tmpvehicle = new TB_R_VEHICLE(); 
                TB_R_SUBASSEMBLY subassy = new TB_R_SUBASSEMBLY();
                if (String.IsNullOrEmpty(ip.REPAIRED_AUTH_BY))
                {
                    op.returnMessage = "Please Enter Repaired By TKM ID";
                    op.returnValue = -10;
                    return rc;
                }
                if (ip.IsSubassy)
                {
                    whereCondition = "Where PK_ID=" + ip.PK_ID_SUBASSEMBLY;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (ip.PK_ID_SUBASSEMBLY == 0)
                    {
                        op.returnMessage = "Repair Action Failed!.Please Scan the valid SubAssembly Part No ";
                        op.returnValue = -10;
                        return rc;
                    }
                    if ( tmpsubassy.PK_ID > 0 && tmpsubassy.PK_ID_VEHICLE != 0)
                    {
                        TB_R_VEHICLE tmpvehicle1 = new TB_R_VEHICLE();
                        whereCondition = "Where PK_ID=" + tmpsubassy.PK_ID_VEHICLE;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle1);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpvehicle1.IS_VEHICLE_IN_QI == true)
                        {
                            op.returnMessage = "Repair Action Failed!.The vehicle entered the Quality Control Division.";
                            op.returnValue = -10;
                            return rc;
                        }
                    }
                }
                else
                {               
                    whereCondition = "Where PK_ID=" + ip.PK_ID_VEHICLE;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpvehicle.IS_VEHICLE_IN_QI == true)
                    {
                        op.returnMessage = "Repair Action Failed!.The vehicle entered the Quality Control Division.";
                        op.returnValue = -10;
                        return rc;
                    }
                }
                List<TB_R_VEH_DEFECT_H> tmpdefect = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = "Where PK_ID=" + ip.PK_ID_VEH_DEFECT_H;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefect);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpdefect[0].DECLARATION_TYPE == 9 && ip.REINSPECTION_DECISION!= "Repair In-Complete" && ip.REINSPECTION_DECISION!="Need Repair")
                {
                    whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER='" + ip.subassypartno + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref subassy);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (subassy.PK_ID == 0)
                    {
                        op.returnMessage = "Repair Action Failed!.Please Scan the valid SubAssembly Part No ";
                        op.returnValue = -10;
                        return rc;
                    }
                    else
                    {
                        if (subassy.PK_ID_VEHICLE != 0)
                        {
                            VW_R_VEHICLE tmpvehicle1 = new VW_R_VEHICLE();
                            whereCondition = "Where PK_ID=" + subassy.PK_ID_VEHICLE;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle1);
                            if (rc < 0)
                            {
                                log.Error("Error:" + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            op.returnMessage = "The Defect can't be closed as the Sub-Assembly Part is Docked to VIN:" + tmpvehicle1.VIN;
                            op.returnValue = -10;
                            return rc;
                        }                       
                    }
                }
                TB_M_PROCESS_MASTER tmpprocess = new TB_M_PROCESS_MASTER();
                whereCondition = "Where PK_ID=" + tmpdefect[0].PK_ID_PROCESS;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpprocess);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_R_VEH_DEFECT_D> tmpdefdecision = new List<TB_R_VEH_DEFECT_D>();
                whereCondition = "Where PK_ID_VEH_DEFECT=" + ip.PK_ID_VEH_DEFECT_H + " Order by PK_ID DESC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefdecision);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (ip.REINSPECTION_DECISION == "Repair Complete" || ip.REINSPECTION_DECISION == "Not a Defect")
                {
                    
                    if (tmpdefdecision.Count > 0)
                    {
                        if ((tmpdefdecision[0].REINSPECTION_DECISION == "Not a Defect" || tmpdefdecision[0].REINSPECTION_DECISION == "Repair In-Complete" || tmpdefdecision[0].REINSPECTION_DECISION=="Need Repair") && ip.REINSPECTION_DECISION == "Repair Complete")
                        {
                            TB_R_VEH_DEFECT_D defectd = new TB_R_VEH_DEFECT_D();
                            defectd.PK_ID = 0;
                            defectd.PK_ID_VEH_DEFECT = ip.PK_ID_VEH_DEFECT_H;
                            defectd.PK_ID_LINE = tmpprocess.PK_ID_LINE;
                            defectd.PK_ID_RESP_SHOP = ip.PK_ID_RESP_SHOP;
                            defectd.REPAIRED_BY = ip.REPAIRED_BY;
                            defectd.REINSPECTION_DECISION = ip.REINSPECTION_DECISION;
                            defectd.CREATED_BY = ip.UPDATE_BY;
                            defectd.CREATED_DATE = DateTime.Now;
                            defectd.UPDATE_BY = ip.UPDATE_BY;
                            defectd.UPDATE_DATE = DateTime.Now;
                            defectd.PK_ID_RANK = ip.PK_ID_RANK;
                            defectd.INLINE_REPAIR_COMMENT = ip.Repaircomments;
                            defectd.REPAIRED_AUTH_BY = ip.REPAIRED_AUTH_BY;
                            rc = dbc.Save(ref errorMessage, ref defectd);
                            if (rc < 0)
                            {
                                log.Error("Error:" + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                        else if(tmpdefdecision[0].REINSPECTION_DECISION == "Need Repair" && ip.REINSPECTION_DECISION == "Not a Defect")
                        {
                            TB_R_VEH_DEFECT_D defectd = new TB_R_VEH_DEFECT_D();
                            defectd.PK_ID = 0;
                            defectd.PK_ID_VEH_DEFECT = ip.PK_ID_VEH_DEFECT_H;
                            defectd.PK_ID_LINE = tmpprocess.PK_ID_LINE;
                            defectd.PK_ID_RESP_SHOP = ip.PK_ID_RESP_SHOP;
                            defectd.REPAIRED_BY = ip.REPAIRED_BY;
                            defectd.REINSPECTION_DECISION = ip.REINSPECTION_DECISION;
                            defectd.CREATED_BY = ip.UPDATE_BY;
                            defectd.CREATED_DATE = DateTime.Now;
                            defectd.UPDATE_BY = ip.UPDATE_BY;
                            defectd.UPDATE_DATE = DateTime.Now;
                            defectd.PK_ID_RANK = ip.PK_ID_RANK;
                            defectd.INLINE_REPAIR_COMMENT = ip.Repaircomments;
                            defectd.REPAIRED_AUTH_BY = ip.REPAIRED_AUTH_BY;
                            rc = dbc.Save(ref errorMessage, ref defectd);
                            if (rc < 0)
                            {
                                log.Error("Error:" + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                        else if (tmpdefdecision[0].REINSPECTION_DECISION == "Repair In-Complete" && ip.REINSPECTION_DECISION == "Not a Defect")
                        {
                            op.returnMessage = "Repair is Initiated. Please Complete the Repair";
                            op.returnValue = -11;
                            return rc;
                        }
                        else
                        {
                            op.returnMessage = "Repair Completed. Please Select other defect";
                            op.returnValue = -11;
                            return rc;
                        }
                    }
                    else
                    {
                        TB_R_VEH_DEFECT_D defectd = new TB_R_VEH_DEFECT_D();
                        defectd.PK_ID = 0;
                        defectd.PK_ID_VEH_DEFECT = ip.PK_ID_VEH_DEFECT_H;
                        defectd.PK_ID_LINE = tmpprocess.PK_ID_LINE;
                        defectd.PK_ID_RESP_SHOP = ip.PK_ID_RESP_SHOP;
                        defectd.REPAIRED_BY = ip.REPAIRED_BY;
                        defectd.REINSPECTION_DECISION = ip.REINSPECTION_DECISION;
                        defectd.CREATED_BY = ip.UPDATE_BY;
                        defectd.CREATED_DATE = DateTime.Now;
                        defectd.UPDATE_BY = ip.UPDATE_BY;
                        defectd.UPDATE_DATE = DateTime.Now;
                        defectd.PK_ID_RANK = ip.PK_ID_RANK;
                        defectd.INLINE_REPAIR_COMMENT = ip.Repaircomments;
                        defectd.REPAIRED_AUTH_BY = ip.REPAIRED_AUTH_BY;
                        rc = dbc.Save(ref errorMessage, ref defectd);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    tmpdefect[0].PK_ID_AREA = ip.PK_ID_AREA;
                    tmpdefect[0].PK_ID_DEFECT_CATAGORY = ip.PK_ID_CATEGORY;
                    tmpdefect[0].PK_ID_DEFECT_RANK = ip.PK_ID_RANK;
                    tmpdefect[0].IS_CLOSED = true;
                    rc = dbc.Save(ref errorMessage, ref tmpdefect);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (subassy.PK_ID != 0)
                    {
                        PutMarriageDetails(subassy.PK_ID, tmpdefect[0], ref op, ref ip);
                    }
                }
                else
                {
                    if ((
                        (tmpdefdecision[0].REINSPECTION_DECISION == "Not a Defect"|| tmpdefdecision[0].REINSPECTION_DECISION =="Repair Complete") && (ip.REINSPECTION_DECISION == "Repair In-Complete" || ip.REINSPECTION_DECISION =="Need Repair")
                        ) || (tmpdefdecision[0].REINSPECTION_DECISION == "Repair In-Complete" && ip.REINSPECTION_DECISION == "Need Repair"))
                    {
                        op.returnMessage = "Repair Action failed!. The defect is declared as a "+ tmpdefdecision[0].REINSPECTION_DECISION;
                        op.returnValue = -11;
                        return rc;
                    }
                    TB_R_VEH_DEFECT_D defectd = new TB_R_VEH_DEFECT_D();
                    defectd.PK_ID = 0;
                    defectd.PK_ID_VEH_DEFECT = ip.PK_ID_VEH_DEFECT_H;
                    defectd.PK_ID_LINE = tmpprocess.PK_ID_LINE;
                    defectd.PK_ID_RESP_SHOP = ip.PK_ID_RESP_SHOP;
                    defectd.REPAIRED_BY = ip.REPAIRED_BY;
                    defectd.REINSPECTION_DECISION = ip.REINSPECTION_DECISION;
                    defectd.CREATED_BY = ip.UPDATE_BY;
                    defectd.CREATED_DATE = DateTime.Now;
                    defectd.UPDATE_BY = ip.UPDATE_BY;
                    defectd.UPDATE_DATE = DateTime.Now;
                    defectd.PK_ID_RANK = ip.PK_ID_RANK;
                    defectd.INLINE_REPAIR_COMMENT = ip.Repaircomments;
                    defectd.REPAIRED_AUTH_BY = ip.REPAIRED_AUTH_BY;
                    rc = dbc.Save(ref errorMessage, ref defectd);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    // update defect
                    tmpdefect[0].PK_ID_AREA = ip.PK_ID_AREA;
                    tmpdefect[0].PK_ID_DEFECT_CATAGORY = ip.PK_ID_CATEGORY;
                    tmpdefect[0].PK_ID_DEFECT_RANK = ip.PK_ID_RANK;
                    tmpdefect[0].IS_CLOSED = false;
                    tmpdefect[0].UPDATE_BY = ip.UPDATE_BY;
                    tmpdefect[0].UPDATE_DATE = DateTime.Now;
                    rc = dbc.Save(ref errorMessage, ref tmpdefect);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }

            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = -1;
            }
            return rc;
        }
        public int PutMarriageDetails(decimal PK_ID_SUBASSEMBLY, TB_R_VEH_DEFECT_H tmpdefect, ref PostInlineRepairDefectOP op, ref PostInlineRepairDefectIP ip)
        {
            string SqlQuery = @"
                                 UPDATE TB_R_SUBASSEMBLY SET PK_ID_VEHICLE={0} WHERE PK_ID={1}
                                 UPDATE TB_R_VEHICLE_QUEUE SET PK_ID_VEHICLE={0},IS_ACTIVE=0 WHERE PK_ID_SUBASSY={1}
                                 UPDATE TB_R_VEH_ENTRY_COUNT SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_PR_SCAN_HIST SET PK_ID_VEHICLE={0} WHERE PK_ID_SUBASSEMBLY={1}
                                 UPDATE TB_R_VEH_DEFECT_H SET PK_ID_SUBASSEMBLY={1} WHERE PK_ID={2}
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
            var value = InsertSubAssyPendProcess(PK_ID_SUBASSEMBLY, tmpdefect.PK_ID_VEHICLE, tmpdefect.PK_ID_SUB_ASSY_PART, ip.UPDATE_BY);
            if (value.rc < 0)
            {
                op.returnMessage = value.errorMessage;
                op.returnValue = value.rc;
                return value.rc;
            }

            return rc;
        }
        public (int rc, string errorMessage) InsertSubAssyPendProcess(decimal PK_ID_SUBASSEMBLY, decimal vehicleID, decimal PK_ID_SUB_ASSY_PART, string userid)
        {
            DataTable pendingprocess = new DataTable();
            string sqlquery = @"
                                DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0) = " + PK_ID_SUBASSEMBLY + @"
                                DECLARE @PK_ID_SUB_ASSY_PART NUMERIC(18,0) = " + PK_ID_SUB_ASSY_PART + @"
                                DECLARE @LineID NUMERIC(18,0) 
                                DECLARE @PK_ID_VEHICLE NUMERIC(18,0) = " + vehicleID + @"   
                                DECLARE @USER_ID VARCHAR(50) = '" + userid + @"'
                                DECLARE @ENTRY_COUNT INT
                                DECLARE @MODELID INT 
                                DECLARE @SCANNED_DATETIME DATETIME = GETDATE()
                                SELECT @LineID = PK_ID_LINE FROM TB_M_SUB_ASSEMBLY_PART_MASTER WHERE PK_ID = @PK_ID_SUB_ASSY_PART;
                                SELECT @ENTRY_COUNT = ISNULL(ENTRY_COUNT,0) FROM TB_R_VEH_ENTRY_COUNT WHERE PK_ID_SUBASSEMBLY=@PK_ID_SUBASSEMBLY AND PK_ID_LINE = @LineID
                                DECLARE @PENDINGPROCESS TABLE (
                                        PK_ID_PROCESS NUMERIC(18,0),
                                        PK_ID_SUBASSEMBLY NUMERIC(18,0),
                                        PROCESS_CODE VARCHAR(40) ,
                                        PK_ID_DIVISION NUMERIC(18,0),
	                                    USER_DEPARTMENT_NAME VARCHAR(50),
                                        LINE_CODE VARCHAR(10),
                                        PK_ID_LINE NUMERIC(18,0),
                                        APPLICABLE_SCHEDULE_ID INT null,
                                        DECLARATION_TYPE INT DEFAULT 5
                                    );
                                DECLARE @PROCESS_DECLARATION_TYPE TABLE (
                                    PK_ID_PROCESS NUMERIC(18,0),
                                    DECLARATION_TYPE INT
                                );
                                
                                SELECT TOP 1 @MODELID = CASE WHEN ISNULL(V.KATASHIKI_CD, '') <> '' THEN 
                                                    (SELECT TOP 1 PK_ID_MODEL FROM TB_M_KATASHIKI_MASTER WHERE KATASHIKI_CD = REPLACE(V.KATASHIKI_CD, '-', ''))
                                                ELSE 
                                                    (SELECT TOP 1 PK_ID_MODEL FROM TB_M_SUFFIX_MASTER WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                                            END
                                FROM TB_R_SUBASSEMBLY V
                                WHERE PK_ID = @PK_ID_SUBASSEMBLY

                                INSERT INTO @PENDINGPROCESS
                                SELECT PM.PK_ID AS PK_ID_PROCESS, @PK_ID_SUBASSEMBLY, PM.PROCESS_CODE, PM.PK_ID_DIVISION,UDM.USER_DEPARTMENT_NAME,LM.LINE_CODE,PM.PK_ID_LINE,SC.PK_ID AS APPLICABLE_SCHEDULE_ID,5 FROM TB_M_PROCESS_MASTER PM
                                JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = PM.PK_ID_DEPT
                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                OUTER APPLY (
                                    SELECT TOP 1 SC.PK_ID
                                    FROM TB_M_SCHEDULE SC
                                    WHERE 
                                        SC.IS_ACTIVE = 1
                                        AND SC.PK_ID_PROCESS = PM.PK_ID
                                        AND SC.PK_ID_MODEL = @MODELID
                                        AND (
                                            (SC.SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND @SCANNED_DATETIME >= 
                                                CAST(SC.SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SC.SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                                            OR
                                            (SC.SCHEDULE_IMPLIMENT_TIME IS NULL AND @PK_ID_SUBASSEMBLY >= ISNULL(SC.PK_ID_VEHICLE, SC.PK_ID_SUBASSY))
                                        )
                                    ORDER BY SC.SCHEDULE_IMPLIMENT_DATE DESC, SC.PK_ID DESC
                                ) SC
                                WHERE PM.IS_MANDATORY = 1 AND PM.PK_ID_LINE=@LineID AND LM.IS_SUBLINE=1 AND PM.IS_ACTIVE=1 AND PM.PROCESS_CATEGORY <> 'Manufacturing Process'
                                AND NOT EXISTS (
                                    SELECT 1 FROM TB_R_VEH_PR_SCAN_HIST VSH
                                    WHERE VSH.PK_ID_PROCESS = PM.PK_ID 
                                    AND VSH.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                    AND VSH.ACTION_INITIATED IN(0,1) AND PK_ID_LINE =@LineID
                                )
                                UPDATE PP
                                SET DECLARATION_TYPE = 6
                                FROM @PENDINGPROCESS PP
                                WHERE EXISTS (
                                    SELECT 1
                                    FROM TB_M_SPEC_CHECKLIST_MAPPING SM
                                    WHERE SM.PK_ID_PROCESS = PP.PK_ID_PROCESS AND START_SCHEDULE_PK_ID<=PP.APPLICABLE_SCHEDULE_ID 
	                                AND (END_SCHEDULE_PK_ID IS NOT NULL OR END_SCHEDULE_PK_ID>PP.APPLICABLE_SCHEDULE_ID)
                                )
                                AND NOT EXISTS (
                                    SELECT 1
                                    FROM TB_M_CHECK_ITEM_SFX_PR_MAP CM
                                    WHERE CM.PK_ID_PROCESS = PP.PK_ID_PROCESS AND START_SCHEDULE_PK_ID<=PP.APPLICABLE_SCHEDULE_ID 
	                                AND (END_SCHEDULE_PK_ID IS NOT NULL OR END_SCHEDULE_PK_ID>PP.APPLICABLE_SCHEDULE_ID)
                                );
                                IF EXISTS (SELECT 1 FROM @PENDINGPROCESS)
                                BEGIN
	                                INSERT INTO TB_R_VEH_DEFECT_H (PK_ID_VEHICLE, PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,INSPECTION_DEPT,PK_ID_DIVISION,PK_ID_SUBASSEMBLY)
	                                SELECT @PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,1,PROCESS_CODE,0,@USER_ID,GETDATE(),1,0,USER_DEPARTMENT_NAME,PK_ID_DIVISION,PK_ID_SUBASSEMBLY
	                                FROM @PENDINGPROCESS

	                                INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,ACTION_INITIATED,LINE_CODE,PK_ID_LINE,PK_ID_GROUP,PK_ID_DIVISION,SCAN_TYPE,PK_ID_SUBASSEMBLY,APPLICABLE_SCHEDULE_ID)
	                                SELECT @PK_ID_VEHICLE,PK_ID_PROCESS,GETDATE(),@USER_ID,1,0,LINE_CODE,PK_ID_LINE,null,PK_ID_DIVISION,'WEB',PK_ID_SUBASSEMBLY,APPLICABLE_SCHEDULE_ID FROM @PENDINGPROCESS
                                END
                                ---- LINE END SCAN
                                INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,ACTION_INITIATED,LINE_CODE,PK_ID_LINE,PK_ID_GROUP,PK_ID_DIVISION,SCAN_TYPE,PK_ID_SUBASSEMBLY,APPLICABLE_SCHEDULE_ID)
								SELECT @PK_ID_VEHICLE,0,GETDATE(),@USER_ID,1,1,LINE_CODE,PK_ID,null,PK_ID_DIVISION,'LINE END',@PK_ID_SUBASSEMBLY,null FROM TB_M_LINE_MASTER WHERE PK_ID = @LineID
                                IF NOT EXISTS (SELECT 1  FROM TB_R_VEH_ENTRY_COUNT WHERE PK_ID_SUBASSEMBLY=@PK_ID_SUBASSEMBLY AND PK_ID_LINE = @LineID )
								BEGIN
									INSERT INTO TB_R_VEH_ENTRY_COUNT VALUES (@PK_ID_VEHICLE,@LineID,1,0,@PK_ID_SUBASSEMBLY)
								END

                                ";
            rc = dbc.ExecuteSql(ref errorMessage, sqlquery, ref pendingprocess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                return (rc, errorMessage);
            }

            return (0, "");
        }

    }
}