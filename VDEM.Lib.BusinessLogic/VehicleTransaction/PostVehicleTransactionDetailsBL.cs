using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.TransactionWeb;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;
using VDEM.Lib.Interface.VehicleTransaction;
using VDEM.Lib.Interface.VehicleInspection;
using VDEM.Lib.BusinessLogic.VehicleInspection;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Database.Enumerators;
using DocumentFormat.OpenXml.Wordprocessing;
using VDEM.Lib.BusinessLogic.Report;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System.IO;
using System.Security.Policy;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class PostVehicleTransactionDetailsBL : BusinessLogicBC
    {
        public PostVehicleTransactionDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save vehicle transaction details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
       
        public int PostVehicleTransactionDetails(ref PostVehicleTransactionDetailsIP ip, ref PostVehicleTransactionDetailsOP op)
        {
            string SqlQuery = string.Empty;
            DataTable tmpdtTable = new DataTable();
            DataTable tmpIsVehInAssyTable = new DataTable();
            string pendingDefectsInOtherLineQry = string.Empty;
            string vehicleSequenceQry = string.Empty;
            string reEntryCountupdtInDefectStatusChngLine = string.Empty;
            List<string> sParams = new List<string>();
            List<string> QueryLists = new List<string>();
            List<string> sParamValues = new List<string>();
            TB_R_VEHICLE tbrVehDtls = new TB_R_VEHICLE();
            TB_M_AREA_MASTER tB_M_AREA_MAIN = new TB_M_AREA_MASTER();
            TB_R_SUBASSEMBLY tbrSubAssyDtls = new TB_R_SUBASSEMBLY();
            TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            List<TB_M_LINE_MASTER> tbLineLists = new List<TB_M_LINE_MASTER>();
            List<TB_R_VEH_ENTRY_COUNT> EntryCountLists = new List<TB_R_VEH_ENTRY_COUNT>();
            TB_M_LINE_MASTER tbmLineDtls = new TB_M_LINE_MASTER();
            TB_M_GROUP_MASTER tbmGrpDtls = new TB_M_GROUP_MASTER();
            List<String> QuerLists = new List<String>();
            DataSet oDsResults = new DataSet();
            string marriageProcessListQuery = string.Empty;
            decimal PK_ID_LINE = 0;
            PostVehicleApplicableIdDetailsOP rca = new PostVehicleApplicableIdDetailsOP();
            DateTime ServerDateTime = DateTime.Now;

            try
            {
                #region Check KAKU status
                if (ip.isSubAssy)
                {
                    TB_R_SUBASSEMBLY tmpSubAssy = new TB_R_SUBASSEMBLY();
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssy);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpSubAssy == null || tmpSubAssy.PK_ID == 0)
                    {
                        TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
                        whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                        {
                            if (ip.is_Inline_Repair)
                            {
                                op.returnMessage = "Vehicle KAKU completed. No Repair possible.";
                            }
                            else
                            {
                                op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
                            }
                            op.returnValue = -2;
                            return rc;
                        }

                    }





                }
                else
                {
                    TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
                    whereCondition = " where VIN = '" + ip.vin + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpVehicle == null || tmpVehicle.PK_ID == 0)
                    {
                        TB_R0_VEHICLE tmpR0Vehicle = new TB_R0_VEHICLE();
                        whereCondition = " where VIN = '" + ip.vin + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpR0Vehicle != null && tmpR0Vehicle.PK_ID > 0)
                        {
                            if (ip.is_Inline_Repair)
                            {
                                op.returnMessage = "Vehicle KAKU completed. No Repair possible.";
                            }
                            else
                            {
                                op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
                            }
                            op.returnValue = -2;
                            return rc;
                        }

                    }
                    else if (tmpVehicle.KAKU_STATUS == true)
                    {
                        if (ip.is_Inline_Repair)
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Repair possible.";
                        }
                        else
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
                        }
                        op.returnValue = -2;
                        return rc;

                    }
                }
                #endregion


                #region Data Construction
                if (ip.isSubAssy)
                {
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbrSubAssyDtls);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (ip.is_Inline_Repair || ip.is_Pending_Inspection)
                    {
                        if(tbrSubAssyDtls == null || tbrSubAssyDtls.PK_ID <= 0)
                        {
                            op.returnMessage = "Scanned Sub Assy Part does not exist in VDEM";
                            op.returnValue = -2;
                            return rc;
                        }
                        

                    
                    }
                }
                else
                {
                    whereCondition = " where VIN = '" + ip.vin + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (ip.is_Inline_Repair || ip.is_Pending_Inspection)
                    {
                        if (tbrVehDtls == null || tbrVehDtls.PK_ID <= 0)
                        {
                            op.returnMessage = "Scanned Vehicle does not exist in VDEM";
                            op.returnValue = -2;
                            return rc;
                        }
                    }
                        
                    

                }
                if (ip.is_Inline_Repair||ip.is_Pending_Inspection)
                {
                    if (ip.line_Id > 0)
                    {
                        whereCondition = " WHERE PK_ID = '" + ip.line_Id + "' AND IS_ACTIVE = 1";
                        tbmLineDtls = new TB_M_LINE_MASTER();
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmLineDtls);
                        if (rc < 0)
                        {
                            op.returnValue = -2;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (tbmLineDtls == null || tbmLineDtls.PK_ID == 0)
                        {
                            op.returnMessage = "Invalid line code";
                            op.returnValue = -1;
                            return rc;
                        }

                    }
                    else if (ip.group_Id > 0)
                    {
                        whereCondition = " WHERE PK_ID = '" + ip.group_Id + "' AND IS_ACTIVE = 1";
                        tbmGrpDtls = new TB_M_GROUP_MASTER();
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmGrpDtls);
                        if (rc < 0)
                        {
                            op.returnValue = -2;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (tbmGrpDtls == null || tbmGrpDtls.PK_ID == 0)
                        {
                            op.returnMessage = "Invalid group code";
                            op.returnValue = -1;
                            return rc;
                        }
                    }
                    else if (ip.process_Id > 0)
                    {
                        whereCondition = " WHERE PK_ID = '" + ip.process_Id + "' AND IS_ACTIVE = 1";
                        tbmProcessDtls = new TB_M_PROCESS_MASTER();
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
                        if (rc < 0)
                        {
                            op.returnValue = -2;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (tbmProcessDtls == null || tbmProcessDtls.PK_ID == 0)
                        {
                            op.returnMessage = "Invalid process code";
                            op.returnValue = -1;
                            return rc;
                        }
                    }

                }
                else
                {
                    whereCondition = " WHERE PROCESS_CODE = '" + ip.processCode + "' AND IS_ACTIVE = 1";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (tbmProcessDtls == null || tbmProcessDtls.PK_ID == 0)
                    {
                        op.returnMessage = "Invalid process code";
                        op.returnValue = -1;
                        return rc;
                    }

                }

                #endregion

                #region Validation Line Entry Open defects
                if (tbrVehDtls != null && tbrVehDtls.PK_ID > 0 && !ip.is_Inline_Repair && !ip.is_Pending_Inspection)
                {
                    pendingDefectsInOtherLineQry = @"DECLARE @PK_ID_VEHICLE INT
                                                    DECLARE @PK_ID_LINE INT
                                                    DECLARE @IS_SUBASSY BIT
                                                    DECLARE @PK_ID_SUB_ASSY INT

                                                    SET @PK_ID_LINE = {0}
                                                    SET @PK_ID_VEHICLE = {1}
                                                    SET @IS_SUBASSY = {2}        
                                                    SET @PK_ID_SUB_ASSY = {3}  

                                                    SELECT TOP 1 VDH.PK_ID FROM TB_R_VEH_DEFECT_H VDH WITH (NOLOCK)
                                                    JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON VDH.PK_ID_PROCESS = PM.PK_ID 
                                                    JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON LM.PK_ID = PM.PK_ID_LINE
                                                    WHERE PM.PK_ID_LINE NOT IN(@PK_ID_LINE) AND DECLARATION_TYPE IN(1,2,3,4,9) AND ISNULL(LM.DEFECT_VALIDATION,0) = 1 AND VDH.IS_CLOSED = 0 
                                                    AND (
                                                    (@IS_SUBASSY = 1 AND VDH.PK_ID_SUBASSEMBLY = @PK_ID_SUB_ASSY) OR 
                                                    (@IS_SUBASSY = 0 AND VDH.PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                    )";

                    sParams = new List<string>();
                    sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParams.Add(tbrVehDtls.PK_ID.ToString());
                    sParams.Add(ip.isSubAssy == true ? "1" : "0");
                    sParams.Add(tbrSubAssyDtls.PK_ID.ToString());

                    tmpdtTable = new DataTable();
                    pendingDefectsInOtherLineQry = string.Format(pendingDefectsInOtherLineQry, sParams.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, pendingDefectsInOtherLineQry, ref tmpdtTable);

                    //log.Info("pendingDefectsInOtherLineQry: " + pendingDefectsInOtherLineQry);
                    //log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                    {
                        op.pendingDefectsInOtherLine = true;
                        //op.returnValue = -2;
                        //op.returnMessage = "The vehicle cannot be proceded in the line since some defects are open in other lines.";
                        //return rc;
                    }
                }
                #endregion



                #region New Vehicle Insertion

                if (((tbrVehDtls != null && tbrVehDtls.PK_ID == 0) || (string.IsNullOrWhiteSpace(tbrVehDtls.ADM))) && ip.isReEntryConfirmed == false && !ip.is_Inline_Repair && !ip.isSubAssy)
                {
                    string SqlQueryVehInsertTemplate = @"
                                                 DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                DECLARE @USER_ID VARCHAR(15)
                                                DECLARE @BODY_NO VARCHAR(10)
                                                DECLARE @COLOR_CODE VARCHAR(50)
                                                DECLARE @SUFFIX_CODE VARCHAR(50)
                                                DECLARE @PAINT VARCHAR(50)
                                                DECLARE @ADM VARCHAR(50)
                                                DECLARE @TOE VARCHAR(50)
                                                DECLARE @S_T VARCHAR(50)
                                                DECLARE @DRUM VARCHAR(50)
                                                DECLARE @BRAKE VARCHAR(50)
                                                DECLARE @VEHICLE_ID VARCHAR(50)
                                                DECLARE @OPT1 VARCHAR(50)
                                                DECLARE @OPT2 VARCHAR(50)
                                                DECLARE @VIN VARCHAR(50)
				                                DECLARE @MANUAL_CODE VARCHAR(50)
				                                DECLARE @VEHICLE_INFO_CODE VARCHAR(100)
                                                DECLARE @URN VARCHAR(20)
                                                DECLARE @MODEL_CD VARCHAR(20)

                                                SET @USER_ID = 'VDEM'
                                                SET @BODY_NO = '{1}'
                                                SET @COLOR_CODE = '{2}'
                                                SET @SUFFIX_CODE = '{3}'
                                                SET @PAINT = '{4}'
                                                SET @ADM = '{5}'
                                                SET @TOE = '{6}'
                                                SET @S_T = '{7}'
                                                SET @DRUM = '{8}'
                                                SET @BRAKE = '{9}'
                                                SET @VEHICLE_ID = '{10}'
                                                SET @OPT1 = '{11}'
                                                SET @OPT2 = '{12}'
                                                SET @VIN = '{13}'
				                                SET @MANUAL_CODE = '{14}'
				                                SET @VEHICLE_INFO_CODE = '{15}'
                                                SET @URN='{16}'
                                                SET @MODEL_CD = '{17}'

				                                IF NOT EXISTS(SELECT 1 FROM TB_R_VEHICLE WHERE VIN = '{13}')
				                                BEGIN
					                                INSERT INTO TB_R_VEHICLE(
					                                SUFFIX_CD,COLOR_CD,BODY_NO,VEHICLE_ID,VIN,CREATED_BY,CREATED_DATE,PAINT,ADM,TOE,S_T,DRUM,BRAKE,OPT1,OPT2,
					                                MODEL_CD,EXP_OR_DOM,B_O_ETD,FUEL_TYPE,URN,KAKU_STATUS,DOK_STATUS,MANUAL_CD,VEHICLE_INFO_CODE
					                                ) 
					                                VALUES(@SUFFIX_CODE,@COLOR_CODE,@BODY_NO,@VEHICLE_ID,@VIN,@USER_ID,GETDATE(),@PAINT,@ADM,@TOE,@S_T,@DRUM,@BRAKE,@OPT1,@OPT2,
				                                @MODEL_CD,'',0,'',@URN,0,0,@MANUAL_CODE,@VEHICLE_INFO_CODE)
				                                END
				                                ELSE
				                                BEGIN
					                                UPDATE TB_R_VEHICLE SET MANUAL_CD = @MANUAL_CODE,PAINT = @PAINT,ADM = @ADM,TOE = @TOE,VEHICLE_ID = @VEHICLE_ID,
				                                S_T = @S_T,DRUM = @DRUM,BRAKE = @BRAKE,OPT1 = @OPT1,OPT2 = @OPT2,VEHICLE_INFO_CODE = @VEHICLE_INFO_CODE,URN = @URN WHERE VIN = '{13}'
				                                END
                                                IF @MODEL_CD IS NOT NULL AND @MODEL_CD <> ''
                                                  BEGIN
                                                      UPDATE TB_R_VEHICLE SET MODEL_CD = @MODEL_CD where VIN = '{13}';
                                                  END
                                                                        ";



                    sParams = new List<string>();
                    tmpdtTable = new DataTable();
                    sParams.Add(ip.userId);
                    sParams.Add(ip.bodyNo);
                    sParams.Add(ip.colorCode);
                    sParams.Add(ip.suffixCode);
                    sParams.Add(ip.paint);
                    sParams.Add(ip.ADM);
                    sParams.Add(ip.toe);
                    sParams.Add(ip.s_t);
                    sParams.Add(ip.drum);
                    sParams.Add(ip.brake);
                    sParams.Add(ip.vehicleId);
                    sParams.Add(ip.opt1);
                    sParams.Add(ip.opt2);
                    sParams.Add(ip.vin);
                    sParams.Add(ip.manualCode);
                    sParams.Add(ip.vehicleInfoCode);
                    sParams.Add(ip.urn);
                    sParams.Add(!string.IsNullOrWhiteSpace(ip.MODEL_CD) ? ip.MODEL_CD : "");

                    SqlQuery = string.Format(SqlQueryVehInsertTemplate, sParams.ToArray());
                    log.Info("Start : PostVehicleTransactionDetails() Vehicle Insertion  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                    if (rc < 0)
                    {
                        log.Error(errorMessage);
                        log.Error(SqlQuery);
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    log.Info("End : PostVehicleTransactionDetails() Vehicle Insertion  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    tbrVehDtls = new TB_R_VEHICLE();
                    whereCondition = " WHERE VIN = '" + ip.vin + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                }
                else if (ip.isSubAssy && (tbrSubAssyDtls != null && tbrSubAssyDtls.PK_ID == 0) && !ip.is_Inline_Repair &&  !ip.is_Pending_Inspection)

                {
                    string SqlQueryVehInsertTemplate = @"
                                                 DECLARE @PK_ID_VEHICLE NUMERIC(18,0);
                                                DECLARE @USER_ID VARCHAR(15);
                                                DECLARE @COLOR_CODE VARCHAR(50);
                                                DECLARE @SUFFIX_CODE VARCHAR(50);
                                                DECLARE @MANUAL_CODE VARCHAR(50);
				                                DECLARE @SUB_ASSEMBLY_PART_NUMBER VARCHAR(100);
                                                DECLARE @SUB_ASSY_QR_CODE VARCHAR(100);
                                                DECLARE @KATASHIKI_CODE VARCHAR(20);
                                                DECLARE @PK_ID_SUB_ASSY_PART_MASTER NUMERIC(18,0);

                                                SET @USER_ID = 'VDEM'
                                                SET @COLOR_CODE = '{1}'
                                                SET @SUFFIX_CODE = '{2}'
				                                SET @MANUAL_CODE = '{3}'
				                                SET @SUB_ASSEMBLY_PART_NUMBER = '{4}'
                                                SET @SUB_ASSY_QR_CODE='{5}'
                                                SET @KATASHIKI_CODE='{6}'
                                                SET @PK_ID_SUB_ASSY_PART_MASTER={7}
               


				IF NOT EXISTS(SELECT 1 FROM TB_R_SUBASSEMBLY WHERE SUB_ASSEMBLY_PART_NUMBER = '{5}'  and PK_ID_SUB_ASSY_PART_MASTER = {7} )
				BEGIN
					INSERT INTO TB_R_SUBASSEMBLY(
					SUFFIX_CD,COLOR_CD,CREATED_BY,CREATED_DATE,MANUAL_CD,SUB_ASSEMBLY_PART_NUMBER,SUB_ASSY_QR_CODE,KATASHIKI_CD, PK_ID_SUB_ASSY_PART_MASTER
					) 
					VALUES(@SUFFIX_CODE,@COLOR_CODE,@USER_ID,GETDATE(),@MANUAL_CODE,@SUB_ASSEMBLY_PART_NUMBER, @SUB_ASSY_QR_CODE, @KATASHIKI_CODE, @PK_ID_SUB_ASSY_PART_MASTER)
				END
				";

                    sParams = new List<string>();
                    tmpdtTable = new DataTable();
                    sParams.Add(ip.userId);
                    sParams.Add(ip.colorCode);
                    sParams.Add(ip.suffixCode);
                    sParams.Add(ip.manualCode);
                    sParams.Add(ip.sub_Assy_Part_No);
                    sParams.Add(ip.vehicleInfoCode);
                    sParams.Add(ip.katashikiCode);
                    sParams.Add(ip.PK_ID_SUB_ASSY_PART_MASTER.ToString());

                    SqlQuery = string.Format(SqlQueryVehInsertTemplate, sParams.ToArray());
                    log.Info("Start : PostVehicleTransactionDetails() SubAssy Insertion  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                    if (rc < 0)
                    {
                        log.Error(errorMessage);
                        log.Error(SqlQuery);
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    log.Info("End : PostVehicleTransactionDetails() SubAssy Insertion  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                    tbrSubAssyDtls = new TB_R_SUBASSEMBLY();
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbrSubAssyDtls);
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                }

                #endregion

                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_LINE_SFX_MAP> tmpLineSfxMap = new List<TB_M_LINE_SFX_MAP>();
                whereCondition = " Where PK_ID > 0";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                string inputStr = string.Empty;
                decimal PK_ID_MODEL = ip.PK_ID_MODEL;
               
                if (ip.isSubAssy)
                {
                    tbrSubAssyDtls.MANUAL_CD = (!string.IsNullOrWhiteSpace(tbrSubAssyDtls.MANUAL_CD)) ? tbrSubAssyDtls.MANUAL_CD : "#";
                    inputStr = tbrSubAssyDtls.SUFFIX_CD + tbrSubAssyDtls.MANUAL_CD;
                }
                else
                {
                    tbrVehDtls.MANUAL_CD = (!string.IsNullOrWhiteSpace(tbrVehDtls.MANUAL_CD)) ? tbrVehDtls.MANUAL_CD : "#";
                    inputStr = tbrVehDtls.SUFFIX_CD + tbrVehDtls.MANUAL_CD;
                }
                PK_ID_LINE = (tbmProcessDtls.PK_ID_LINE > 0) ? tbmProcessDtls.PK_ID_LINE : (tbmGrpDtls.PK_ID_LINE > 0 ? tbmGrpDtls.PK_ID_LINE : tbmLineDtls.PK_ID);
                var selectedline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == PK_ID_LINE && x.PK_ID_MODEL == PK_ID_MODEL);

                if (selectedline != null)
                {
                    List<string> Suffixes = selectedline.SUFFIX_STR.Split(',').ToList();
                    if (Suffixes.Any(x => x == "ALL"))
                    {
                        op.isVehicleSuffixValid = true;
                    }
                    else
                    {
                        op.isVehicleSuffixValid = Suffixes.Any(x => x == inputStr);
                    }
                }
                if (!op.isVehicleSuffixValid)
                {
                    log.Error("Error: " + errorMessage);
                    op.isVehicleSuffixValid = false;
                    return rc;
                }

                #region Update applicable schedule id for scan history 
                if (!ip.isSingleDefect && !ip.is_Inline_Repair && !ip.is_Pending_Inspection)
                {
                    PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                    ipd.process_Id = Convert.ToInt32(tbmProcessDtls.PK_ID);
                    ipd.isSubAssy = ip.isSubAssy;
                    ipd.vin = ip.vin;
                    ipd.sub_Assy_Part_No = ip.sub_Assy_Part_No;
                    ipd.SyncDataExpiryDays = ip.SyncDataExpiryDays;


                    PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                    VehicleApplicableIdBL bl1 = new VehicleApplicableIdBL(ref dbc);
                    rca = bl1.PostUpdateApplicableId(ref ipd, ref opd);
                    if (rca.returnValue < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = -1;
                        return rc;
                    }
                    op.APPLICABLE_ID = rca.APPLICABLE_ID;
                    op.IS_MOBILE_SYNC_PENDING = rca.IS_MOBILE_SYNC_APPLICABLE;
                    op.SCHEDULE_YEAR = rca.SCHEDULE_YEAR;
                    op.SCHEDULE_SEQUENCE = rca.SCHEDULE_SEQUENCE;
                    op.SCAN_HISTORY_ENTRY = rca.SCAN_HISTORY_ENTRY;

                }
                #endregion

                #region Fetching Applicable ID
                
                if (!ip.isSingleDefect &&  !ip.is_Inline_Repair && !ip.is_Pending_Inspection && !op.SCAN_HISTORY_ENTRY)
                {
                    PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                    ipd.process_Id = Convert.ToInt32(tbmProcessDtls.PK_ID);
                    ipd.isSubAssy = ip.isSubAssy;
                    ipd.vin = ip.vin;
                    ipd.sub_Assy_Part_No = ip.sub_Assy_Part_No;
                    ipd.SyncDataExpiryDays = ip.SyncDataExpiryDays;


                    PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                    VehicleApplicableIdBL bl1 = new VehicleApplicableIdBL(ref dbc);
                     rca = bl1.PostVehicleApplicableIdDetails(ref ipd, ref opd);
                    if (rca.returnValue < 0 )
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = -1;
                        return rc;
                    }
                    op.APPLICABLE_ID = rca.APPLICABLE_ID;
                    op.IS_MOBILE_SYNC_PENDING = rca.IS_MOBILE_SYNC_APPLICABLE;
                    op.SCHEDULE_YEAR = rca.SCHEDULE_YEAR;
                    op.SCHEDULE_SEQUENCE = rca.SCHEDULE_SEQUENCE;


                }
                
                #endregion

                #region fetching Entry Count

                whereCondition = ip.isSubAssy == true?("  WHERE PK_ID_SUBASSEMBLY = " + tbrSubAssyDtls.PK_ID) : "  WHERE PK_ID_VEHICLE = " + tbrVehDtls.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref EntryCountLists);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var currentLineCount = EntryCountLists.Where(x => x.PK_ID_LINE == PK_ID_LINE).ToList();
                if (currentLineCount != null && currentLineCount.Count > 0)
                {
                    tmpEntryCount = currentLineCount[0];
                }
                else
                {
                    string reEntryQuery = string.Empty;
                    if (ip.isSubAssy)
                    {
                        reEntryQuery = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED,PK_ID_SUBASSEMBLY) VALUES({0},{1},0,0,{2})";
                    }
                    else
                    {
                       reEntryQuery = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,0)";

                    }
                    
                    sParams = new List<string>();
                    sParams.Add(ip.isSubAssy == true ? (tbrSubAssyDtls.PK_ID_VEHICLE.ToString()):tbrVehDtls.PK_ID.ToString());
                    sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParams.Add(tbrSubAssyDtls.PK_ID.ToString());
                    string sqlQuery = string.Format(reEntryQuery, sParams.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);

                    TB_R_VEH_ENTRY_COUNT oTempEntryCount = new TB_R_VEH_ENTRY_COUNT();
                    oTempEntryCount.PK_ID_LINE = tbmProcessDtls.PK_ID_LINE;
                    oTempEntryCount.PK_ID_VEHICLE = ip.isSubAssy == true ? tbrSubAssyDtls.PK_ID_VEHICLE : tbrVehDtls.PK_ID;
                    if (ip.isSubAssy)
                    {
                        oTempEntryCount.PK_ID_SUBASSEMBLY = tbrSubAssyDtls.PK_ID;
                    }
                    EntryCountLists.Add(oTempEntryCount);
                }

                #endregion



                #region Scan History Entry

                string sqlScanHistoryTemplate = @"
                                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @IS_RENTRY_CONFIRMED VARCHAR(20)
											DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
											DECLARE @ACTION_INITIATED NUMERIC(20,0)
											DECLARE @LINE_CODE VARCHAR(20)
											DECLARE @USER_ID VARCHAR(15)
                                            DECLARE @IS_MANDATORY BIT
                                            DECLARE @PK_ID_GROUP NUMERIC(18,0)
                                            DECLARE @IS_INLINEREPAIR BIT
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @IS_SUB_ASSEMBLY BIT;
                                            DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
                                            DECLARE @QIDIVISION_ID NUMERIC(18,0);

 
											SET @USER_ID = '{0}'
											SET @PK_ID_PROCESS = {1}
											SET @IS_RENTRY_CONFIRMED = '{2}'
											set @ACTION_INITIATED = {3}
											SET @PK_ID_VEHICLE = {4}
											SET @ENTRY_COUNT = {5}
                                            SET @PK_ID_LINE = {6}
                                            SET @LINE_CODE = '{7}'
                                            SET @PK_ID_GROUP = {8}
                                            SET @IS_INLINEREPAIR = {9}
                                            SET @PK_ID_DIVISION = {10}
                                            SET @PK_ID_SUBASSEMBLY = {11};
                                            SET @QIDIVISION_ID = {12};
                                            SELECT @IS_MANDATORY = ISNULL(IS_MANDATORY, 0)  FROM TB_M_LINE_MASTER WHERE PK_ID = @PK_ID_LINE;

 
                                            IF(@ENTRY_COUNT = 0 OR @IS_MANDATORY = 0 OR @IS_INLINEREPAIR = 1 OR @PK_ID_DIVISION <>  @QIDIVISION_ID)
                                            BEGIN
	                                            INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,PK_ID_GROUP,PK_ID_DIVISION, SCAN_TYPE)
	                                            VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,
                                              @PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,@PK_ID_GROUP, @PK_ID_DIVISION, 'MOBILE')
 
            --                                    UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
												--LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
												--WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE AND ISNULL(IS_MANDATORY,0) = 1
 
												SET @SCAN_HISTORY_ID = @@IDENTITY
												SELECT 0 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
                                            END
                                            ELSE IF @IS_RENTRY_CONFIRMED = 'TRUE'
                                            BEGIN
	                                            INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE, PK_ID_DIVISION, SCAN_TYPE)
	                                            VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE, @PK_ID_DIVISION,'MOBILE')
 
            --                                    UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
												--LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
												--WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE AND ISNULL(IS_MANDATORY,0) = 1
 
												SET @SCAN_HISTORY_ID = @@IDENTITY
                                                SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
                                            END
                                            ELSE
                                            BEGIN
												IF @ACTION_INITIATED = 2
												BEGIN
													INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE, PK_ID_DIVISION, SCAN_TYPE)
													VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,@PK_ID_DIVISION, 'MOBILE')
 
													SET @SCAN_HISTORY_ID = @@IDENTITY
												END
	                                            SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
                                            END";

                sParams = new List<string>();
                tmpdtTable = new DataTable();
                sParams.Add(ip.userId);
                sParams.Add(ip.is_Inline_Repair || ip.is_Pending_Inspection == true ? ip.process_Id.ToString() : tbmProcessDtls.PK_ID.ToString());
                sParams.Add(ip.isReEntryConfirmed.ToString());
                sParams.Add(ip.actionInitiated.ToString());
                sParams.Add(ip.isSubAssy ? (tbrSubAssyDtls.PK_ID_VEHICLE != 0 ? tbrSubAssyDtls.PK_ID_VEHICLE.ToString() : "NULL") : tbrVehDtls.PK_ID.ToString());
                sParams.Add(
    tmpEntryCount.ENTRY_COUNT == null
        ? "0"
        : ip.user_division_id == Convert.ToInt32(ip.Pk_id_division)
            ? tmpEntryCount.ENTRY_COUNT.ToString()
            : "0"
);

                sParams.Add(ip.is_Inline_Repair || ip.is_Pending_Inspection == true ? (ip.group_Id > 0 ? tbmGrpDtls.PK_ID_LINE.ToString() : (ip.process_Id > 0 ? tbmProcessDtls.PK_ID_LINE.ToString() : tbmLineDtls.PK_ID.ToString())) : tbmProcessDtls.PK_ID_LINE.ToString());
                sParams.Add(ip.lineCode);
                sParams.Add(ip.group_Id == 0 ? "0" : ip.group_Id.ToString());
                sParams.Add(ip.is_Inline_Repair == true ? "1" : "0");
                sParams.Add(ip.user_division_id.ToString());
                sParams.Add((tbrSubAssyDtls != null && tbrSubAssyDtls.PK_ID != 0) ? tbrSubAssyDtls.PK_ID.ToString() : "NULL");
                sParams.Add(ip.Pk_id_division.ToString());

                SqlQuery = string.Format(sqlScanHistoryTemplate, sParams.ToArray());

                log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);

                //log.Info("Query: " + SqlQuery);
                log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }

                #endregion

                #region Applicable id insertion
                if (!ip.isSingleDefect && !ip.is_Inline_Repair && !ip.is_Pending_Inspection)
                {
                    if (!ip.isSubAssy)
                    {
                        string updateApplicableIdQuery = @"
                                    UPDATE TB_R_VEH_PR_SCAN_HIST
                                    SET APPLICABLE_SCHEDULE_ID = {0}
                                    WHERE PK_ID_VEHICLE = {1} 
                                        AND PK_ID_PROCESS = {2} 
                                        AND APPLICABLE_SCHEDULE_ID IS NULL";

                           List<string> updateParams = new List<string>
                                            {
                                                rca.APPLICABLE_ID.ToString(),
                                                tbrVehDtls.PK_ID.ToString(),
                                                tbmProcessDtls.PK_ID.ToString() 
                                            };

                        string formattedUpdateQuery = string.Format(updateApplicableIdQuery, updateParams.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuery);

                        if (rc < 0)
                        {
                            log.Error("Error updating APPLICABLE_SCHEDULE_ID: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    else
                    {
                        string updateApplicableIdQuery = @"
UPDATE TB_R_VEH_PR_SCAN_HIST
SET APPLICABLE_SCHEDULE_ID = {0}
WHERE PK_ID_SUBASSEMBLY = {1} 
    AND PK_ID_PROCESS = {2} 
    AND (APPLICABLE_SCHEDULE_ID IS NULL OR APPLICABLE_SCHEDULE_ID = 0)";


                        List<string> updateParams = new List<string>
        {
           rca.APPLICABLE_ID.ToString(), 
            tbrSubAssyDtls.PK_ID.ToString(),
            tbmProcessDtls.PK_ID.ToString() 
        };

                        string formattedUpdateQuery = string.Format(updateApplicableIdQuery, updateParams.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuery);

                        if (rc < 0)
                        {
                            log.Error("Error updating APPLICABLE_SCHEDULE_ID: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                }
                #endregion

             

                
                #region Updating IS_VEHICLE_IN_QI
                if (ip.user_division_id == Convert.ToInt32(ip.Pk_id_division) &&(tmpEntryCount.ENTRY_COUNT == null || tmpEntryCount.ENTRY_COUNT == 0 || ip.isReEntryConfirmed || ip.actionInitiated == 2) )
                {
                    string Upadate_Is_QI = @"-- Declare a variable for the specific PK_ID_VEHICLE you are working with
                                            DECLARE @PK_ID_VEHICLE INT;
                                            DECLARE @PK_ID_DIVISION INT;
                                            DECLARE @MatchCount INT;
                                            DECLARE @IS_VEHICLE_IN_QI bit

                                            SET @PK_ID_VEHICLE = {4}; 
                                            SET @PK_ID_DIVISION = '{8}';   

                                            SELECT @MatchCount = COUNT(*)
                                            FROM TB_R_VEH_PR_SCAN_HIST 
                                            WHERE PK_ID_DIVISION = @PK_ID_DIVISION
                                            AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            AND (PK_ID_PROCESS IS NOT NULL AND PK_ID_PROCESS <> 0);

                                            -- Check if exactly one matching record exists
                                            IF @MatchCount = 1
                                            BEGIN
                                                -- If exactly one record exists, update is_QI in TB_R_VEHICLE to 1
                                                UPDATE TB_R_VEHICLE
                                                SET IS_VEHICLE_IN_QI = 1
                                                WHERE PK_ID = @PK_ID_VEHICLE;

                                                 UPDATE TB_R_SUBASSEMBLY
                                                 SET IS_VEHICLE_IN_QI = 1
                                                 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE;
                                            END;
                                            ELSE IF @MatchCount > 1
                                            BEGIN
                                                -- If more than one matching record exists, check IS_VEHICLE_IN_QI
                                                SELECT @IS_VEHICLE_IN_QI = IS_VEHICLE_IN_QI
                                                FROM TB_R_VEHICLE
                                                WHERE PK_ID = @PK_ID_VEHICLE;

                                                -- If IS_VEHICLE_IN_QI is 0, update it to 1
                                                IF @IS_VEHICLE_IN_QI = 0
                                                BEGIN
                                                    UPDATE TB_R_VEHICLE
                                                    SET IS_VEHICLE_IN_QI = 1
                                                    WHERE PK_ID = @PK_ID_VEHICLE;
                                                    UPDATE TB_R_SUBASSEMBLY
                                                    SET IS_VEHICLE_IN_QI = 1
                                                    WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE;
                                                END;
                                            END;
                                            SELECT TOP 1 
                                                    PK_ID,
                                                    PK_ID_PROCESS
                                            FROM TB_R_VEH_PR_SCAN_HIST
                                            WHERE PK_ID_DIVISION = @PK_ID_DIVISION
                                               AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                               AND (PK_ID_PROCESS IS NOT NULL
                                               AND PK_ID_PROCESS <> 0)
                                            ORDER BY PK_ID;
                                            ";
                    sParams = new List<string>();
                    DataTable dt = new DataTable();
                    sParams.Add(ip.userId);
                    sParams.Add(tbmProcessDtls.PK_ID.ToString());
                    sParams.Add(ip.isReEntryConfirmed.ToString());
                    sParams.Add(ip.actionInitiated.ToString());
                    sParams.Add(tbrVehDtls.PK_ID.ToString());
                    sParams.Add(tmpEntryCount.ENTRY_COUNT == null ? "0" : tmpEntryCount.ENTRY_COUNT.ToString());
                    sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParams.Add(ip.lineCode);
                    sParams.Add(ip.Pk_id_division);
                    SqlQuery = string.Format(Upadate_Is_QI, sParams.ToArray());

                    log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);

                    //log.Info("Query: " + SqlQuery);
                    log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    else if (rc > 0)
                    {
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            decimal PK_ID_SCAN_HIST = 0;
                            decimal PK_ID_PROCESS = 0;
                            decimal scanhistoryID = 0;
                            decimal.TryParse(dt.Rows[0]["PK_ID"].ToString(), out PK_ID_SCAN_HIST);
                            decimal.TryParse(dt.Rows[0]["PK_ID_PROCESS"].ToString(), out PK_ID_PROCESS);
                            if (tmpdtTable != null && tmpdtTable.Rows.Count > 0)
                            {
                                decimal.TryParse(tmpdtTable.Rows[0]["SCAN_HISTORY_ID"].ToString(), out scanhistoryID);
                            }
                            if (PK_ID_PROCESS == tbmProcessDtls.PK_ID && PK_ID_SCAN_HIST == scanhistoryID)
                            {
                                List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                                whereCondition = "WHERE IS_CLOSED = 0 and DECLARATION_TYPE IN (1,2,3,4,7,9) and PK_ID_VEHICLE =" + tbrVehDtls.PK_ID + " and PK_ID_DIVISION <> " + ip.Pk_id_division.ToString();
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                                if (rc < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                PostInspectionDefectsDetailsIP ipd = new PostInspectionDefectsDetailsIP();
                                ipd.defects = new List<Interface.DefectDetails.DefectInfo>();
                                foreach (var item in tmpDefectH)
                                {
                                    DefectInfo defectInfo = new DefectInfo();
                                    defectInfo.categoryId = Convert.ToInt32(item.PK_ID_DEFECT_CATAGORY);
                                    defectInfo.shopId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_SHOP);
                                    defectInfo.rankId = Convert.ToInt32(item.PK_ID_DEFECT_RANK);
                                    defectInfo.declarationType = 4;
                                    defectInfo.areaId = Convert.ToInt32(item.PK_ID_AREA);
                                    defectInfo.processId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_PROCESS);
                                    defectInfo.lineId = Convert.ToInt32(item.PK_ID_DEFECT_RESP_LINE);
                                    defectInfo.prevDefectId = item.PK_ID;
                                    defectInfo.PK_ID_SUB_ASSY_PART = Convert.ToDecimal(item.PK_ID_SUB_ASSY_PART);
                                    if (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2)
                                    {
                                        defectInfo.defectDescription = item.INSPECTION_CHECK_ITEM + " - " + item.ABNORMILITY_CONDITION;
                                        if (item.DECLARATION_TYPE == 1)
                                        {
                                            whereCondition = " where PK_ID = " + item.PK_ID_AREA;
                                            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_AREA_MAIN);
                                            if (rc < 0)
                                            {
                                                op.returnMessage = errorMessage;
                                                op.returnValue = rc;
                                                return rc;
                                            }
                                            if (tB_M_AREA_MAIN != null && tB_M_AREA_MAIN.PK_ID > 0)
                                            {
                                                defectInfo.areaId = Convert.ToInt32(tB_M_AREA_MAIN.PK_ID_AREA_MAIN);
                                            }

                                        }
                                    }
                                    else
                                    {
                                        defectInfo.defectDescription = Convert.ToString(item.DEFECT_DESCRIPTION);
                                    }

                                    defectInfo.prevDefectFilePath = Convert.ToString(item.DEFECT_PHOTO_PATH);
                                    ipd.defects.Add(defectInfo);

                                }
                                if (ipd.defects != null && ipd.defects.Count > 0)
                                {
                                    ipd.vehicleVIN = tbrVehDtls.VIN;
                                    ipd.shiftId = ip.shiftId;
                                    ipd.processCode = ip.processCode;
                                    ipd.lineCode = ip.lineCode;
                                    ipd.userId = ip.userId;
                                    ipd.defectSource = (int)Enumerators.VehicleInspection.DefectSource.Mobile;
                                    ipd.DivisionId = ip.user_division_id;
                                    ipd.DefectshopCode = ip.user_shop_cd;
                                    PostInspectionDefectsDetailsOP opd = new PostInspectionDefectsDetailsOP();
                                    PostInspectionDefectsDetailsBL bl1 = new PostInspectionDefectsDetailsBL(ref dbc);
                                    ipd.IsDeclaredDefectsFromShop = true;
                                    rc = bl1.PostInspectionDefectsDetails(ref ipd, ref opd);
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
                    }
                }


                #endregion
             
                #region Updating IS_VEHICLE_IN_Assy
                if (ip.user_division_id == Convert.ToInt32(ip.Pk_id_division_assy) &&  (tmpEntryCount.ENTRY_COUNT == null ||  tmpEntryCount.ENTRY_COUNT == 0 || ip.isReEntryConfirmed || ip.actionInitiated == 2))
                {
                    string Upadate_Is_QI = @"-- Declare a variable for the specific PK_ID_VEHICLE you are working with
                            DECLARE @PK_ID_VEHICLE INT;
                            DECLARE @PK_ID_DIVISION INT;
                            DECLARE @MatchCount INT;
                            DECLARE @IS_VEHICLE_IN_ASSY bit

                            SET @PK_ID_VEHICLE = {4}; 
                            SET @PK_ID_DIVISION = '{8}';   

                            SELECT @MatchCount = COUNT(*)
                            FROM TB_R_VEH_PR_SCAN_HIST 
                            WHERE PK_ID_DIVISION = @PK_ID_DIVISION
                            AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                            AND (PK_ID_PROCESS IS NOT NULL AND PK_ID_PROCESS <> 0);

                            -- Check if exactly one matching record exists
                            IF @MatchCount = 1
                            BEGIN
                                -- If exactly one record exists, update is_QI in TB_R_VEHICLE to 1
                                UPDATE TB_R_VEHICLE
                                SET IS_VEHICLE_IN_ASSY = 1
                                WHERE PK_ID = @PK_ID_VEHICLE;

                                 
                            END;
                            ELSE IF @MatchCount > 1
                            BEGIN
                                -- If more than one matching record exists, check IS_VEHICLE_IN_ASSY
                                SELECT @IS_VEHICLE_IN_ASSY = IS_VEHICLE_IN_ASSY
                                FROM TB_R_VEHICLE
                                WHERE PK_ID = @PK_ID_VEHICLE;

                                -- If IS_VEHICLE_IN_ASSY is 0, update it to 1
                                IF @IS_VEHICLE_IN_ASSY = 0
                                BEGIN
                                    UPDATE TB_R_VEHICLE
                                    SET IS_VEHICLE_IN_ASSY = 1
                                    WHERE PK_ID = @PK_ID_VEHICLE;
                                    
                                END;
                            END;
                            SELECT @MatchCount MATCH_COUNT
                            ";
                    sParams = new List<string>();
                    DataTable dt = new DataTable();
                    sParams.Add(ip.userId);
                    sParams.Add(tbmProcessDtls.PK_ID.ToString());
                    sParams.Add(ip.isReEntryConfirmed.ToString());
                    sParams.Add(ip.actionInitiated.ToString());
                    sParams.Add(tbrVehDtls.PK_ID.ToString());
                    sParams.Add(tmpEntryCount.ENTRY_COUNT == null ? "0" : tmpEntryCount.ENTRY_COUNT.ToString());
                    sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParams.Add(ip.lineCode);
                    sParams.Add(ip.Pk_id_division_assy);
                    SqlQuery = string.Format(Upadate_Is_QI, sParams.ToArray());

                    log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);

                    //log.Info("Query: " + SqlQuery);
                    log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                }
#endregion



               #region Entry Count Updation If Mandatory line

                if (tmpEntryCount.ENTRY_COUNT == null || tmpEntryCount.ENTRY_COUNT == 0 || ip.isReEntryConfirmed == true)
                {
                    string entryCountQuery = @"UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
                                            LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
                                            WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1} AND ISNULL(IS_MANDATORY,0) = 1   AND ISNULL(VEC.PK_ID_SUBASSEMBLY, 0) = ISNULL({2}, 0)";

                    sParamValues = new List<string>();
                    sParamValues.Add(ip.isSubAssy ?(Convert.ToString(tbrSubAssyDtls?.PK_ID_VEHICLE)): tbrVehDtls.PK_ID.ToString());
                    sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                    sParamValues.Add(tbrSubAssyDtls != null && tbrSubAssyDtls.PK_ID > 0 ? tbrSubAssyDtls.PK_ID.ToString() : "NULL");

                    entryCountQuery = string.Format(entryCountQuery, sParamValues.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, entryCountQuery);
                    if (rc < 0)
                    {
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                }
                #endregion

                #region UnderBody Process

                if (!string.IsNullOrEmpty(ip.vehicleInfoCode) && !ip.is_Inline_Repair && !ip.isSubAssy)

                {

                    TB_M_UNDERBODY_PROCESS tmpUnderBodyProcesses = new TB_M_UNDERBODY_PROCESS();

                    whereCondition = " where PROCESS_CODE = '" + ip.processCode + "'";

                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUnderBodyProcesses);

                    if (rc < 0)

                    {

                        op.returnMessage = errorMessage;

                        op.returnValue = rc;

                        return rc;

                    }

                    if (tmpUnderBodyProcesses != null && tmpUnderBodyProcesses.PK_ID != 0)

                    {

                        string UnderProcessQuery = string.Empty;


                        TB_M_UNDERBODY_PROCESS_VEHICLES UnderBodyProcessesVehicle = new TB_M_UNDERBODY_PROCESS_VEHICLES();

                        whereCondition = " WHERE PROCESS_CODE = '" + ip.processCode + "' AND LINE_CODE = '" + ip.lineCode + "' AND NEXT_VEHICLE_INFO_CODE = '" + ip.vehicleInfoCode + "'";

                        rc = dbc.Select(ref errorMessage, whereCondition, ref UnderBodyProcessesVehicle);

                        if (rc < 0)

                        {

                            op.returnMessage = errorMessage;

                            op.returnValue = rc;

                            return rc;

                        }

                        if (UnderBodyProcessesVehicle == null || UnderBodyProcessesVehicle.PK_ID == 0)

                        {

                            UnderProcessQuery = @"

                    IF NOT EXISTS(SELECT 1 FROM TB_M_UNDERBODY_PROCESS_VEHICLES WITH (NOLOCK) WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}')

                    BEGIN

                        INSERT INTO TB_M_UNDERBODY_PROCESS_VEHICLES(PROCESS_CODE,LINE_CODE,NEXT_VEHICLE_INFO_CODE) VALUES('{0}','{1}','{2}')

                    END

                    ELSE

                    BEGIN

                       UPDATE TB_M_UNDERBODY_PROCESS_VEHICLES SET NEXT_1_VEHICLE_INFO_CODE = VEHICLE_INFO_CODE,  VEHICLE_INFO_CODE = NEXT_VEHICLE_INFO_CODE,NEXT_VEHICLE_INFO_CODE = '{2}' WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}'

                    END";

                        }


                        if (!string.IsNullOrEmpty(UnderProcessQuery))

                        {

                            sParams = new List<string>();

                            sParams.Add(ip.processCode);

                            sParams.Add(ip.lineCode);

                            sParams.Add(ip.vehicleInfoCode);

                            string sqlQuery = string.Format(UnderProcessQuery, sParams.ToArray());

                            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);

                        }

                    }

                }

                #endregion



                TB_M_LINE_MASTER tbLineDtl = new TB_M_LINE_MASTER();
                whereCondition = " WHERE PK_ID = " + tbmProcessDtls.PK_ID_LINE;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineDtl);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tbLineDtl.IS_MANDATORY == true)
                {
                    tbLineLists = new List<TB_M_LINE_MASTER>();
                    whereCondition = " WHERE ISNULL(IS_MANDATORY,0) = 0";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineLists);
                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    #region Entry Count for NonMandatory Lines
                    

                    reEntryCountupdtInDefectStatusChngLine = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED, PK_ID_SUBASSEMBLY) VALUES({0},{1},0,1,{2})";

                    foreach (TB_M_LINE_MASTER lm in tbLineLists)
                    {
                        var LineEntryCount = EntryCountLists.Where(x => x.PK_ID_LINE == lm.PK_ID).ToList();
                        if (LineEntryCount == null || LineEntryCount.Count == 0)
                        {
                            sParams = new List<string>();
                            sParams.Add(ip.isSubAssy ? Convert.ToString(tbrSubAssyDtls.PK_ID_VEHICLE ): tbrVehDtls.PK_ID.ToString());
                            sParams.Add(lm.PK_ID.ToString());
                            sParams.Add(tbrSubAssyDtls?.PK_ID.ToString());
                            string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
                            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);

                            TB_R_VEH_ENTRY_COUNT oTempEntryCount = new TB_R_VEH_ENTRY_COUNT();
                            oTempEntryCount.PK_ID_LINE = lm.PK_ID;
                            oTempEntryCount.PK_ID_VEHICLE = tbrVehDtls.PK_ID;
                            sParams.Add(tbrSubAssyDtls != null ? tbrSubAssyDtls.PK_ID.ToString() : "NULL");
                            EntryCountLists.Add(oTempEntryCount);
                        }
                    }
                    if (tbLineLists != null && tbLineLists.Count > 0)
                    {
                        if (ip.isSubAssy)
                        {
                            reEntryCountupdtInDefectStatusChngLine = @"UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_SUBASSEMBLY = {0} AND PK_ID_LINE in ({1})";
                        }
                        else
                        {
                            reEntryCountupdtInDefectStatusChngLine = @"UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE in ({1})";
                        }
                        
                        string PkIdLines = string.Join(",", tbLineLists.Select(b => b.PK_ID).ToArray());

                        sParams = new List<string>();
                        sParams.Add(ip.isSubAssy ? tbrSubAssyDtls.PK_ID.ToString() : tbrVehDtls.PK_ID.ToString());
                        sParams.Add(PkIdLines);
                        string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
                        rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
                    }

                    #endregion

                    EntryCountLists = new List<TB_R_VEH_ENTRY_COUNT>();
                    whereCondition = ip.isSubAssy? (" where PK_ID_SUBASSEMBLY = '" + tbrSubAssyDtls.PK_ID + "'") : "  WHERE PK_ID_VEHICLE = " + tbrVehDtls.PK_ID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref EntryCountLists);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }

                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {
                    //if ip.actionInitiated = 2 means vehicle scan done from addDefect page so scan historyId is sent

                    int vehicleEntryCount = 0;
                    int scanHistoryId = 0;
                    int.TryParse(tmpdtTable.Rows[0]["VEHICLE_ENTRY_COUNT"].ToString(), out vehicleEntryCount);
                    int.TryParse(tmpdtTable.Rows[0]["SCAN_HISTORY_ID"].ToString(), out scanHistoryId);

                    if (tbLineDtl.IS_MANDATORY == false)
                    {
                        vehicleEntryCount = 0;
                    }

                    op.vehicleEntryCount = vehicleEntryCount;
                    op.scanHistoryId = scanHistoryId;
                }
                #region Inspection Miss Vehicles
                if (((tbrVehDtls != null && tbrVehDtls.PK_ID > 0)||(tbrSubAssyDtls != null && tbrSubAssyDtls.PK_ID > 0)) && ip.user_division_id != Convert.ToInt32(ip.Pk_id_division) && !ip.is_Inline_Repair && !ip.isReEntryConfirmed )
                {
                    if (ip.isSubAssy)
                    {
                        vehicleSequenceQry = @"DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
                                          DECLARE @PK_ID_PROCESS NUMERIC(18,0);
                                          DECLARE  @PK_ID_LINE NUMERIC(18,0);

                                        SET @PK_ID_SUBASSEMBLY = {0};
                                        SET @PK_ID_PROCESS = {1};
                                        SET @PK_ID_LINE = {2};

                                        -- Step 1: Retrieve the scanned date of the provided vehicle, if it exists in the sequence table
                                        DECLARE @ProvidedVehicleScanDate DATETIME;
                                        SET @ProvidedVehicleScanDate = GETDATE();
                                        SELECT @ProvidedVehicleScanDate = SCANNED_DATE 
                                        FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_SUBASSY = @PK_ID_SUBASSEMBLY AND PK_ID_LINE = @PK_ID_LINE and IS_ACTIVE = 1;

                                        -- Step 2: Identify vehicles scanned before the provided vehicle, if it exists in the sequence
                                        WITH Previous_Vehicles AS (
                                            SELECT 
                                                seq.PK_ID_SUBASSY AS PK_ID_SUBASSEMBLY,
                                                seq.SCANNED_DATE
                                            FROM 
                                                TB_R_VEHICLE_QUEUE seq
                                            WHERE 
                                                seq.IS_ACTIVE = 1 
                                                AND seq.PK_ID_LINE = @PK_ID_LINE
                                                AND @ProvidedVehicleScanDate IS NOT NULL
                                                AND seq.SCANNED_DATE < @ProvidedVehicleScanDate
                                        ),
                                        -- Step 3: Identify missed vehicles (not scanned or with incomplete process)
                                        Missed_Vehicles AS (
                                            SELECT 
                                                pv.PK_ID_SUBASSEMBLY
                                            FROM 
                                                Previous_Vehicles pv
                                            LEFT JOIN TB_R_VEH_PR_SCAN_HIST hist 
                                                ON pv.PK_ID_SUBASSEMBLY = hist.PK_ID_SUBASSEMBLY 
                                                AND hist.PK_ID_PROCESS = @PK_ID_PROCESS
                                            GROUP BY 
                                                pv.PK_ID_SUBASSEMBLY
                                            HAVING 
                                                COUNT(hist.PK_ID) = 0 OR -- No scan record exists
                                                MAX(hist.ACTION_INITIATED) = 0 -- Incomplete process
                                        ),
                                        -- Step 4: Fetch vehicles with open defects from the defect table (irrespective of sequence)
                                        Defect_Vehicles AS (
                                            SELECT DISTINCT 
                                                def.PK_ID_SUBASSEMBLY
                                            FROM 
                                                TB_R_VEH_DEFECT_H def
                                            WHERE 
                                                def.IS_CLOSED = 0
                                                AND def.PK_ID_PROCESS = @PK_ID_PROCESS
                                                AND def.DECLARATION_TYPE = 5
                                                AND (def.PK_ID_AREA IS NULL OR def.PK_ID_AREA = 0)
                                        ),
                                        -- Step 5: Combine missed vehicles and defect vehicles (removing duplicates)
                                        All_Vehicles AS (
                                            SELECT PK_ID_SUBASSEMBLY FROM Missed_Vehicles
                                            UNION
                                            SELECT PK_ID_SUBASSEMBLY FROM Defect_Vehicles
                                        )

                                        -- Step 6: Retrieve vehicle details for the combined list, excluding the input vehicle
                                        SELECT 
                                            v.PK_ID,
                                            v.PK_ID_VEHICLE,
                                            v.BODY_NO,
                                            v.SUB_ASSEMBLY_PART_NUMBER,
                                            v.ASSEMBLY_SEQ_NO
                                        FROM 
                                            All_Vehicles av
                                        INNER JOIN TB_R_SUBASSEMBLY v ON v.PK_ID = av.PK_ID_SUBASSEMBLY
                                        WHERE 
                                            v.PK_ID <> @PK_ID_SUBASSEMBLY -- Exclude the input vehicle
                                        ORDER BY 
                                            v.PK_ID ASC;

                                        ";

                    }
                    else
                    {
                        vehicleSequenceQry = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0);
                                          DECLARE @PK_ID_PROCESS NUMERIC(18,0);
                                          DECLARE  @PK_ID_LINE NUMERIC(18,0);

                                        SET @PK_ID_VEHICLE = {0};
                                        SET @PK_ID_PROCESS = {1};
                                        SET @PK_ID_LINE = {2};

                                        -- Step 1: Retrieve the scanned date of the provided vehicle, if it exists in the sequence table
                                        DECLARE @ProvidedVehicleScanDate DATETIME;
                                        SET @ProvidedVehicleScanDate = GETDATE();
                                        SELECT @ProvidedVehicleScanDate = SCANNED_DATE 
                                        FROM TB_R_VEHICLE_QUEUE 
                                        WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE and IS_ACTIVE = 1;

                                        -- Step 2: Identify vehicles scanned before the provided vehicle, if it exists in the sequence
                                        WITH Previous_Vehicles AS (
                                            SELECT 
                                                seq.PK_ID_VEHICLE,
                                                seq.SCANNED_DATE
                                            FROM 
                                                TB_R_VEHICLE_QUEUE seq
                                            WHERE 
                                                seq.IS_ACTIVE = 1 
                                                AND seq.PK_ID_LINE = @PK_ID_LINE
                                                AND @ProvidedVehicleScanDate IS NOT NULL
                                                AND seq.SCANNED_DATE < @ProvidedVehicleScanDate
                                        ),
                                        -- Step 3: Identify missed vehicles (not scanned or with incomplete process)
                                        Missed_Vehicles AS (
                                            SELECT 
                                                pv.PK_ID_VEHICLE
                                            FROM 
                                                Previous_Vehicles pv
                                            LEFT JOIN TB_R_VEH_PR_SCAN_HIST hist 
                                                ON pv.PK_ID_VEHICLE = hist.PK_ID_VEHICLE 
                                                AND hist.PK_ID_PROCESS = @PK_ID_PROCESS
                                            GROUP BY 
                                                pv.PK_ID_VEHICLE
                                            HAVING 
                                                COUNT(hist.PK_ID) = 0 OR -- No scan record exists
                                                MAX(hist.ACTION_INITIATED) = 0 -- Incomplete process
                                        ),
                                        -- Step 4: Fetch vehicles with open defects from the defect table (irrespective of sequence)
                                        Defect_Vehicles AS (
                                            SELECT DISTINCT 
                                                def.PK_ID_VEHICLE
                                            FROM 
                                                TB_R_VEH_DEFECT_H def
                                            WHERE 
                                                def.IS_CLOSED = 0
                                                AND def.PK_ID_PROCESS = @PK_ID_PROCESS
                                                AND def.DECLARATION_TYPE = 5
                                                AND (def.PK_ID_AREA IS NULL OR def.PK_ID_AREA = 0)
                                        ),
                                        -- Step 5: Combine missed vehicles and defect vehicles (removing duplicates)
                                        All_Vehicles AS (
                                            SELECT PK_ID_VEHICLE FROM Missed_Vehicles
                                            UNION
                                            SELECT PK_ID_VEHICLE FROM Defect_Vehicles
                                        )

                                        -- Step 6: Retrieve vehicle details for the combined list, excluding the input vehicle
                                        SELECT 
                                            v.PK_ID,
                                            v.BODY_NO,
                                            v.VIN,
                                            v.ASSEMBLY_SEQ_NO
                                        FROM 
                                            All_Vehicles av
                                        INNER JOIN TB_R_VEHICLE v ON v.PK_ID = av.PK_ID_VEHICLE
                                        WHERE 
                                            v.PK_ID <> @PK_ID_VEHICLE -- Exclude the input vehicle
                                        ORDER BY 
                                            v.PK_ID ASC;

                                        ";

                    }
                    

                    sParams = new List<string>();
                    sParams.Add(ip.isSubAssy ? tbrSubAssyDtls.PK_ID.ToString() :  tbrVehDtls.PK_ID.ToString());
                    sParams.Add(tbmProcessDtls.PK_ID.ToString());
                    sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());

                    tmpdtTable = new DataTable();
                    vehicleSequenceQry = string.Format(vehicleSequenceQry, sParams.ToArray());
                    rc = dbc.ExecuteSql(ref errorMessage, vehicleSequenceQry, ref tmpdtTable);

                    if (rc < 0)
                    {
                        op.returnValue = -2;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                    {
                       
                        op.pendingVehicleDetails = new List<PendingVehicleDetails>();
                        foreach(DataRow row in tmpdtTable.Rows)
                        {
                            double VehicleId = 0;
                            double SubAssyVehicleId = 0;
                            PendingVehicleDetails pendingVehicle = new PendingVehicleDetails();
                            pendingVehicle.BODY_NO = row["BODY_NO"].ToString();
                            pendingVehicle.VIN_NO = ip.isSubAssy ? row["SUB_ASSEMBLY_PART_NUMBER"].ToString(): row["VIN"].ToString();
                            pendingVehicle.ASSY_NO = row["ASSEMBLY_SEQ_NO"].ToString() ;
                            
                            if (ip.isSubAssy)
                            {
                                double.TryParse(row["PK_ID"].ToString(), out SubAssyVehicleId);
                                pendingVehicle.SUB_ASSY_VEHID = SubAssyVehicleId;
                                double.TryParse(row["PK_ID_VEHICLE"].ToString(), out VehicleId);
                               

                            }
                            else
                            {
                                double.TryParse(row["PK_ID"].ToString(), out VehicleId);
                               
                            }
                            if (tbmProcessDtls.IS_MANDATORY == false)
                            {
                                if (ip.isSubAssy)
                                {
                                    whereCondition = " where PK_ID_HENKATEN > 0 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " and PK_ID_SUB_ASSY = " + SubAssyVehicleId;
                                }
                                else
                                {
                                    whereCondition = " where PK_ID_HENKATEN > 0 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " and PK_ID_VEHICLE = " + VehicleId;

                                }
                                List<TB_R_CRITICAL_CHECKITEMS> tB_R_CRITICAL_CHECKITEMS = new List<TB_R_CRITICAL_CHECKITEMS>();
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tB_R_CRITICAL_CHECKITEMS);
                                if (tB_R_CRITICAL_CHECKITEMS == null || tB_R_CRITICAL_CHECKITEMS.Count <= 0)
                                {
                                    continue;
                                }
                            }
                            pendingVehicle.PK_ID_VEHICLE = VehicleId;
                            op.pendingVehicleDetails.Add(pendingVehicle);
                            DateTime ServerDateTime1 = DateTime.Now;
                            DataTable tmpdtTables = new DataTable();

                            string checkScheduleQuery = @"
                                                        DECLARE @APPLICABLE_SCHEDULE_ID INT;
                                                        DECLARE @IMPLEMENTED_DATETIME DATETIME;
                                                        DECLARE @SCANNED_DATETIME DATETIME;
                                                        DECLARE @ISSUBASSY BIT;
                                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0);
                                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0);
                                                        DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
                                                        DECLARE @IS_MOBILE_SYNC_APPLICABLE BIT = 0;
                                                        DECLARE @ModelID NUMERIC(18,0); 
                                                        DECLARE @SCANNED_PK_ID INT;
                                                        DECLARE @VIN NVARCHAR(50);
                                                        DECLARE @SUB_ASSY_PART_NUMBER NVARCHAR(50);
                                                        DECLARE @SyncDataExpiryDays INT;
                                                        DECLARE @FilteredSchedules TABLE (PK_ID INT);
                                                        DECLARE @IS_SCAN_HISTORY_EXISTS BIT;

                                                        SET @SCANNED_DATETIME      = '{0}';
                                                        SET @ISSUBASSY             = {1};
                                                        SET @PK_ID_VEHICLE         = {2};
                                                        SET @PK_ID_PROCESS         = {3};
                                                        SET @PK_ID_SUBASSEMBLY     = {4};
                                                        SET @VIN                   = '{5}';
                                                        SET @SUB_ASSY_PART_NUMBER  = '{6}';
                                                        SET @SyncDataExpiryDays    = {7};

                                                        IF @ISSUBASSY = 0
                                                        BEGIN
                                                            SELECT TOP 1 
                                                                @SCANNED_PK_ID = PK_ID,
                                                                @ModelID = CASE 
                                                                               WHEN ISNULL(MODEL_CD, '') <> '' 
                                                                                    THEN (SELECT TOP 1 PK_ID_MODEL 
                                                                                          FROM TB_M_KATASHIKI_MASTER 
                                                                                          WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                                                                                REPLACE(REPLACE(V.MODEL_CD, ' ', ''), '-', ''))
                                                                               ELSE (SELECT TOP 1 PK_ID_MODEL 
                                                                                     FROM TB_M_SUFFIX_MASTER 
                                                                                     WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                                                                           END
                                                            FROM TB_R_VEHICLE V
                                                            WHERE VIN = @VIN
                                                            ORDER BY PK_ID ASC;
                                                        END
                                                        ELSE
                                                        BEGIN
                                                            SELECT TOP 1 
                                                                @SCANNED_PK_ID = PK_ID,
                                                                @ModelID = CASE 
                                                                               WHEN ISNULL(KATASHIKI_CD, '') <> '' 
                                                                                    THEN (SELECT TOP 1 PK_ID_MODEL 
                                                                                          FROM TB_M_KATASHIKI_MASTER 
                                                                                          WHERE REPLACE(REPLACE(KATASHIKI_CD, ' ', ''), '-', '') = 
                                                                                                REPLACE(REPLACE(SA.KATASHIKI_CD, ' ', ''), '-', ''))
                                                                               ELSE (SELECT TOP 1 PK_ID_MODEL 
                                                                                     FROM TB_M_SUFFIX_MASTER 
                                                                                     WHERE VEHICLE_SUFFIX_CODE = SA.SUFFIX_CD)
                                                                           END
                                                            FROM TB_R_SUBASSEMBLY SA
                                                            WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSY_PART_NUMBER
                                                            ORDER BY PK_ID ASC;
                                                        END;

                                                        SELECT TOP 1 
                                                            @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID
                                                        FROM TB_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                          AND APPLICABLE_SCHEDULE_ID IS NOT NULL
                                                          AND APPLICABLE_SCHEDULE_ID > 0
                                                          AND (
                                                                (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)
                                                             OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                              );
                                                         SET @IS_SCAN_HISTORY_EXISTS = 
                                                            CASE 
                                                                WHEN EXISTS (
                                                                    SELECT 1
                                                                    FROM TB_R_VEH_PR_SCAN_HIST
                                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                                      AND APPLICABLE_SCHEDULE_ID IS NOT NULL
                                                                      AND (
                                                                            (@ISSUBASSY = 1 AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)
                                                                         OR (@ISSUBASSY = 0 AND PK_ID_VEHICLE = @PK_ID_VEHICLE)
                                                                          )
                                                                )
                                                                THEN 1 ELSE 0
                                                            END;

                                                        IF @APPLICABLE_SCHEDULE_ID IS NOT NULL AND @APPLICABLE_SCHEDULE_ID > 0
                                                        BEGIN
                                                            SELECT TOP 1 
                                                                @IMPLEMENTED_DATETIME = CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
                                                            FROM TB_M_SCHEDULE
                                                            WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
                                                              AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                              AND PK_ID_MODEL = @ModelID
                                                              AND IS_ACTIVE = 1;

                                                            IF DATEDIFF(DAY, @IMPLEMENTED_DATETIME, @SCANNED_DATETIME) >= @SyncDataExpiryDays
                                                            BEGIN
                                                                SELECT TOP 1 
                                                                    @APPLICABLE_SCHEDULE_ID = PK_ID
                                                                FROM TB_M_SCHEDULE
                                                                WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                                  AND PK_ID_MODEL = @ModelID
                                                                  AND IS_ACTIVE = 1
                                                                  AND CAST(SCHEDULE_IMPLIMENT_DATE AS DATE) <= CAST(@SCANNED_DATETIME AS DATE)
                                                                ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
                                                            END
                                                        END;

                                                        IF @APPLICABLE_SCHEDULE_ID IS NULL OR @APPLICABLE_SCHEDULE_ID <= 0
                                                        BEGIN
                                                            SELECT TOP 1 
                                                                @APPLICABLE_SCHEDULE_ID = PK_ID
                                                            FROM TB_M_SCHEDULE
                                                            WHERE PK_ID IN (SELECT PK_ID FROM @FilteredSchedules)
                                                              AND IS_ACTIVE = 1
                                                              AND MOBILE_SYNCH_DATETIME IS NOT NULL
                                                              AND (
                                                                    (SCHEDULE_IMPLIMENT_TIME IS NOT NULL 
                                                                     AND @SCANNED_DATETIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) 
                                                                                               + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                                                                 OR (SCHEDULE_IMPLIMENT_TIME IS NULL)
                                                                  )
                                                              AND (
                                                                    (@ISSUBASSY = 0 AND ISNULL(PK_ID_VEHICLE, 0) <= @SCANNED_PK_ID)
                                                                 OR (@ISSUBASSY = 1 AND ISNULL(PK_ID_SUBASSY, 0) <= @SCANNED_PK_ID)
                                                                  )
                                                            ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
                                                        END;


                                                        SELECT 
                                                            @APPLICABLE_SCHEDULE_ID AS APPLICABLE_SCHEDULE_ID,
                                                            @IS_MOBILE_SYNC_APPLICABLE AS IS_MOBILE_SYNC_APPLICABLE,
	                                                        @IS_SCAN_HISTORY_EXISTS AS SCAN_HISTORY_ENTRY;;
                                                        ";

                            checkScheduleQuery = string.Format(checkScheduleQuery, ServerDateTime1.ToString("yyyy-MM-dd"),ip.isSubAssy, VehicleId.ToString(), tbmProcessDtls.PK_ID.ToString(), SubAssyVehicleId, pendingVehicle.VIN_NO, pendingVehicle.VIN_NO, ip.SyncDataExpiryDays);
                            bool ScanHistoryEntry = false;
                            rc = dbc.ExecuteSql(ref errorMessage, checkScheduleQuery, ref tmpdtTables);
                            if(rc> 0)
                            {
                                if(tmpdtTables.Rows[0]["SCAN_HISTORY_ENTRY"] != DBNull.Value &&
                    Convert.ToInt32(tmpdtTables.Rows[0]["SCAN_HISTORY_ENTRY"]) == 1)
                                {
                                    ScanHistoryEntry = true;
                                }

                            }
                            if (rc > 0 && ScanHistoryEntry)
                            {
                                int latestApplicableScheduleId = Convert.ToInt32(tmpdtTables.Rows[0]["APPLICABLE_SCHEDULE_ID"]);


                                string updateApplicableScheduleQuery = @"
                                                                UPDATE TB_R_VEH_PR_SCAN_HIST
                                                                SET APPLICABLE_SCHEDULE_ID = {0}
                                                                WHERE PK_ID_VEHICLE = {1}
                                                                    AND PK_ID_PROCESS = {2}";

                                List<string> updatedParams = new List<string>
                                {
                                    latestApplicableScheduleId.ToString(),
                                    VehicleId.ToString(),
                                    tbmProcessDtls.PK_ID.ToString()
                                };

                                string formattedUpdateQuerys = string.Format(updateApplicableScheduleQuery, updatedParams.ToArray());
                                rc = dbc.ExecuteSql(ref errorMessage, formattedUpdateQuerys);

                                if (rc < 0)
                                {
                                    log.Error("Error updating applicable schedule ID: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                               
                            }
                            else
                            {
                                PostVehicleApplicableIdDetailsIP ipd = new PostVehicleApplicableIdDetailsIP();
                                ipd.process_Id = Convert.ToInt32(tbmProcessDtls.PK_ID);
                                ipd.isSubAssy = ip.isSubAssy;
                                ipd.vin = ip.isSubAssy ? "":pendingVehicle.VIN_NO;
                                ipd.sub_Assy_Part_No = ip.isSubAssy ? pendingVehicle.VIN_NO : "";
                                ipd.SyncDataExpiryDays = ip.SyncDataExpiryDays;


                                PostVehicleApplicableIdDetailsOP opd = new PostVehicleApplicableIdDetailsOP();
                                VehicleApplicableIdBL bl1 = new VehicleApplicableIdBL(ref dbc);
                                rca = bl1.PostVehicleApplicableIdDetails(ref ipd, ref opd);
                                if (rca.returnValue < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = -1;
                                    return rca.returnValue;
                                }
                                #region Scan History Entry

                                string pendingsqlScanHistoryTemplate = @"
                                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                            DECLARE @PK_ID_LINE NUMERIC(18,0)
                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
											DECLARE @IS_RENTRY_CONFIRMED VARCHAR(20)
											DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
											DECLARE @ACTION_INITIATED NUMERIC(20,0)
											DECLARE @LINE_CODE VARCHAR(20)
											DECLARE @USER_ID VARCHAR(15)
                                            DECLARE @IS_MANDATORY BIT
                                            DECLARE @PK_ID_GROUP NUMERIC(18,0)
                                            DECLARE @IS_INLINEREPAIR BIT
                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                            DECLARE @IS_SUB_ASSEMBLY BIT;
                                            DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0);
                                            DECLARE @APPLICABLE_SCHEDULE_ID NUMERIC(18,0);
                                           

											SET @USER_ID = '{0}'
											SET @PK_ID_PROCESS = {1}
											SET @IS_RENTRY_CONFIRMED = '{2}'
											set @ACTION_INITIATED = {3}
											SET @PK_ID_VEHICLE = {4}
											SET @ENTRY_COUNT = {5}
                                            SET @PK_ID_LINE = {6}
                                            SET @LINE_CODE = '{7}'
                                            SET @PK_ID_GROUP = {8}
                                            SET @IS_INLINEREPAIR = {9}
                                            SET @PK_ID_DIVISION = {10}
                                            SET @PK_ID_SUBASSEMBLY = {11};
                                            SET @APPLICABLE_SCHEDULE_ID = {12};
                                            SELECT @IS_MANDATORY = ISNULL(IS_MANDATORY, 0)  FROM TB_M_LINE_MASTER WHERE PK_ID = @PK_ID_LINE;
                                               

                                            IF(@ENTRY_COUNT = 0 OR @IS_MANDATORY = 0)
                                            BEGIN
                                            IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_PR_SCAN_HIST WHERE ((PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE <> 0 AND PK_ID_VEHICLE = {4}) OR (PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY <> 0 AND PK_ID_SUBASSEMBLY = {11}))  AND PK_ID_PROCESS = {1})
                                              BEGIN
	                                            INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE,PK_ID_GROUP,PK_ID_DIVISION, SCAN_TYPE, APPLICABLE_SCHEDULE_ID)
	                                            VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,
                                                @PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE,@PK_ID_GROUP, @PK_ID_DIVISION, 'MOBILE',@APPLICABLE_SCHEDULE_ID)
                                              END
                                            ELSE
                                              BEGIN
                                                 UPDATE TB_R_VEH_PR_SCAN_HIST
                                                                SET APPLICABLE_SCHEDULE_ID = {12}
                                                                WHERE ((PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE <> 0 AND PK_ID_VEHICLE = {4}) OR (PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY <> 0 AND PK_ID_SUBASSEMBLY = {11})) 
                                                                    AND PK_ID_PROCESS = {1}
                                              END

          
                                            END
                                            ";

                                sParams = new List<string>();
                                tmpdtTable = new DataTable();
                                sParams.Add(ip.userId);
                                sParams.Add(ip.is_Inline_Repair == true ? ip.process_Id.ToString() : tbmProcessDtls.PK_ID.ToString());
                                sParams.Add(ip.isReEntryConfirmed.ToString());
                                sParams.Add(ip.actionInitiated.ToString());
                                sParams.Add(( VehicleId != 0) ? VehicleId.ToString() : "NULL");
                                sParams.Add(tmpEntryCount.ENTRY_COUNT == null ? "0" : tmpEntryCount.ENTRY_COUNT.ToString());
                                sParams.Add(ip.is_Inline_Repair == true ? (ip.group_Id > 0 ? tbmGrpDtls.PK_ID_LINE.ToString() : (ip.process_Id > 0 ? tbmProcessDtls.PK_ID_LINE.ToString() : tbmLineDtls.PK_ID.ToString())) : tbmProcessDtls.PK_ID_LINE.ToString());
                                sParams.Add(ip.lineCode);
                                sParams.Add(ip.group_Id == 0 ? "0" : ip.group_Id.ToString());
                                sParams.Add(ip.is_Inline_Repair == true ? "1" : "0");
                                sParams.Add(ip.user_division_id.ToString());
                                sParams.Add((SubAssyVehicleId != 0) ? SubAssyVehicleId.ToString() : "NULL");
                                sParams.Add(rca.APPLICABLE_ID.ToString());


                                SqlQuery = string.Format(pendingsqlScanHistoryTemplate, sParams.ToArray());

                                log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);

                                //log.Info("Query: " + SqlQuery);
                                log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                                if (rc < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnValue = rc;
                                    op.returnMessage = errorMessage;
                                    return rc;
                                }

                                #endregion
                            }

                            List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                            if (ip.isSubAssy)
                            {
                                whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + SubAssyVehicleId + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT + 1;
                            }
                            else
                            {
                                whereCondition = " WHERE PK_ID_VEHICLE = " + VehicleId + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT + 1;
                            }
                            
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                            #region Pending Process
                            if (VehicleId != 0 || SubAssyVehicleId != 0)
                            {
                                
                                sParamValues = new List<String>();
                                string SqlInsertQueryTemplate = string.Empty;
                                SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                           DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
                                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)  
										                    DECLARE @USER_DEPT VARCHAR(100)
                                                            DECLARE @USER_ID VARCHAR(50)
                                                            DECLARE @PROCESS_CODE VARCHAR(50)
                                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
										                    DECLARE @SL_NO NUMERIC(18,0)
                                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                                            

                                                            SET @PK_ID_VEHICLE = {0}
                                                            SET @PK_ID_SUBASSEMBLY = {1}
                                                            SET @PK_ID_PROCESS = {2}
                                                            SET @USER_ID = '{3}'
                                                            SET @PROCESS_CODE = '{4}'
                                                            SET @ENTRY_COUNT = {5}
                                                            SET @PK_ID_DIVISION = {6}
                                                            

										                    SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
										                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
										                    JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS
										
                                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE ((@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
            OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                            (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0)
                                                                BEGIN
                                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE ((@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
            OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY)) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                                (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0
                                                            END

                                                            INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,
                                                            IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,INSPECTION_DEPT,PK_ID_DIVISION
                                                            )
                                                            VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,@PK_ID_PROCESS,5,1,@PROCESS_CODE,0,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@USER_DEPT,@PK_ID_DIVISION)

										                    IF @PK_ID_VEHICLE IS NOT NULL
                                                            BEGIN
                                                                SELECT 
                                                                    DEFECT.PK_ID,
                                                                    VEH.VIN AS VIN
                                                                FROM 
                                                                    TB_R_VEH_DEFECT_H DEFECT
                                                                JOIN 
                                                                    TB_R_VEHICLE VEH ON DEFECT.PK_ID_VEHICLE = VEH.PK_ID
                                                                WHERE 
                                                                    DEFECT.PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                            END
                                                            ELSE IF @PK_ID_SUBASSEMBLY IS NOT NULL
                                                            BEGIN
                                                                SELECT 
                                                                    DEFECT.PK_ID,
                                                                    SUB.SUB_ASSEMBLY_PART_NUMBER  AS VIN
                                                                FROM 
                                                                    TB_R_VEH_DEFECT_H DEFECT
                                                                JOIN 
                                                                    TB_R_SUBASSEMBLY SUB ON DEFECT.PK_ID_SUBASSEMBLY = SUB.PK_ID
                                                                WHERE 
                                                                    DEFECT.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                            END";
                                if (tmpDefectH == null || tmpDefectH.Count() == 0)
                                {
                                    sParamValues = new List<string>();
                                    SqlQuery = string.Empty;
                                    if (ip.isSubAssy) 
                                    {
                                        sParamValues.Add(VehicleId == 0 ? "NULL" : VehicleId.ToString()); 
                                        sParamValues.Add(SubAssyVehicleId.ToString() ?? "NULL"); 
                                    }
                                    else 
                                    {
                                        sParamValues.Add(VehicleId.ToString()); 
                                        sParamValues.Add("NULL");
                                    }
                                   
                                    sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                                    sParamValues.Add(ip.userId.ToString());
                                    sParamValues.Add(tbmProcessDtls.PROCESS_CODE);
                                    sParamValues.Add("1");
                                    sParamValues.Add(ip.user_division_id.ToString());
                                    SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                                    QuerLists.Add(SqlQuery);

                                }

                            }
                            #endregion
                        }
                    }
                    if (QuerLists.Count > 0)
                    {
                        rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                    }
                    if (rc < 0)
                    {
                        log.Error("Error - Executing: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                    if (rc >= 0)
                    {
                        try
                            {
                            List<string> VIN = new List<string>();
                            if (oDsResults != null && oDsResults.Tables != null)
                            {
                                for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                                {
                                    if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                                    {
                                        string VehicleNumber = string.Empty;
                                        VehicleNumber = oDsResults.Tables[itr].Rows[0]["VIN"].ToString();
                                        VIN.Add(VehicleNumber);
                                    }
                                }
                            }
                                FirebaseNotificationService firebaseNotificationService = new FirebaseNotificationService();
                                string SqlFirebaseQuery = string.Empty;
                                SqlFirebaseQuery = @"   DECLARE @PK_ID_PROCESS INT = {0};
                                    DECLARE @PK_ID_LINE INT = {1};
                                    DECLARE @PK_ID_GROUP INT = (
                                                                    SELECT TOP 1 PK_ID_GROUP
                                                                    FROM [TB_M_PROCESS_GROUP_MAP]
                                                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                                    AND IS_ACTIVE = 1
                                                                );
                                    SELECT DEVICE_TOKEN
                                    FROM TB_M_FIREBASE_TOKEN
                                    WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                      OR PK_ID_LINE = @PK_ID_LINE
                                      OR PK_ID_GROUP = @PK_ID_GROUP
                                      AND IS_ACTIVE = 1
                                      AND IS_QG_PENDING= 1";
                                sParamValues = new List<String>();
                                DataTable dataTable = new DataTable();
                                List<string> deviceTokens = new List<string>();
                                sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
                                sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
                                SqlQuery = string.Format(SqlFirebaseQuery, sParamValues.ToArray());
                                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
                                if (rc > 0)
                                {

                                    if (dataTable != null && dataTable.Rows != null && dataTable.Rows.Count > 0)
                                    {
                                        foreach (DataRow dataRow in dataTable.Rows)
                                        {
                                            string deviceToken = dataRow["DEVICE_TOKEN"].ToString();
                                            if (!string.IsNullOrEmpty(deviceToken))
                                            {
                                                deviceTokens.Add(deviceToken);
                                            }
                                        }
                                    }
                                    if (deviceTokens.Count > 0)
                                    {
                                        ip.deviceToken = deviceTokens;
                                        ip.VIN = VIN;
                                        ip.Process_Name = tbmProcessDtls.PROCESS_NAME;
                                        //foreach (var item in VIN)
                                        //{
                                        //   string notificationTitle = "Pending Notification";

                                        //   string notificationBody = item + " missed inspection in the " + tbmProcessDtls.PROCESS_NAME + " process";  // Customize as needed
                                        //   firebaseNotificationService.SendNotificationToMultipleDevices(deviceTokens, notificationTitle, notificationBody);

                                        // }
                                        
                                        

                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex.ToString());
                            }

                        }
                    }
                #endregion


                tbLineLists = new List<TB_M_LINE_MASTER>();
                whereCondition = " WHERE IS_DEFECT_STATUS_CHANGED = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineLists);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                string subAssyMarrProcessQry = @"DECLARE @PK_ID_PROCESS NUMERIC(18, 0);
                                                DECLARE @PK_ID_VEHICLE NUMERIC(18, 0);

                                                SET @PK_ID_PROCESS = {0}; 
                                                SET @PK_ID_VEHICLE = {1};

                                                DECLARE @IS_MARRIAGE_PROCESS BIT = 0;
                                                DECLARE @IS_MARRIAGE_PROCESS_COMPLETED BIT = 0;

                                                IF EXISTS (
                                                    SELECT 1 
                                                    FROM TB_M_SUB_ASSEMBLY_PART_MASTER 
                                                    WHERE PK_ID_PROCESS_MASTER = @PK_ID_PROCESS
                                                )
                                                BEGIN
                                                    SET @IS_MARRIAGE_PROCESS = 1;

                                                    IF EXISTS (
                                                        SELECT 1 
                                                        FROM TB_R_VEH_PR_SCAN_HIST 
                                                        WHERE PK_ID_PROCESS = @PK_ID_PROCESS
                                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                        AND Action_Initiated = 1
                                                    )
                                                    BEGIN
                                                        SET @IS_MARRIAGE_PROCESS_COMPLETED = 1;
                                                    END
                                                END


                                                SELECT 
                                                    @IS_MARRIAGE_PROCESS AS IS_MARRIAGE_PROCESS,
                                                    @IS_MARRIAGE_PROCESS_COMPLETED AS IS_MARRIAGE_PROCESS_COMPLETED;
;
                                                ";

                sParams = new List<string>();
                sParams.Add(tbmProcessDtls.PK_ID.ToString());
                sParams.Add(tbrVehDtls.PK_ID.ToString());
                SqlQuery = string.Format(subAssyMarrProcessQry, sParams.ToArray());
                QuerLists = new List<string>();
                oDsResults = new DataSet();
                QuerLists.Add(SqlQuery);
                if (QuerLists.Count > 0)
                {
                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                }
                if (oDsResults != null && oDsResults.Tables != null && oDsResults.Tables.Count > 0)
                {
                    bool isMarriageProcess = false;
                    bool isMarriageProcessCompleted = false;
                    if (oDsResults.Tables[0].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                    {

                        DataRow row = oDsResults.Tables[0].Rows[0];

                        isMarriageProcess = Convert.ToBoolean(row["IS_MARRIAGE_PROCESS"]);
                        isMarriageProcessCompleted = Convert.ToBoolean(row["IS_MARRIAGE_PROCESS_COMPLETED"]);
                        op.isMarriageProcess = isMarriageProcess;
                        op.isMarriageProcessCompleted = isMarriageProcessCompleted;

                    }
                    if (isMarriageProcessCompleted)
                    {
                        string subAssyPendingQuery = @"DECLARE @PK_ID_PROCESS NUMERIC(18, 0);
                                                DECLARE @PK_ID_VEHICLE NUMERIC(18, 0);

                                                SET @PK_ID_PROCESS = {0}; 
                                                SET @PK_ID_VEHICLE = {1};

                                                SELECT DISTINCT PK_ID_SUB_ASSY_PART 
                                                FROM TB_R_VEH_DEFECT_H 
                                                WHERE DECLARATION_TYPE IN (11) 
                                                AND PK_ID_PROCESS = @PK_ID_PROCESS
                                                AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                AND IS_CLOSED = 0;
                        
;
                                                ";
                        SqlQuery = string.Format(subAssyPendingQuery, sParams.ToArray());
                        DataTable dt = new DataTable();
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            foreach (DataRow dataRow in dt.Rows)
                            {
                                int pk_id = 0;
                                int.TryParse(dataRow["PK_ID_SUB_ASSY_PART"].ToString(), out pk_id);
                                op.subAssyPartId.Add(pk_id);
                            }


                        }

                    }

                }
               

                #region Change defect status

                if (ip.isReEntryConfirmed == true && tbmProcessDtls != null && tbmProcessDtls.PK_ID != 0 && tbrVehDtls != null && tbrVehDtls.PK_ID != 0)
                {
                    List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                    whereCondition = " Where PK_ID_VEHICLE = '" + tbrVehDtls.PK_ID + "' and DECLARATION_TYPE in (1,2,3,4,7)";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    PutTransactionEntryStatusIP ipdc = new PutTransactionEntryStatusIP();
                    PutTransactionEntryStatusOP opdc = new PutTransactionEntryStatusOP();
                    ipdc.linePkId = tbmProcessDtls.PK_ID_LINE.ToString();
                    ipdc.vehDefects = tmpDefects;
                    ipdc.VehPkId = tbrVehDtls.PK_ID.ToString();
                    ipdc.DefectStatusChangeTo = ip.DefectStatusChangeTo;
                    PutTransactionEntryStatusBL BL = new PutTransactionEntryStatusBL(ref dbc);
                    BL.PutTransactionEntryStatus(ref ipdc, ref opdc);
                }

                #endregion

                #region ReEntry Count updation for IS_DEFECT_STATUS_CHANGED = 1 lines
                if (tbmProcessDtls != null && tbmProcessDtls.PK_ID != 0 && tbrVehDtls != null && tbrVehDtls.PK_ID != 0)
                {
                    var updateFlag = tbLineLists.Where(x => x.PK_ID == tbmProcessDtls.PK_ID_LINE).ToList();
                    if (updateFlag != null && updateFlag.Count == 0)
                    {

                        reEntryCountupdtInDefectStatusChngLine = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,1)";
                        foreach (TB_M_LINE_MASTER lm in tbLineLists)
                        {
                            var LineEntryCount = EntryCountLists.Where(x => x.PK_ID_LINE == lm.PK_ID).ToList();
                            if (LineEntryCount == null || LineEntryCount.Count == 0)
                            {
                                sParams = new List<string>();
                                sParams.Add(tbrVehDtls.PK_ID.ToString());
                                sParams.Add(lm.PK_ID.ToString());
                                string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
                                //QueryLists.Add(sqlQuery);
                                rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
                            }
                        }
                        if (tbLineLists != null && tbLineLists.Count > 0)
                        {
                            reEntryCountupdtInDefectStatusChngLine = @"UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE in ({1})";
                            string PkIdLines = string.Join(",", tbLineLists.Select(b => b.PK_ID).ToArray());

                            sParams = new List<string>();
                            sParams.Add(tbrVehDtls.PK_ID.ToString());
                            sParams.Add(PkIdLines);
                            string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
                            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
                        }

                    }
                }
                #endregion
                if (ip.isSubAssy)
                {
                    if (tbrSubAssyDtls != null && tbrSubAssyDtls.PK_ID == 0)
                    {
                        tbrSubAssyDtls = new TB_R_SUBASSEMBLY();
                        whereCondition = " WHERE SUB_ASSEMBLY_PART_NUMBER = '" + ip.sub_Assy_Part_No + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbrSubAssyDtls);
                        if (rc < 0)
                        {
                            op.returnValue = -2;
                            op.returnMessage = errorMessage;
                            return rc;
                        }

                    }
                    else
                    {
                        op.subAssyDetails = tbrSubAssyDtls;
                    }
                }
                else
                {
                    if (tbrVehDtls != null && tbrVehDtls.PK_ID == 0)
                    {
                        tbrVehDtls = new TB_R_VEHICLE();
                        whereCondition = " WHERE VIN = '" + ip.vin + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
                        if (rc < 0)
                        {
                            op.returnValue = -2;
                            op.returnMessage = errorMessage;
                            return rc;
                        }

                    }
                    else
                    {
                        op.vehicleDetails = tbrVehDtls;
                    }

                }
               
               
                
            }
            catch (Exception Ex)
            {
                op.returnValue = -1;
                op.returnMessage = Ex.Message;
            }

            return 1;
        }

        //public int InsertHenkatenDetails( ref PostVehicleTransactionDetailsIP ip, TB_R_VEHICLE tB_R_VEHICLE, TB_R_SUBASSEMBLY tB_R_SUBASSEMBLY,ref PostVehicleTransactionDetailsOP op)
        //{
        //    TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
        //    TB_M_HENKATHEN_CATEGORY tbmCategoryDtls = new TB_M_HENKATHEN_CATEGORY();
        //    string SqlInsertQueryTemplate = string.Empty;
        //    string oTempFilePath = string.Empty;
        //    List<String> QuerLists = new List<String>();
        //    string SqlQuery = string.Empty;
        //    List<string> sParamValues = new List<string>();
        //    DataTable dataTable = new DataTable();
        //    int PK_ID_HENKATEN = 0;
        //    TB_M_SUFFIX_MASTER tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
        //    TB_M_MODEL_COLOR tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
        //    TB_M_MANUAL_SFX_MAP tB_M_MANUAL_SFX_MAP = new TB_M_MANUAL_SFX_MAP();
        //    string SUFFIX_CD = string.Empty;
        //    string COLOR_CD = string.Empty;
        //    string MANUAL_CD = string.Empty;
        //    string PHOTO_PATH = string.Empty;
        //    List<int> insertedPkIds = new List<int>();
        //    if (ip.henkatenDetails != null)
        //    {
        //        whereCondition = " WHERE PK_ID = '" +  ip.henkatenDetails.PK_ID_PROCESS + "' AND IS_ACTIVE = 1";
        //        tbmProcessDtls = new TB_M_PROCESS_MASTER();
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
        //        if (rc < 0)
        //        {
                  
        //            return rc;
        //        }
        //        if (!string.IsNullOrEmpty(ip.userId))
        //        {
        //            DataTable oDtShiftDetails = new DataTable();
        //            SqlQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
        //                    SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
        //                    Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

        //                    SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM
        //                    JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
        //                    JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
        //                    OUTER APPLY
        //                    (
	       //                     SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
	       //                     JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
	       //                     WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
        //                    ) SHIFT_DETAILS
        //                    WHERE UM.USER_ID = '{0}'";

        //            List<string> sParams = new List<string>();
        //            sParams.Add(ip.userId.ToString());
        //            SqlQuery = string.Format(SqlQuery, sParams.ToArray());

        //            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref oDtShiftDetails);
        //            if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
        //            {
        //                int shiftId = 0;
        //                int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
        //                ip.shiftId = shiftId;
        //            }
        //        }
        //        whereCondition = " WHERE PK_ID = '" + ip.henkatenDetails.PK_ID_CATEGORY + "' AND IS_ACTIVE = 1";
        //        tbmCategoryDtls = new TB_M_HENKATHEN_CATEGORY();
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tbmCategoryDtls);
        //        if (rc < 0)
        //        {

        //            return rc;
        //        }
        //        SqlInsertQueryTemplate = @"DECLARE @PK_ID_PLANT NUMERIC(18,0)
        //                                DECLARE @PK_ID_LINE NUMERIC(18,0)
        //                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
        //                                DECLARE @PK_ID_SHIFT NUMERIC(18,0)
        //                                DECLARE @IS_HENKATEN_DECLARED BIT
        //                                DECLARE @HENKATEN_CATEGORY VARCHAR(100)
        //                                DECLARE @PK_ID_HENKATEN_CATEGORY NUMERIC(18,0)
        //                                DECLARE @PK_ID_HENKATEN_CONDITION NUMERIC(18,0)
        //                                DECLARE @HENKATEN_DESCRIPTION VARCHAR(400)
        //                                DECLARE @HENKATEN_ACTION varchar(50)
        //                                DECLARE @SELECTION_CRITERIA NUMERIC(1,0)
        //                                DECLARE @PHOTO_PATH VARCHAR(250)
        //                                DECLARE @START_PK_ID_VEHICLE NUMERIC(18,0)
        //                                DECLARE @START_PK_ID_SUBASSY NUMERIC(18,0)
        //                                DECLARE @CREATED_BY VARCHAR(20)
        //                                DECLARE @SELECTED_TYPES VARCHAR(600)
        //                                DECLARE @USER_ID VARCHAR(20)
        //                                DECLARE @TEMP_FILE_PATH VARCHAR(150)
        //                                DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                        

        //                                SET @PK_ID_PLANT = {0}
        //                                SET @PK_ID_LINE = {1}
        //                                SET @PK_ID_PROCESS = {2}
        //                                SET @PK_ID_SHIFT = {3}
        //                                SET @IS_HENKATEN_DECLARED = {4}
        //                                SET @HENKATEN_CATEGORY = '{5}'
        //                                SET @PK_ID_HENKATEN_CATEGORY = {6}
        //                                SET @PK_ID_HENKATEN_CONDITION = {7}
        //                                SET @HENKATEN_DESCRIPTION = '{8}'
        //                                SET @HENKATEN_ACTION = '{9}'
        //                                SET @SELECTION_CRITERIA = {10}
        //                                SET @START_PK_ID_VEHICLE = {11}
        //                                SET @START_PK_ID_SUBASSY = {12}
        //                                SET @CREATED_BY = '{13}'
        //                                SET @SELECTED_TYPES = '{14}'
        //                                SET @TEMP_FILE_PATH = '{15}'
        //                                SET @PK_ID_DIVISION = {16}
                                       

        //                                INSERT INTO TB_R_HENKATEN_DETAILS(
        //                                PK_ID_PLANT, PK_ID_LINE, PK_ID_PROCESS, PK_ID_SHIFT, IS_HENKATEN_DECLARED,HENKATEN_CATEGORY,PK_ID_HENKATEN_CATEGORY,PK_ID_HENKATEN_CONDITION,HENKATEN_DESCRIPTION,HENKATEN_ACTION,SELECTION_CRITERIA,
        //                                START_PK_ID_VEHICLE,START_PK_ID_SUB_ASSY,CREATED_BY,CREATED_DATE,SELECTED_TYPES, PK_ID_DIVISION)
        //                                VALUES(@PK_ID_PLANT,@PK_ID_LINE,@PK_ID_PROCESS,@PK_ID_SHIFT,@IS_HENKATEN_DECLARED,@HENKATEN_CATEGORY,@PK_ID_HENKATEN_CATEGORY,@PK_ID_HENKATEN_CONDITION,@HENKATEN_DESCRIPTION,@HENKATEN_ACTION,@SELECTION_CRITERIA,
        //                                @START_PK_ID_VEHICLE,@START_PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@SELECTED_TYPES, @PK_ID_DIVISION)

        //                                SELECT @@IDENTITY PK_ID_HENKATEN, @TEMP_FILE_PATH TEMP_PATH";
        //        oTempFilePath = String.Empty;
                
        //        sParamValues = new List<String>();
                
        //        if (ip.henkatenDetails.HENKATEN_IMAGE_IN_BYTE != null)
        //        {
        //            //guid is generated to avoid duplication of file name
        //            Guid guid = Guid.NewGuid();
        //            oTempFilePath = ip.defectImagePath + "TempDefect\\" + DateTime.Now.ToString("yyyyMMddHHss") + "_" + guid.ToString("N").Substring(0, 10) + ".jpg";
        //            System.IO.File.WriteAllBytes(oTempFilePath, ip.henkatenDetails.HENKATEN_IMAGE_IN_BYTE);
        //        }
        //        sParamValues.Add(tbmProcessDtls.PK_ID_PLANT.ToString());
        //        sParamValues.Add(tbmProcessDtls.PK_ID_LINE.ToString());
        //        sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
        //        sParamValues.Add(ip.shiftId.ToString());
        //        sParamValues.Add("1");
        //        sParamValues.Add(tbmCategoryDtls.HENKATHEN_CATEGORY_NAME.ToString());
        //        sParamValues.Add(ip.henkatenDetails.PK_ID_CATEGORY.ToString());
        //        sParamValues.Add(ip.henkatenDetails.PK_ID_CONDITION.ToString());
        //        sParamValues.Add(ip.henkatenDetails.HENKATEN_DESCRIPTION.ToString());
        //        sParamValues.Add(ip.henkatenDetails.HENKATEN_ACTION.ToString());
        //        sParamValues.Add(ip.henkatenDetails.SELECTED_CRITERIA.ToString());
        //        sParamValues.Add(tB_R_VEHICLE.PK_ID.ToString() == "0" ? "NULL" : tB_R_VEHICLE.PK_ID.ToString() );
        //        sParamValues.Add(tB_R_SUBASSEMBLY.PK_ID.ToString() == "0" ? "NULL" : tB_R_SUBASSEMBLY.PK_ID.ToString());
        //        sParamValues.Add(ip.userId.ToString());
        //        sParamValues.Add(ip.henkatenDetails?.SELECTED_TYPES?.ToString());
        //        sParamValues.Add(oTempFilePath);
        //        sParamValues.Add(tbmProcessDtls.PK_ID_DIVISION.ToString());
        //        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
               
        //         rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
        //         if(rc >= 0)
        //         {
        //            if (dataTable != null && dataTable.Rows.Count > 0)
        //            {

        //                int.TryParse(dataTable.Rows[0]["PK_ID_HENKATEN"].ToString(), out PK_ID_HENKATEN);
        //                insertedPkIds.Add(PK_ID_HENKATEN);

        //                string defectNo = PK_ID_HENKATEN.ToString();
        //                oTempFilePath = dataTable.Rows[0]["TEMP_PATH"].ToString();
        //                if (!string.IsNullOrWhiteSpace(oTempFilePath))
        //                {
        //                    System.IO.FileInfo defectFile = new System.IO.FileInfo(oTempFilePath);
        //                    // Check if file is there  
        //                    if (defectFile.Exists)
        //                    {
        //                        System.IO.FileInfo ActualFile = new System.IO.FileInfo(ip.defectImagePath + defectNo + ".jpg");
        //                        if (!ActualFile.Exists)
        //                        {
        //                            //ActualFile.Delete();
        //                            string OrgFilepath = ip.defectImagePath + defectNo + ".jpg";
        //                            defectFile.MoveTo(OrgFilepath);

        //                        }
        //                    }

        //                }
        //                PHOTO_PATH = ip.defectImagePath + PK_ID_HENKATEN + ".jpg";
        //                string filePathQuery = "UPDATE TB_R_HENKATEN_DETAILS SET PHOTO_PATH =  '" + PHOTO_PATH +"' where PK_ID IN(" + PK_ID_HENKATEN + ")";

        //                rc = dbc.ExecuteSql(ref errorMessage, filePathQuery);
        //                if (rc < 0)
        //                {
        //                    log.Error("Error: Photo path updation" + errorMessage);
        //                    op.returnValue = rc;
        //                    op.returnMessage = errorMessage;
        //                    return rc;
        //                }
        //                string UpdationQuery = "WITH DivisionDetails AS (SELECT \r\n        DM.PK_ID AS DivisionID,\r\n        DRM.DEFECT_RESP_SHOP_CD AS ShopCode\r\n    FROM TB_M_DIVISION_MASTER DM\r\n    JOIN TB_M_DEFECT_RESP_MASTER DRM\r\n        ON DM.PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID\r\n),\r\nShiftDetails AS (\r\n    SELECT \r\n        SM.PK_ID AS ShiftID,\r\n        SM.SHIFT_NAME AS ShiftName\r\n    FROM TB_M_SHIFT_MASTER SM\r\n),\r\nHenkatenDetails AS (\r\n    SELECT \r\n        HD.PK_ID,\r\n        DD.ShopCode,\r\n        SD.ShiftName,\r\n        FORMAT(HD.Created_Date, 'ddMMyyyy') AS DateString,\r\n        ROW_NUMBER() OVER (PARTITION BY DD.ShopCode, SD.ShiftName, FORMAT(HD.Created_Date, 'ddMMyyyy') \r\n                           ORDER BY HD.Created_Date) AS SequenceNo\r\n    FROM TB_R_HENKATEN_DETAILS HD\r\n    JOIN DivisionDetails DD\r\n        ON HD.PK_ID_DIVISION = DD.DivisionID\r\n    JOIN ShiftDetails SD\r\n        ON HD.PK_ID_SHIFT = SD.ShiftID\r\n)\r\nUPDATE HD\r\nSET HENKATEN_REG_NO = CONCAT('IPCR-', ShopCode, '-', ShiftName, '-', DateString, '-', FORMAT(SequenceNo, '0000'))\r\nFROM TB_R_HENKATEN_DETAILS HD\r\nJOIN HenkatenDetails HH\r\n    ON HD.PK_ID = HH.PK_ID;\r\n";
        //                UpdationQuery = string.Format(UpdationQuery, sParamValues.ToArray());

        //                rc = dbc.ExecuteSql(ref errorMessage, UpdationQuery);
        //                if (rc < 0)
        //                {
        //                    log.Error("Error: Henkaten No updation " + errorMessage);
        //                    op.returnValue = rc;
        //                    op.returnMessage = errorMessage;
        //                    return rc;
        //                }


        //            }

        //        }
        //        else
        //        {
        //            File.Delete(oTempFilePath);
        //            log.Error("Error: " + errorMessage);
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }

        //         if(ip.henkatenDetails.SELECTED_CRITERIA == 2)
        //         {
        //            SUFFIX_CD = tB_R_VEHICLE.PK_ID > 0 ? tB_R_VEHICLE.SUFFIX_CD : tB_R_SUBASSEMBLY.SUFFIX_CD;
        //            COLOR_CD = tB_R_VEHICLE.PK_ID > 0 ? tB_R_VEHICLE.COLOR_CD : tB_R_SUBASSEMBLY.COLOR_CD;
        //            MANUAL_CD = tB_R_VEHICLE.PK_ID > 0 ? tB_R_VEHICLE.MANUAL_CD : tB_R_SUBASSEMBLY.MANUAL_CD;

        //            whereCondition = " WHERE VEHICLE_SUFFIX_CODE = '" + SUFFIX_CD + "' AND IS_ACTIVE = 1";
        //            tB_M_SUFFIX_MASTER = new TB_M_SUFFIX_MASTER();
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_SUFFIX_MASTER);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = -2;
        //                return rc;
        //            }

        //            whereCondition = " WHERE VEHICLE_COLOR_CODE = '" + COLOR_CD + "' AND PK_ID_SUFFIX = "+ tB_M_SUFFIX_MASTER.PK_ID  +"AND IS_ACTIVE = 1";
        //            tB_M_MODEL_COLOR = new TB_M_MODEL_COLOR();
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MODEL_COLOR);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = -2;
        //                return rc;
        //            }

        //            whereCondition = " WHERE VEHICLE_MANUAL_CODE = '" + MANUAL_CD + "' AND PK_ID_SUFFIX = " + tB_M_SUFFIX_MASTER.PK_ID + "AND IS_ACTIVE = 1";
        //            tB_M_MANUAL_SFX_MAP = new TB_M_MANUAL_SFX_MAP();
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_MANUAL_SFX_MAP);
                    

        //            SqlInsertQueryTemplate = @"DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
        //                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
        //                                DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
        //                                DECLARE @PK_ID_SUFFIX NUMERIC(18,0)
        //                                DECLARE @PK_ID_COLOR NUMERIC(18,0)
        //                                DECLARE @PK_ID_MANUAL NUMERIC(18,0)
        //                                DECLARE @PK_ID_SUBASSY NUMERIC(18,0)
        //                                DECLARE @CREATED_BY VARCHAR(400)
    
        //                                SET @PK_ID_HENKATEN = {0}
        //                                SET @PK_ID_PROCESS = {1}
        //                                SET @PK_ID_VEHICLE = {2}
        //                                SET @PK_ID_SUFFIX = {3}
        //                                SET @PK_ID_COLOR = {4}
        //                                SET @PK_ID_MANUAL = {5}
        //                                SET @PK_ID_SUBASSY = {6}
        //                                SET @CREATED_BY = '{7}'

        //                                INSERT INTO TB_R_HENKATEN_VEHICLE_MAP(
        //                                PK_ID_HENKATEN, PK_ID_PROCESS, PK_ID_VEHICLE, PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,PK_ID_SUBASSY,Created_By,Created_Date)
        //                                VALUES(@PK_ID_HENKATEN,@PK_ID_PROCESS,@PK_ID_VEHICLE,@PK_ID_SUFFIX,@PK_ID_COLOR,@PK_ID_MANUAL,@PK_ID_SUBASSY,@CREATED_BY,GETDATE())
        //                               ";
        //            sParamValues = new List<String>();
        //            sParamValues.Add(PK_ID_HENKATEN.ToString());
        //            sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
        //            sParamValues.Add(tB_R_VEHICLE.PK_ID == 0 ? "NULL" : tB_R_VEHICLE.PK_ID.ToString());
        //            sParamValues.Add(tB_M_SUFFIX_MASTER.PK_ID.ToString());
        //            sParamValues.Add(tB_M_MODEL_COLOR.PK_ID.ToString());
        //            sParamValues.Add(tB_M_MANUAL_SFX_MAP.PK_ID.ToString());
        //            sParamValues.Add(tB_R_SUBASSEMBLY.PK_ID == 0 ? "NULL" : tB_R_SUBASSEMBLY.PK_ID.ToString());
        //            sParamValues.Add(ip.userId);
        //            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
        //            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = -2;
        //                return rc;
        //            }


        //         }
        //         else
        //         {

        //         }
        //        if (!ip.henkatenDetails.IsPredefinedHenkaten)
        //        {
        //            SqlInsertQueryTemplate = @"
        //                                DECLARE @PK_ID_DIVISION NUMERIC(18,0)
        //                                DECLARE @PK_ID_HENKATEN_CATEGORY NUMERIC(18,0)
        //                                DECLARE @PK_ID_HENKATEN_CONDITION NUMERIC(18,0)
        //                                DECLARE @HENKATEN_ACTION VARCHAR(50)
        //                                DECLARE @HENKATEN_DESCRIPTION VARCHAR(400)
        //                                DECLARE @IS_ACTIVE BIT
        //                                DECLARE @PK_ID_PLANT NUMERIC(18,0)
        //                                DECLARE @PHOTO_PATH VARCHAR(250)
        //                                DECLARE @CREATED_BY VARCHAR(400)
        //                                DECLARE @DEFINED_HENKATEN_NAME VARCHAR(400) 
    
        //                                SET @PK_ID_HENKATEN_CATEGORY = {0}
        //                                SET @PK_ID_HENKATEN_CONDITION = {1}
        //                                SET @HENKATEN_ACTION = '{2}'
        //                                SET @HENKATEN_DESCRIPTION = '{3}'
        //                                SET @IS_ACTIVE = {4}
        //                                SET @PK_ID_PLANT = {5}
        //                                SET @PHOTO_PATH = '{6}'
        //                                SET @CREATED_BY = '{7}'
        //                                SET @PK_ID_DIVISION = {8}
        //                                SET @DEFINED_HENKATHEN_NAME = '{9}' 

        //                                INSERT INTO TB_M_DEFINED_HENKATHEN(
        //                                PK_ID_HENKATEN_CATEGORY, PK_ID_HENKATEN_CONDITION, HENKATEN_ACTION, HENKATEN_DESCRIPTION,IS_ACTIVE,PK_ID_PLANT,PHOTO_PATH,CREATED_BY,CREATED_DATE, PK_ID_DIVISION, DEFINED_HENKATHEN_NAME)
        //                                VALUES(@PK_ID_HENKATEN_CATEGORY,@PK_ID_HENKATEN_CONDITION,@HENKATEN_ACTION,@HENKATEN_DESCRIPTION,@IS_ACTIVE,@PK_ID_PLANT,@PHOTO_PATH,@CREATED_BY,GETDATE(), @PK_ID_DIVISION, @DEFINED_HENKATEN_NAME)
        //                               ";
        //            sParamValues = new List<String>();
        //            sParamValues.Add(ip.henkatenDetails.PK_ID_CATEGORY.ToString());
        //            sParamValues.Add(ip.henkatenDetails.PK_ID_CONDITION.ToString());
        //            sParamValues.Add(ip.henkatenDetails.HENKATEN_ACTION.ToString());
        //            sParamValues.Add(ip.henkatenDetails.HENKATEN_DESCRIPTION.ToString());
        //            sParamValues.Add("1");
        //            sParamValues.Add(tbmProcessDtls.PK_ID_PLANT.ToString());
        //            sParamValues.Add(PHOTO_PATH.ToString());
        //            sParamValues.Add(ip.userId);
        //            sParamValues.Add(tbmProcessDtls.PK_ID_DIVISION.ToString());
        //            sParamValues.Add(ip.henkatenDetails.HENKATEN_NAME);
        //            SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
        //            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dataTable);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = -2;
        //                return rc;
        //            }

        //        }
               
        //        if(ip.henkatenDetails.HENKATEN_ACTION.ToUpper() == "NOT MANAGED")
        //        {
        //            if (tbmProcessDtls.PROCESS_CATEGORY == "Inspection Process")
        //            {
        //                if (ip.isSubAssy)
        //                {
        //                    SqlQuery = "Select COUNT(*) as SCANNED_COUNT from TB_R_VEH_PR_SCAN_HIST where ACTION_INITIATED = 1 and PK_ID_SUBASSEMBLY =" + tB_R_SUBASSEMBLY.PK_ID;
        //                }
        //                else
        //                {
        //                    SqlQuery = "Select COUNT(*) as SCANNED_COUNT from TB_R_VEH_PR_SCAN_HIST where ACTION_INITIATED = 1 and PK_ID_VEHICLE =" + tB_R_VEHICLE.PK_ID;
        //                }
        //                DataTable dt = new DataTable();
        //                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dt);
        //                if (rc < 0)
        //                {
        //                    op.returnMessage = errorMessage;
        //                    op.returnValue = -2;
        //                    return rc;
        //                }
        //                else
        //                {
        //                    List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
        //                    if (ip.isSubAssy)
        //                    {
        //                        whereCondition = " WHERE PK_ID_SUBASSEMBLY = " + tB_R_SUBASSEMBLY.PK_ID + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0";
        //                    }
        //                    else
        //                    {
        //                        whereCondition = " WHERE PK_ID_VEHICLE = " + tB_R_VEHICLE.PK_ID + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tbmProcessDtls.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0";
        //                    }

        //                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
        //                    if (rc < 0)
        //                    {
        //                        op.returnMessage = errorMessage;
        //                        op.returnValue = rc;
        //                        return rc;
        //                    }
        //                    if (dt != null && dt.Rows.Count > 0)
        //                    {
        //                        int scannedCount = Convert.ToInt32(dt.Rows[0]["SCANNED_COUNT"].ToString());
        //                        if (scannedCount > 0)
        //                        {
        //                            sParamValues = new List<String>();

        //                            SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
        //                                                   DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18,0)
        //                                                    DECLARE @PK_ID_PROCESS NUMERIC(18,0)  
								//		                    DECLARE @USER_DEPT VARCHAR(100)
        //                                                    DECLARE @USER_ID VARCHAR(50)
        //                                                    DECLARE @PROCESS_CODE VARCHAR(50)
        //                                                    DECLARE @ENTRY_COUNT NUMERIC(18,0)
								//		                    DECLARE @SL_NO NUMERIC(18,0)
        //                                                    DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                                            

        //                                                    SET @PK_ID_VEHICLE = {0}
        //                                                    SET @PK_ID_SUBASSEMBLY = {1}
        //                                                    SET @PK_ID_PROCESS = {2}
        //                                                    SET @USER_ID = '{3}'
        //                                                    SET @PROCESS_CODE = '{4}'
        //                                                    SET @ENTRY_COUNT = {5}
        //                                                    SET @PK_ID_DIVISION = {6}
                                                            

								//		                    SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
								//		                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
								//		                    JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS
										
        //                                                    IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE (@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
        //    OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
        //                                                    (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0)
        //                                                        BEGIN
        //                                                            UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE (@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
        //    OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
        //                                                        (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0
        //                                                    END

        //                                                    INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_SUBASSEMBLY,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,
        //                                                    IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,INSPECTION_DEPT,PK_ID_DIVISION
        //                                                    )
        //                                                    VALUES(@PK_ID_VEHICLE,@PK_ID_SUBASSEMBLY,@PK_ID_PROCESS,5,1,@PROCESS_CODE,0,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@USER_DEPT,@PK_ID_DIVISION)

								//		                    IF @PK_ID_VEHICLE IS NOT NULL
        //                                                    BEGIN
        //                                                        SELECT 
        //                                                            DEFECT.PK_ID,
        //                                                            VEH.VIN AS VIN
        //                                                        FROM 
        //                                                            TB_R_VEH_DEFECT_H DEFECT
        //                                                        JOIN 
        //                                                            TB_R_VEHICLE VEH ON DEFECT.PK_ID_VEHICLE = VEH.PK_ID
        //                                                        WHERE 
        //                                                            DEFECT.PK_ID_VEHICLE = @PK_ID_VEHICLE
        //                                                    END
        //                                                    ELSE IF @PK_ID_SUBASSEMBLY IS NOT NULL
        //                                                    BEGIN
        //                                                        SELECT 
        //                                                            DEFECT.PK_ID,
        //                                                            SUB.SUB_ASSEMBLY_PART_NUMBER  AS VIN
        //                                                        FROM 
        //                                                            TB_R_VEH_DEFECT_H DEFECT
        //                                                        JOIN 
        //                                                            TB_R_SUBASSEMBLY SUB ON DEFECT.PK_ID_SUBASSEMBLY = SUB.PK_ID
        //                                                        WHERE 
        //                                                            DEFECT.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
        //                                                    END";
        //                            if (tmpDefectH == null || tmpDefectH.Count() == 0)
        //                            {
        //                                sParamValues = new List<string>();
        //                                SqlQuery = string.Empty;
        //                                if (ip.isSubAssy)
        //                                {
        //                                    sParamValues.Add(tB_R_SUBASSEMBLY.PK_ID_VEHICLE == 0 ? "NULL" : tB_R_SUBASSEMBLY.PK_ID_VEHICLE.ToString());
        //                                    sParamValues.Add(tB_R_SUBASSEMBLY.PK_ID.ToString() ?? "NULL");
        //                                }
        //                                else
        //                                {
        //                                    sParamValues.Add(tB_R_VEHICLE.PK_ID.ToString());
        //                                    sParamValues.Add("NULL");
        //                                }

        //                                sParamValues.Add(tbmProcessDtls.PK_ID.ToString());
        //                                sParamValues.Add(ip.userId.ToString());
        //                                sParamValues.Add(tbmProcessDtls.PROCESS_CODE);
        //                                sParamValues.Add("1");
        //                                sParamValues.Add(ip.user_division_id.ToString());
        //                                SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

        //                                QuerLists.Add(SqlQuery);

        //                            }


        //                        }
        //                    }
        //                }
        //            }
        //        }
                

        //        return 1;

        //    }
        //    else
        //    {
        //        return -2;
        //    }

            
        //}
      

        #region Spliting
        //    public int PostVehicleTransactionDetailsNew(ref PostVehicleTransactionDetailsIP ip, ref PostVehicleTransactionDetailsOP op)
        //    {
        //        string SqlQuery = string.Empty;
        //        DataTable tmpdtTable = new DataTable();
        //        string pendingDefectsInOtherLineQry = string.Empty;
        //        string reEntryCountupdtInDefectStatusChngLine = string.Empty;
        //        List<string> sParams = new List<string>();
        //        List<string> QueryLists = new List<string>();
        //        TB_R_VEHICLE tbrVehDtls = new TB_R_VEHICLE();
        //        TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
        //        TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
        //        List<TB_M_LINE_MASTER> tbLineLists = new List<TB_M_LINE_MASTER>();
        //        List<TB_R_VEH_ENTRY_COUNT> EntryCountLists = new List<TB_R_VEH_ENTRY_COUNT>();
        //        VehicleTransactionSubMethodIP subIP = new VehicleTransactionSubMethodIP();
        //        try
        //        {
        //            #region Kaku validation
        //            whereCondition = " where VIN = '" + ip.vin + "'";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = rc;
        //                return rc;
        //            }
        //            if (tbrVehDtls == null || tbrVehDtls.PK_ID == 0)
        //            {
        //                TB_R0_VEHICLE tmpR0Vehicle = new TB_R0_VEHICLE();
        //                whereCondition = " where VIN = '" + ip.vin + "'";
        //                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
        //                if (rc < 0)
        //                {
        //                    op.returnMessage = errorMessage;
        //                    op.returnValue = rc;
        //                    return rc;
        //                }
        //                if (tmpR0Vehicle != null && tmpR0Vehicle.PK_ID > 0)
        //                {
        //                    op.returnMessage = "Vehicle KAKU completed. No Inspection possible.";
        //                    op.returnValue = -2;
        //                    return rc;
        //                }
        //            }

        //            #endregion

        //            #region Data Construction

        //            whereCondition = " WHERE PROCESS_CODE = '" + ip.processCode + "' AND IS_ACTIVE = 1";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
        //            if (rc < 0)
        //            {
        //                op.returnValue = -2;
        //                op.returnMessage = errorMessage;
        //                return rc;
        //            }
        //            if (tbmProcessDtls == null || tbmProcessDtls.PK_ID == 0)
        //            {
        //                op.returnMessage = "Invalid process code";
        //                op.returnValue = -1;
        //                return rc;
        //            }

        //            #endregion

        //            #region Validation Line Entry Open defects
        //            if (tbrVehDtls != null && tbrVehDtls.PK_ID > 0)
        //            {
        //                pendingDefectsInOtherLineQry = @"DECLARE @PK_ID_VEHICLE INT
        //                                                DECLARE @PK_ID_LINE INT

        //                                                SET @PK_ID_LINE = {0}
        //                                                SET @PK_ID_VEHICLE = {1}

        //                                                SELECT TOP 1 VDH.PK_ID FROM TB_R_VEH_DEFECT_H VDH WITH (NOLOCK)
        //                                                JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON VDH.PK_ID_PROCESS = PM.PK_ID 
        //                                                JOIN TB_M_LINE_MASTER LM WITH (NOLOCK) ON LM.PK_ID = PM.PK_ID_LINE
        //                                                WHERE PM.PK_ID_LINE NOT IN(@PK_ID_LINE) AND DECLARATION_TYPE IN(1,2,3,4,7) AND ISNULL(LM.DEFECT_VALIDATION,0) = 1 AND VDH.IS_CLOSED = 0 
        //                                                AND PK_ID_VEHICLE = @PK_ID_VEHICLE";

        //                sParams = new List<string>();
        //                sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
        //                sParams.Add(tbrVehDtls.PK_ID.ToString());

        //                tmpdtTable = new DataTable();
        //                pendingDefectsInOtherLineQry = string.Format(pendingDefectsInOtherLineQry, sParams.ToArray());
        //                rc = dbc.ExecuteSql(ref errorMessage, pendingDefectsInOtherLineQry, ref tmpdtTable);

        //                log.Info("pendingDefectsInOtherLineQry: " + pendingDefectsInOtherLineQry);
        //                log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

        //                if (rc < 0)
        //                {
        //                    op.returnValue = -2;
        //                    op.returnMessage = errorMessage;
        //                    return rc;
        //                }
        //                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
        //                {
        //                    op.pendingDefectsInOtherLine = true;
        //                    //op.returnValue = -2;
        //                    //op.returnMessage = "The vehicle cannot be proceded in the line since some defects are open in other lines.";
        //                    //return rc;
        //                }
        //            }
        //            #endregion

        //            #region New Vehicle Insertion

        //            if (tbrVehDtls != null && tbrVehDtls.PK_ID == 0)
        //            {
        //                string SqlQueryVehInsertTemplate = @"
        //                                             DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
        //            DECLARE @USER_ID VARCHAR(15)
        //            DECLARE @BODY_NO VARCHAR(10)
        //            DECLARE @COLOR_CODE VARCHAR(50)
        //            DECLARE @SUFFIX_CODE VARCHAR(50)
        //            DECLARE @PAINT VARCHAR(50)
        //            DECLARE @ADM VARCHAR(50)
        //            DECLARE @TOE VARCHAR(50)
        //            DECLARE @S_T VARCHAR(50)
        //            DECLARE @DRUM VARCHAR(50)
        //            DECLARE @BRAKE VARCHAR(50)
        //            DECLARE @VEHICLE_ID VARCHAR(50)
        //            DECLARE @OPT1 VARCHAR(50)
        //            DECLARE @OPT2 VARCHAR(50)
        //            DECLARE @VIN VARCHAR(50)

        //            SET @USER_ID = 'VDEM'
        //            SET @BODY_NO = '{1}'
        //            SET @COLOR_CODE = '{2}'
        //            SET @SUFFIX_CODE = '{3}'
        //            SET @PAINT = '{4}'
        //            SET @ADM = '{5}'
        //            SET @TOE = '{6}'
        //            SET @S_T = '{7}'
        //            SET @DRUM = '{8}'
        //            SET @BRAKE = '{9}'
        //            SET @VEHICLE_ID = '{10}'
        //            SET @OPT1 = '{11}'
        //            SET @OPT2 = '{12}'
        //            SET @VIN = '{13}'

        //IF NOT EXISTS(SELECT 1 FROM TB_R_VEHICLE WHERE VIN = '{13}')
        //BEGIN
        //                                          INSERT INTO TB_R_VEHICLE(
        //            SUFFIX_CD,COLOR_CD,BODY_NO,VEHICLE_ID,VIN,CREATED_BY,CREATED_DATE,PAINT,ADM,TOE,S_T,DRUM,BRAKE,OPT1,OPT2,
        //            MODEL_CD,EXP_OR_DOM,B_O_ETD,FUEL_TYPE,URN,KAKU_STATUS,DOK_STATUS
        //            ) 
        //            VALUES(@SUFFIX_CODE,@COLOR_CODE,@BODY_NO,@VEHICLE_ID,@VIN,@USER_ID,GETDATE(),@PAINT,@ADM,@TOE,@S_T,@DRUM,@BRAKE,@OPT1,@OPT2,
        //            '','',0,'','',0,0)
        //END";

        //                sParams = new List<string>();
        //                tmpdtTable = new DataTable();
        //                sParams.Add(ip.userId);
        //                sParams.Add(ip.bodyNo);
        //                sParams.Add(ip.colorCode);
        //                sParams.Add(ip.suffixCode);
        //                sParams.Add(ip.paint);
        //                sParams.Add(ip.ADM);
        //                sParams.Add(ip.toe);
        //                sParams.Add(ip.s_t);
        //                sParams.Add(ip.drum);
        //                sParams.Add(ip.brake);
        //                sParams.Add(ip.vehicleId);
        //                sParams.Add(ip.opt1);
        //                sParams.Add(ip.opt2);
        //                sParams.Add(ip.vin);

        //                SqlQuery = string.Format(SqlQueryVehInsertTemplate, sParams.ToArray());
        //                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);

        //                tbrVehDtls = new TB_R_VEHICLE();
        //                whereCondition = " WHERE VIN = '" + ip.vin + "'";
        //                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
        //                if (rc < 0)
        //                {
        //                    op.returnValue = -2;
        //                    op.returnMessage = errorMessage;
        //                    return rc;
        //                }
        //            }

        //            #endregion

        //            #region fetching Entry Count

        //            whereCondition = "  WHERE PK_ID_VEHICLE = " + tbrVehDtls.PK_ID;
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref EntryCountLists);
        //            if (rc < 0)
        //            {
        //                op.returnMessage = errorMessage;
        //                op.returnValue = rc;
        //                return rc;
        //            }

        //            var currentLineCount = EntryCountLists.Where(x => x.PK_ID_LINE == tbmProcessDtls.PK_ID_LINE).ToList();
        //            if (currentLineCount != null && currentLineCount.Count > 0)
        //            {
        //                tmpEntryCount = currentLineCount[0];
        //            }
        //            else
        //            {
        //                string reEntryQuery = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,0)";
        //                sParams = new List<string>();
        //                sParams.Add(tbrVehDtls.PK_ID.ToString());
        //                sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
        //                string sqlQuery = string.Format(reEntryQuery, sParams.ToArray());
        //                rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);

        //                TB_R_VEH_ENTRY_COUNT oTempEntryCount = new TB_R_VEH_ENTRY_COUNT();
        //                oTempEntryCount.PK_ID_LINE = tbmProcessDtls.PK_ID_LINE;
        //                oTempEntryCount.PK_ID_VEHICLE = tbrVehDtls.PK_ID;
        //                EntryCountLists.Add(oTempEntryCount);
        //            }

        //            #endregion

        //            #region Scan History Entry

        //            string sqlScanHistoryTemplate = @"
        //                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
        //                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
        //                                        DECLARE @PK_ID_LINE NUMERIC(18,0)
        //                                        DECLARE @ENTRY_COUNT NUMERIC(18,0)
        //							DECLARE @IS_RENTRY_CONFIRMED VARCHAR(20)
        //							DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
        //							DECLARE @ACTION_INITIATED NUMERIC(20,0)
        //							DECLARE @LINE_CODE VARCHAR(20)
        //							DECLARE @USER_ID VARCHAR(15)

        //							SET @USER_ID = '{0}'
        //							SET @PK_ID_PROCESS = {1}
        //							SET @IS_RENTRY_CONFIRMED = '{2}'
        //							set @ACTION_INITIATED = {3}
        //							SET @PK_ID_VEHICLE = {4}
        //							SET @ENTRY_COUNT = {5}
        //                                        SET @PK_ID_LINE = {6}
        //                                        SET @LINE_CODE = '{7}'

        //                                        IF(@ENTRY_COUNT = 0)
        //                                        BEGIN
        //                                         INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE)
        //                                         VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE)

        //        --                                    UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
        //								--LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
        //								--WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE AND ISNULL(IS_MANDATORY,0) = 1

        //								SET @SCAN_HISTORY_ID = @@IDENTITY
        //								SELECT 0 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //                                        END
        //                                        ELSE IF @IS_RENTRY_CONFIRMED = 'TRUE'
        //                                        BEGIN
        //                                         INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE)
        //                                         VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE)

        //        --                                    UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
        //								--LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
        //								--WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE AND ISNULL(IS_MANDATORY,0) = 1

        //								SET @SCAN_HISTORY_ID = @@IDENTITY
        //                                            SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //                                        END
        //                                        ELSE
        //                                        BEGIN
        //								IF @ACTION_INITIATED = 2
        //								BEGIN
        //									INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE,PK_ID_LINE)
        //									VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE,@PK_ID_LINE)

        //									SET @SCAN_HISTORY_ID = @@IDENTITY
        //								END
        //                                         SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //                                        END";

        //            sParams = new List<string>();
        //            tmpdtTable = new DataTable();
        //            sParams.Add(ip.userId);
        //            sParams.Add(tbmProcessDtls.PK_ID.ToString());
        //            sParams.Add(ip.isReEntryConfirmed.ToString());
        //            sParams.Add(ip.actionInitiated.ToString());
        //            sParams.Add(tbrVehDtls.PK_ID.ToString());
        //            sParams.Add(tmpEntryCount.ENTRY_COUNT == null ? "0" : tmpEntryCount.ENTRY_COUNT.ToString());
        //            sParams.Add(tbmProcessDtls.PK_ID_LINE.ToString());
        //            sParams.Add(ip.lineCode);

        //            SqlQuery = string.Format(sqlScanHistoryTemplate, sParams.ToArray());

        //            log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

        //            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);

        //            log.Info("Query: " + SqlQuery);
        //            log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

        //            if (rc < 0)
        //            {
        //                log.Error("Error: " + errorMessage);
        //                op.returnValue = rc;
        //                op.returnMessage = errorMessage;
        //                return rc;
        //            }

        //            #endregion



        //            #region OldRegion
        //            //     string SqlQueryTemplate = @"
        //            //                                   DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
        //            //                                 DECLARE @PK_ID_PROCESS NUMERIC(18,0)
        //            //                                 DECLARE @PK_ID_LINE NUMERIC(18,0)
        //            //                                 DECLARE @ENTRY_COUNT NUMERIC(18,0)

        //            //DECLARE @USER_ID VARCHAR(15)
        //            //DECLARE @PROCESS_CODE VARCHAR(50)

        //            //DECLARE @BODY_NO VARCHAR(10)
        //            //DECLARE @COLOR_CODE VARCHAR(50)
        //            //DECLARE @SUFFIX_CODE VARCHAR(50)
        //            //DECLARE @PAINT VARCHAR(50)
        //            //DECLARE @ADM VARCHAR(50)
        //            //DECLARE @TOE VARCHAR(50)
        //            //DECLARE @S_T VARCHAR(50)
        //            //DECLARE @DRUM VARCHAR(50)
        //            //DECLARE @BRAKE VARCHAR(50)
        //            //DECLARE @VEHICLE_ID VARCHAR(50)
        //            //DECLARE @OPT1 VARCHAR(50)
        //            //DECLARE @OPT2 VARCHAR(50)
        //            //DECLARE @VIN VARCHAR(50)

        //            //DECLARE @IS_RENTRY_CONFIRMED VARCHAR(20)
        //            //DECLARE @SCAN_HISTORY_ID NUMERIC(20,0)
        //            //DECLARE @ACTION_INITIATED NUMERIC(20,0)
        //            //DECLARE @LINE_CODE VARCHAR(20)

        //            //SET @USER_ID = '{0}'
        //            //SET @PROCESS_CODE = '{1}'
        //            //SET @BODY_NO = '{2}'
        //            //SET @COLOR_CODE = '{3}'
        //            //SET @SUFFIX_CODE = '{4}'
        //            //SET @PAINT = '{5}'
        //            //SET @ADM = '{6}'
        //            //SET @TOE = '{7}'
        //            //SET @S_T = '{8}'
        //            //SET @DRUM = '{9}'
        //            //SET @BRAKE = '{10}'
        //            //SET @VEHICLE_ID = '{11}'
        //            //SET @OPT1 = '{12}'
        //            //SET @OPT2 = '{13}'
        //            //SET @VIN = '{14}'
        //            //SET @IS_RENTRY_CONFIRMED = '{15}'
        //            //set @ACTION_INITIATED = {16}
        //            //SET @LINE_CODE = '{17}'

        //            //                                 IF NOT EXISTS(SELECT 1 FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VIN)
        //            //                                 BEGIN
        //            //                                  INSERT INTO TB_R_VEHICLE(
        //            //	SUFFIX_CD,COLOR_CD,BODY_NO,VEHICLE_ID,VIN,CREATED_BY,CREATED_DATE,PAINT,ADM,TOE,S_T,DRUM,BRAKE,OPT1,OPT2,
        //            //	MODEL_CD,EXP_OR_DOM,B_O_ETD,FUEL_TYPE,URN,KAKU_STATUS,DOK_STATUS
        //            //	) 
        //            //	VALUES(@SUFFIX_CODE,@COLOR_CODE,@BODY_NO,@VEHICLE_ID,@VIN,@USER_ID,GETDATE(),@PAINT,@ADM,@TOE,@S_T,@DRUM,@BRAKE,@OPT1,@OPT2,
        //            //	'','',0,'','',0,0)
        //            //                                 END

        //            //                                 SELECT @PK_ID_VEHICLE = PK_ID FROM TB_R_VEHICLE WITH (NOLOCK) WHERE VIN = @VIN
        //            //                                 SELECT @PK_ID_PROCESS = PK_ID,@PK_ID_LINE = PK_ID_LINE FROM TB_M_PROCESS_MASTER WITH (NOLOCK) WHERE PROCESS_CODE = @PROCESS_CODE AND IS_ACTIVE = 1
        //            //                                 SELECT @ENTRY_COUNT = ENTRY_COUNT FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

        //            //                                 IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE)
        //            //                                 BEGIN

        //            //                                  INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES(@PK_ID_VEHICLE,@PK_ID_LINE,0,1)

        //            //                                  INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE)
        //            //                                  VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,1,@LINE_CODE)

        //            //	SET @SCAN_HISTORY_ID = @@IDENTITY
        //            //	SELECT 0 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //            //                                 END
        //            //                                 ELSE IF(@ENTRY_COUNT = 0)
        //            //                                 BEGIN
        //            //                                  INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE)
        //            //                                  VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE)

        //            //                                     UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

        //            //	SET @SCAN_HISTORY_ID = @@IDENTITY
        //            //	SELECT 0 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //            //                                 END
        //            //                                 ELSE IF @IS_RENTRY_CONFIRMED = 'TRUE'
        //            //                                 BEGIN
        //            //                                  INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE)
        //            //                                  VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE)

        //            //                                     UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @PK_ID_LINE

        //            //	SET @SCAN_HISTORY_ID = @@IDENTITY
        //            //                                     SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //            //                                 END
        //            //                                 ELSE
        //            //                                 BEGIN
        //            //	IF @ACTION_INITIATED = 2
        //            //	BEGIN
        //            //		INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,LINE_CODE)
        //            //		VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,GETDATE(),@USER_ID,@ENTRY_COUNT + 1,@LINE_CODE)

        //            //		SET @SCAN_HISTORY_ID = @@IDENTITY
        //            //	END
        //            //                                  SELECT @ENTRY_COUNT + 1 VEHICLE_ENTRY_COUNT,@SCAN_HISTORY_ID SCAN_HISTORY_ID
        //            //                                 END";
        //            //     //if it is new vehicle then entry is made to TB_R_VEHICLE,TB_R_VEH_PR_SCAN_HIST,TB_R_VEH_ENTRY_COUNT tables with vehicle entry count + 1 and returns vehicle entry count as 0
        //            //     //if vehicle entry count is 0 then entry is made only to TB_R_VEH_PR_SCAN_HIST with vehicle entry count + 1 and returns vehicle entry count as 0
        //            //     //if isReEntryConfirmed in input is true then entry is made to TB_R_VEH_PR_SCAN_HIST table 
        //            //     //else if isReEntryConfirmed in input is false then vehicle entry count + 1 is sent as reInspection count.

        //            //     sParams = new List<string>();
        //            //     tmpdtTable = new DataTable();
        //            //     sParams.Add(ip.userId);
        //            //     sParams.Add(ip.processCode);
        //            //     sParams.Add(ip.bodyNo);
        //            //     sParams.Add(ip.colorCode);
        //            //     sParams.Add(ip.suffixCode);
        //            //     sParams.Add(ip.paint);
        //            //     sParams.Add(ip.ADM);
        //            //     sParams.Add(ip.toe);
        //            //     sParams.Add(ip.s_t);
        //            //     sParams.Add(ip.drum);
        //            //     sParams.Add(ip.brake);
        //            //     sParams.Add(ip.vehicleId);
        //            //     sParams.Add(ip.opt1);
        //            //     sParams.Add(ip.opt2);
        //            //     sParams.Add(ip.vin);
        //            //     sParams.Add(ip.isReEntryConfirmed.ToString());
        //            //     sParams.Add(ip.actionInitiated.ToString());
        //            //     sParams.Add(ip.lineCode);

        //            //     SqlQuery = string.Format(SqlQueryTemplate, sParams.ToArray());

        //            //     log.Info("Start : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

        //            //     rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpdtTable);

        //            //     log.Info("Query: " + SqlQuery);
        //            //     log.Info("End : PostVehicleTransactionDetails() Execute query  UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

        //            //     if (rc < 0)
        //            //     {
        //            //         log.Error("Error: " + errorMessage);
        //            //         op.returnValue = rc;
        //            //         op.returnMessage = errorMessage;
        //            //         return rc;
        //            //     }

        //            #endregion



        //            TB_M_LINE_MASTER tbLineDtl = new TB_M_LINE_MASTER();
        //            whereCondition = " WHERE PK_ID = " + tbmProcessDtls.PK_ID_LINE;
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineDtl);
        //            if (rc < 0)
        //            {
        //                op.returnValue = -2;
        //                op.returnMessage = errorMessage;
        //                return rc;
        //            }

        //            if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
        //            {
        //                //if ip.actionInitiated = 2 means vehicle scan done from addDefect page so scan historyId is sent

        //                int vehicleEntryCount = 0;
        //                int scanHistoryId = 0;
        //                int.TryParse(tmpdtTable.Rows[0]["VEHICLE_ENTRY_COUNT"].ToString(), out vehicleEntryCount);
        //                int.TryParse(tmpdtTable.Rows[0]["SCAN_HISTORY_ID"].ToString(), out scanHistoryId);

        //                if (tbLineDtl.IS_MANDATORY == false)
        //                {
        //                    vehicleEntryCount = 0;
        //                }
        //                op.vehicleEntryCount = vehicleEntryCount;
        //                op.scanHistoryId = scanHistoryId;
        //            }




        //            if (tbrVehDtls != null && tbrVehDtls.PK_ID == 0)
        //            {
        //                tbrVehDtls = new TB_R_VEHICLE();
        //                whereCondition = " WHERE VIN = '" + ip.vin + "'";
        //                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
        //                if (rc < 0)
        //                {
        //                    op.returnValue = -2;
        //                    op.returnMessage = errorMessage;
        //                    return rc;
        //                }
        //            }
        //            op.vehicleDetails = tbrVehDtls;

        //            subIP.EntryCountLists = EntryCountLists;
        //            subIP.tbmProcessDtls = tbmProcessDtls;
        //            subIP.tbrVehDtls = tbrVehDtls;
        //            subIP.tmpEntryCount = tmpEntryCount;
        //            subIP.isReEntryConfirmed = ip.isReEntryConfirmed;
        //            subIP.vehicleInfoCode = ip.vehicleInfoCode;
        //            subIP.lineCode = ip.lineCode;
        //            subIP.tbLineDtl = tbLineDtl;
        //            subIP.DefectStatusChangeTo = ip.DefectStatusChangeTo;
        //            CallPostVehicleTransaction(subIP);
        //        }
        //        catch (Exception Ex)
        //        {
        //            op.returnValue = -1;
        //            op.returnMessage = Ex.Message;
        //        }

        //        return 1;
        //    }

        //    public  async void CallPostVehicleTransaction(VehicleTransactionSubMethodIP subIP)
        //    {
        //        await PostVehicleTransaction(subIP);
        //    }

        //    public async Task PostVehicleTransaction(VehicleTransactionSubMethodIP ip)
        //    {
        //        List<string> sParams = new List<string>();
        //        List<TB_M_LINE_MASTER> tbLineLists = new List<TB_M_LINE_MASTER>();

        //        #region Entry Count Updation If Mandatory line

        //        if (ip.tmpEntryCount.ENTRY_COUNT == null || ip.tmpEntryCount.ENTRY_COUNT == 0 || ip.isReEntryConfirmed == true)
        //        {
        //            string entryCountQuery = @"UPDATE VEC SET IS_RE_ENTRY_CONFIRMED = 1 from TB_R_VEH_ENTRY_COUNT VEC
        //                                        LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = VEC.PK_ID_LINE
        //                                        WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1} AND ISNULL(IS_MANDATORY,0) = 1";

        //            List<string> sParamValues = new List<string>();
        //            sParamValues.Add(ip.tbrVehDtls.PK_ID.ToString());
        //            sParamValues.Add(ip.tbmProcessDtls.PK_ID_LINE.ToString());
        //            entryCountQuery = string.Format(entryCountQuery, sParamValues.ToArray());

        //            rc = dbc.ExecuteSql(ref errorMessage, entryCountQuery);
        //            if (rc < 0)
        //            {
        //                //op.returnValue = rc;
        //                //op.returnMessage = errorMessage;
        //                //return rc;
        //            }
        //        }
        //        #endregion

        //        #region UnderBody Process
        //        if (!string.IsNullOrEmpty(ip.vehicleInfoCode))
        //        {
        //            TB_M_UNDERBODY_PROCESS tmpUnderBodyProcesses = new TB_M_UNDERBODY_PROCESS();
        //            whereCondition = " where PROCESS_CODE = '" + ip.tbmProcessDtls.PROCESS_CODE + "'";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUnderBodyProcesses);
        //            if (rc < 0)
        //            {
        //                //op.returnMessage = errorMessage;
        //                //op.returnValue = rc;
        //                //return rc;
        //            }
        //            if (tmpUnderBodyProcesses != null && tmpUnderBodyProcesses.PK_ID != 0)
        //            {
        //                string UnderProcessQuery = string.Empty;

        //                if (tmpUnderBodyProcesses.IS_PREVIOUS_SCAN == true)
        //                {
        //                    TB_M_UNDERBODY_PROCESS_VEHICLES UnderBodyProcessesVehicle = new TB_M_UNDERBODY_PROCESS_VEHICLES();
        //                    whereCondition = " WHERE PROCESS_CODE = '" + ip.tbmProcessDtls.PROCESS_CODE + "' AND LINE_CODE = '" + ip.lineCode + "' AND NEXT_VEHICLE_INFO_CODE = '" + ip.vehicleInfoCode + "'";
        //                    rc = dbc.Select(ref errorMessage, whereCondition, ref UnderBodyProcessesVehicle);
        //                    if (rc < 0)
        //                    {
        //                        //op.returnMessage = errorMessage;
        //                        //op.returnValue = rc;
        //                        //return rc;
        //                    }
        //                    if (UnderBodyProcessesVehicle == null || UnderBodyProcessesVehicle.PK_ID == 0)
        //                    {
        //                        UnderProcessQuery = @"
        //                                IF NOT EXISTS(SELECT 1 FROM TB_M_UNDERBODY_PROCESS_VEHICLES WITH (NOLOCK) WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}')
        //                                BEGIN
        //                                    INSERT INTO TB_M_UNDERBODY_PROCESS_VEHICLES(PROCESS_CODE,LINE_CODE,NEXT_VEHICLE_INFO_CODE) VALUES('{0}','{1}','{2}')
        //                                END
        //                                ELSE
        //                                BEGIN
        //                                   UPDATE TB_M_UNDERBODY_PROCESS_VEHICLES SET VEHICLE_INFO_CODE = NEXT_VEHICLE_INFO_CODE,NEXT_VEHICLE_INFO_CODE = '{2}' WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}'
        //                                END";
        //                    }
        //                }
        //                else
        //                {
        //                    UnderProcessQuery = @"
        //                        IF NOT EXISTS(SELECT 1 FROM TB_M_UNDERBODY_PROCESS_VEHICLES WITH (NOLOCK) WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}')
        //                        BEGIN
        //                            INSERT INTO TB_M_UNDERBODY_PROCESS_VEHICLES(PROCESS_CODE,LINE_CODE,VEHICLE_INFO_CODE) VALUES('{0}','{1}','{2}')
        //                        END
        //                        ELSE
        //                        BEGIN
        //                           UPDATE TB_M_UNDERBODY_PROCESS_VEHICLES SET VEHICLE_INFO_CODE = '{2}' WHERE PROCESS_CODE = '{0}' AND LINE_CODE = '{1}'
        //                        END";
        //                }
        //                if (!string.IsNullOrEmpty(UnderProcessQuery))
        //                {
        //                    sParams = new List<string>();
        //                    sParams.Add(ip.tbmProcessDtls.PROCESS_CODE);
        //                    sParams.Add(ip.lineCode);
        //                    sParams.Add(ip.vehicleInfoCode);
        //                    string sqlQuery = string.Format(UnderProcessQuery, sParams.ToArray());
        //                    rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
        //                }
        //            }
        //        }
        //        #endregion

        //        if (ip.tbLineDtl.IS_MANDATORY == true)
        //        {
        //            tbLineLists = new List<TB_M_LINE_MASTER>();
        //            whereCondition = " WHERE ISNULL(IS_MANDATORY,0) = 0";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineLists);
        //            if (rc < 0)
        //            {
        //                //op.returnValue = -2;
        //                //op.returnMessage = errorMessage;
        //                //return -2;
        //            }

        //            #region Entry Count for Mandatory Lines
        //            //reEntryCountupdtInDefectStatusChngLine = @"
        //            //        IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1})
        //            //        BEGIN
        //            //            INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,1)
        //            //        END
        //            //        ELSE
        //            //        BEGIN
        //            //         UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1}
        //            //        END";

        //            string reEntryCountupdtInDefectStatusChngLine = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,1)";

        //            foreach (TB_M_LINE_MASTER lm in tbLineLists)
        //            {
        //                var LineEntryCount = ip.EntryCountLists.Where(x => x.PK_ID_LINE == lm.PK_ID).ToList();
        //                if (LineEntryCount == null || LineEntryCount.Count == 0)
        //                {
        //                    sParams = new List<string>();
        //                    sParams.Add(ip.tbrVehDtls.PK_ID.ToString());
        //                    sParams.Add(lm.PK_ID.ToString());
        //                    string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
        //                    rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);

        //                    TB_R_VEH_ENTRY_COUNT oTempEntryCount = new TB_R_VEH_ENTRY_COUNT();
        //                    oTempEntryCount.PK_ID_LINE = lm.PK_ID;
        //                    oTempEntryCount.PK_ID_VEHICLE = ip.tbrVehDtls.PK_ID;
        //                    ip.EntryCountLists.Add(oTempEntryCount);
        //                }
        //            }
        //            if (tbLineLists != null && tbLineLists.Count > 0)
        //            {
        //                reEntryCountupdtInDefectStatusChngLine = @"UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE in ({1})";
        //                string PkIdLines = string.Join(",", tbLineLists.Select(b => b.PK_ID).ToArray());

        //                sParams = new List<string>();
        //                sParams.Add(ip.tbrVehDtls.PK_ID.ToString());
        //                sParams.Add(PkIdLines);
        //                string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
        //                rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
        //            }

        //            #endregion

        //            tbLineLists = new List<TB_M_LINE_MASTER>();
        //            whereCondition = " WHERE IS_DEFECT_STATUS_CHANGED = 1";
        //            rc = dbc.Select(ref errorMessage, whereCondition, ref tbLineLists);
        //            if (rc < 0)
        //            {
        //                //op.returnValue = -2;
        //                //op.returnMessage = errorMessage;
        //                //return -2;
        //            }

        //            #region Change defect status

        //            if (ip.isReEntryConfirmed == true && ip.tbmProcessDtls != null && ip.tbmProcessDtls.PK_ID != 0 && ip.tbrVehDtls != null && ip.tbrVehDtls.PK_ID != 0)
        //            {
        //                List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
        //                whereCondition = " Where PK_ID_VEHICLE = '" + ip.tbrVehDtls.PK_ID + "' and DECLARATION_TYPE in (1,2,3,4,7)";
        //                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
        //                if (rc < 0)
        //                {
        //                    //op.returnMessage = errorMessage;
        //                    //op.returnValue = rc;
        //                    //return -2;
        //                }
        //                PutTransactionEntryStatusIP ipdc = new PutTransactionEntryStatusIP();
        //                PutTransactionEntryStatusOP opdc = new PutTransactionEntryStatusOP();
        //                ipdc.linePkId = ip.tbmProcessDtls.PK_ID_LINE.ToString();
        //                ipdc.vehDefects = tmpDefects;
        //                ipdc.VehPkId = ip.tbrVehDtls.PK_ID.ToString();
        //                ipdc.DefectStatusChangeTo = ip.DefectStatusChangeTo;
        //                PutTransactionEntryStatusBL BL = new PutTransactionEntryStatusBL(ref dbc);
        //                BL.PutTransactionEntryStatus(ref ipdc, ref opdc);
        //            }

        //            #endregion

        //            #region ReEntry Count updation for IS_DEFECT_STATUS_CHANGED = 1 lines
        //            if (ip.tbmProcessDtls != null && ip.tbmProcessDtls.PK_ID != 0 && ip.tbrVehDtls != null && ip.tbrVehDtls.PK_ID != 0)
        //            {
        //                var updateFlag = tbLineLists.Where(x => x.PK_ID == ip.tbmProcessDtls.PK_ID_LINE).ToList();
        //                if (updateFlag != null && updateFlag.Count == 0)
        //                {

        //                    //reEntryCountupdtInDefectStatusChngLine = @"
        //                    //    IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1})
        //                    //    BEGIN
        //                    //        INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,1)
        //                    //    END
        //                    //    ELSE
        //                    //    BEGIN
        //                    //     UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {1}
        //                    //    END";

        //                    reEntryCountupdtInDefectStatusChngLine = @"INSERT INTO TB_R_VEH_ENTRY_COUNT(PK_ID_VEHICLE,PK_ID_LINE,ENTRY_COUNT,IS_RE_ENTRY_CONFIRMED) VALUES({0},{1},0,1)";
        //                    foreach (TB_M_LINE_MASTER lm in tbLineLists)
        //                    {
        //                        var LineEntryCount = ip.EntryCountLists.Where(x => x.PK_ID_LINE == lm.PK_ID).ToList();
        //                        if (LineEntryCount == null || LineEntryCount.Count == 0)
        //                        {
        //                            sParams = new List<string>();
        //                            sParams.Add(ip.tbrVehDtls.PK_ID.ToString());
        //                            sParams.Add(lm.PK_ID.ToString());
        //                            string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
        //                            //QueryLists.Add(sqlQuery);
        //                            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
        //                        }
        //                    }
        //                    if (tbLineLists != null && tbLineLists.Count > 0)
        //                    {
        //                        reEntryCountupdtInDefectStatusChngLine = @"UPDATE TB_R_VEH_ENTRY_COUNT SET IS_RE_ENTRY_CONFIRMED = 1 WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE in ({1})";
        //                        string PkIdLines = string.Join(",", tbLineLists.Select(b => b.PK_ID).ToArray());

        //                        sParams = new List<string>();
        //                        sParams.Add(ip.tbrVehDtls.PK_ID.ToString());
        //                        sParams.Add(PkIdLines);
        //                        string sqlQuery = string.Format(reEntryCountupdtInDefectStatusChngLine, sParams.ToArray());
        //                        rc = dbc.ExecuteSql(ref errorMessage, sqlQuery);
        //                    }
        //                }
        //            }
        //            #endregion

        //            //return 1;
        //        }
        //    }

        #endregion
    }
}
