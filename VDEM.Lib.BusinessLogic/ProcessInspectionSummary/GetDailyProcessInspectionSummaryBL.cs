using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.ProcessInspectionSummary;

namespace VDEM.Lib.BusinessLogic.ProcessInspectionSummary
{
    public class GetDailyProcessInspectionSummaryBL : BusinessLogicBC
    {
        public GetDailyProcessInspectionSummaryBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch Process Inspection Summary on daily basis
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all process summary detais</returns>
        public int GetDailyProcessInspectionSummary(ref GetDailyProcessInspectionSummaryIP ip, ref GetDailyProcessInspectionSummaryOP op)
        {
            DataTable tmpInspectionDetails = new DataTable();
            string SqlQuery = string.Empty;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PROCESS_CODE = '" + ip.processCode + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if(tmpProcess == null || tmpProcess.Count == 0)
            {
                op.returnMessage = "Process code provided is invalid";
                op.returnValue = -1;
                return rc;
            }

           
            if (ip.isSubAssy==1)
            {
                SqlQuery = @"
                        DECLARE @USER_ID_IP VARCHAR(100)
                        DECLARE @PROCESS_CODE_IP VARCHAR(100)
                        DECLARE @YEAR_IP INT
                        DECLARE @MONTH_IP INT
                        DECLARE @DAY_IP INT
						DECLARE @SHIFT_ID INT

                        DECLARE @TOTAL_VEHICLE_INSPECTED INT
                        DECLARE @TOTAL_DEFECTS_IDENTIFIED INT
                        DECLARE @DEFECTS_ADDED INT
                        DECLARE @CHECKED_ITEMS INT
                        DECLARE @SPEC_ITEMS INT
                        DECLARE @DECLARATION_ADDED INT
                        DECLARE @PENDING_VEHICLES INT
                        DECLARE @RE_INSPECTION_VEHICLES INT
                        DECLARE @FRESH_VEHICLES INT

						DECLARE @FROM_DATE DATETIME
						DECLARE @TO_DATE DATETIME
						DECLARE @DATE VARCHAR(100)

                        SET @USER_ID_IP = '{0}'
                        SET @PROCESS_CODE_IP = '{1}'
                        SET @YEAR_IP = {2} 
                        SET @MONTH_IP = {3}
                        SET @DAY_IP = {4}
						SET @SHIFT_ID = {5}

						SET @DATE = GETDATE()

						EXEC GET_CURRENT_SHIFT_TIMING @FROM_DATE OUTPUT,@TO_DATE OUTPUT

                        SELECT VPSH.*,rs.PK_ID AS VEHICLE_PK_ID,RS.CREATED_DATE AS VEHICLE_CREATED_DATE INTO #TEMP_SCAN_TB FROM VW_R_SUBASSEMBLY RS WITH (NOLOCK)
						JOIN VW_R_VEH_PR_SCAN_HIST VPSH WITH (NOLOCK) ON VPSH.PK_ID_SUBASSEMBLY = RS.PK_ID
                        JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON PM.PK_ID = VPSH.PK_ID_PROCESS
                        WHERE VPSH.SCANNED_DATE >= @FROM_DATE AND VPSH.SCANNED_DATE <= @TO_DATE AND PM.PROCESS_CODE = '{1}'
						AND VPSH.SCANNED_BY = '{0}'  AND VPSH.PK_ID_SUBASSEMBLY iS NOT NULL AND VPSH.PK_ID_SUBASSEMBLY <> 0 

						SELECT @FRESH_VEHICLES = COUNT(DISTINCT VEHICLE_PK_ID) FROM #TEMP_SCAN_TB 
						WHERE VEHICLE_CREATED_DATE >= @FROM_DATE AND VEHICLE_CREATED_DATE <= @TO_DATE

                        SELECT @TOTAL_VEHICLE_INSPECTED = COUNT(DISTINCT PK_ID_SUBASSEMBLY) FROM #TEMP_SCAN_TB

                        SELECT @RE_INSPECTION_VEHICLES = COUNT(DISTINCT PK_ID_SUBASSEMBLY) FROM #TEMP_SCAN_TB WHERE VEHICLE_ENTRY > 1

						SELECT VPH.* INTO #TEMP_DEFECT_TB FROM VW_R_VEH_DEFECT_H VPH WITH (NOLOCK)
						JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON PM.PK_ID = VPH.PK_ID_PROCESS
						WHERE VPH.CREATED_DATE >= @FROM_DATE AND VPH.CREATED_DATE <= @TO_DATE AND PM.PROCESS_CODE = '{1}'
						AND VPH.CREATED_BY = '{0}'  

                        SELECT @PENDING_VEHICLES = COUNT(DISTINCT PK_ID_VEHICLE) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE IN(5,6)

                        SELECT @CHECKED_ITEMS = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 1

                        SELECT @SPEC_ITEMS = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 2

                        SELECT @DEFECTS_ADDED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 3

                        SELECT @DECLARATION_ADDED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 4

                        SELECT @TOTAL_DEFECTS_IDENTIFIED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE IN(1,2,3,4)

                        SELECT @PENDING_VEHICLES PENDING_VEHICLES,@TOTAL_VEHICLE_INSPECTED TOTAL_VEHICLE_INSPECTED,@RE_INSPECTION_VEHICLES RE_INSPECTION_VEHICLES,
                        @FRESH_VEHICLES FRESH_VEHICLES,@TOTAL_DEFECTS_IDENTIFIED TOTAL_DEFECTS_IDENTIFIED,@CHECKED_ITEMS CHECKED_ITEMS,
                        @DEFECTS_ADDED DEFECTS_ADDED,@DECLARATION_ADDED DECLARATION_ADDED,@SPEC_ITEMS SPEC_ITEMS";
                
                List<string> sParamValue = new List<string>();
                sParamValue.Add(ip.userId);
                sParamValue.Add(ip.processCode);
                sParamValue.Add(DateTime.Now.Year.ToString());
                sParamValue.Add(DateTime.Now.Month.ToString());
                sParamValue.Add(DateTime.Now.Day.ToString());
                sParamValue.Add(ip.shiftId.ToString());
                SqlQuery = string.Format(SqlQuery, sParamValue.ToArray());

                log.Info("Start GetDailyProcessInspectionSummary() select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpInspectionDetails);

                log.Info("Query: " + SqlQuery);
                log.Info("End GetDailyProcessInspectionSummary() select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpInspectionDetails.Rows != null && tmpInspectionDetails.Rows.Count > 0)
                {
                    int PendingVehicles = 0, TotalVehiclesInspected = 0, ReInspectionVehicles = 0, FreshVehicles = 0;
                    int TotalDefetcsIdentified = 0, CheckedItems = 0, DefectsAdded = 0, DeclarationAdded = 0, SpecItems = 0; ;
                    int.TryParse(tmpInspectionDetails.Rows[0]["PENDING_VEHICLES"].ToString(), out PendingVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["TOTAL_VEHICLE_INSPECTED"].ToString(), out TotalVehiclesInspected);
                    int.TryParse(tmpInspectionDetails.Rows[0]["RE_INSPECTION_VEHICLES"].ToString(), out ReInspectionVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["FRESH_VEHICLES"].ToString(), out FreshVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["TOTAL_DEFECTS_IDENTIFIED"].ToString(), out TotalDefetcsIdentified);
                    int.TryParse(tmpInspectionDetails.Rows[0]["CHECKED_ITEMS"].ToString(), out CheckedItems);
                    int.TryParse(tmpInspectionDetails.Rows[0]["DEFECTS_ADDED"].ToString(), out DefectsAdded);
                    int.TryParse(tmpInspectionDetails.Rows[0]["DECLARATION_ADDED"].ToString(), out DeclarationAdded);
                    int.TryParse(tmpInspectionDetails.Rows[0]["SPEC_ITEMS"].ToString(), out SpecItems);

                    op.pendingVehicles = PendingVehicles;
                    op.totalVehicleInspected = TotalVehiclesInspected;
                    op.reInspectionVehicles = ReInspectionVehicles;
                    op.freshVehicles = FreshVehicles;
                    op.totalDefectsIdentified = TotalDefetcsIdentified;
                    op.ItemsChecked = CheckedItems;
                    op.defectAdded = DefectsAdded;
                    op.declarationAdded = DeclarationAdded;
                    op.specItems = SpecItems;
                }
            }
            else
            {

                SqlQuery = @"
                        DECLARE @USER_ID_IP VARCHAR(100)
                        DECLARE @PROCESS_CODE_IP VARCHAR(100)
                        DECLARE @YEAR_IP INT
                        DECLARE @MONTH_IP INT
                        DECLARE @DAY_IP INT
						DECLARE @SHIFT_ID INT

                        DECLARE @TOTAL_VEHICLE_INSPECTED INT
                        DECLARE @TOTAL_DEFECTS_IDENTIFIED INT
                        DECLARE @DEFECTS_ADDED INT
                        DECLARE @CHECKED_ITEMS INT
                        DECLARE @SPEC_ITEMS INT
                        DECLARE @DECLARATION_ADDED INT
                        DECLARE @PENDING_VEHICLES INT
                        DECLARE @RE_INSPECTION_VEHICLES INT
                        DECLARE @FRESH_VEHICLES INT

						DECLARE @FROM_DATE DATETIME
						DECLARE @TO_DATE DATETIME
						DECLARE @DATE VARCHAR(100)

                        SET @USER_ID_IP = '{0}'
                        SET @PROCESS_CODE_IP = '{1}'
                        SET @YEAR_IP = {2} 
                        SET @MONTH_IP = {3}
                        SET @DAY_IP = {4}
						SET @SHIFT_ID = {5}

						SET @DATE = GETDATE()

						EXEC GET_CURRENT_SHIFT_TIMING @FROM_DATE OUTPUT,@TO_DATE OUTPUT

                        SELECT VPSH.*,rv.PK_ID AS VEHICLE_PK_ID,RV.CREATED_DATE AS VEHICLE_CREATED_DATE INTO #TEMP_SCAN_TB FROM VW_R_VEHICLE RV WITH (NOLOCK)
						JOIN VW_R_VEH_PR_SCAN_HIST VPSH WITH (NOLOCK) ON VPSH.PK_ID_VEHICLE = RV.PK_ID
                        JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON PM.PK_ID = VPSH.PK_ID_PROCESS
                        WHERE VPSH.SCANNED_DATE >= @FROM_DATE AND VPSH.SCANNED_DATE <= @TO_DATE AND PM.PROCESS_CODE = '{1}'
						AND VPSH.SCANNED_BY = '{0}'    AND VPSH.PK_ID_VEHICLE iS NOT NULL AND VPSH.PK_ID_VEHICLE <> 0 

						SELECT @FRESH_VEHICLES = COUNT(DISTINCT VEHICLE_PK_ID) FROM #TEMP_SCAN_TB 
						WHERE VEHICLE_CREATED_DATE >= @FROM_DATE AND VEHICLE_CREATED_DATE <= @TO_DATE

                        SELECT @TOTAL_VEHICLE_INSPECTED = COUNT(DISTINCT PK_ID_VEHICLE) FROM #TEMP_SCAN_TB

                        SELECT @RE_INSPECTION_VEHICLES = COUNT(DISTINCT PK_ID_VEHICLE) FROM #TEMP_SCAN_TB WHERE VEHICLE_ENTRY > 1

						SELECT VPH.* INTO #TEMP_DEFECT_TB FROM VW_R_VEH_DEFECT_H VPH WITH (NOLOCK)
						JOIN TB_M_PROCESS_MASTER PM WITH (NOLOCK) ON PM.PK_ID = VPH.PK_ID_PROCESS
						WHERE VPH.CREATED_DATE >= @FROM_DATE AND VPH.CREATED_DATE <= @TO_DATE AND PM.PROCESS_CODE = '{1}'
						AND VPH.CREATED_BY = '{0}'  

                        SELECT @PENDING_VEHICLES = COUNT(DISTINCT PK_ID_VEHICLE) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE IN(5,6) AND IS_CLOSED = 0

                        SELECT @CHECKED_ITEMS = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 1

                        SELECT @SPEC_ITEMS = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 2

                        SELECT @DEFECTS_ADDED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 3

                        SELECT @DECLARATION_ADDED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE = 4

                        SELECT @TOTAL_DEFECTS_IDENTIFIED = COUNT(*) FROM #TEMP_DEFECT_TB WHERE DECLARATION_TYPE IN(1,2,7,3,4)

                        SELECT @PENDING_VEHICLES PENDING_VEHICLES,@TOTAL_VEHICLE_INSPECTED TOTAL_VEHICLE_INSPECTED,@RE_INSPECTION_VEHICLES RE_INSPECTION_VEHICLES,
                        @FRESH_VEHICLES FRESH_VEHICLES,@TOTAL_DEFECTS_IDENTIFIED TOTAL_DEFECTS_IDENTIFIED,@CHECKED_ITEMS CHECKED_ITEMS,
                        @DEFECTS_ADDED DEFECTS_ADDED,@DECLARATION_ADDED DECLARATION_ADDED,@SPEC_ITEMS SPEC_ITEMS";

                List<string> sParamValues = new List<string>();
                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.processCode);
                sParamValues.Add(DateTime.Now.Year.ToString());
                sParamValues.Add(DateTime.Now.Month.ToString());
                sParamValues.Add(DateTime.Now.Day.ToString());
                sParamValues.Add(ip.shiftId.ToString());
                SqlQuery = string.Format(SqlQuery, sParamValues.ToArray());

                log.Info("Start GetDailyProcessInspectionSummary() select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpInspectionDetails);

                log.Info("Query: " + SqlQuery);
                log.Info("End GetDailyProcessInspectionSummary() select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpInspectionDetails.Rows != null && tmpInspectionDetails.Rows.Count > 0)
                {
                    int PendingVehicles = 0, TotalVehiclesInspected = 0, ReInspectionVehicles = 0, FreshVehicles = 0;
                    int TotalDefetcsIdentified = 0, CheckedItems = 0, DefectsAdded = 0, DeclarationAdded = 0, SpecItems = 0; ;
                    int.TryParse(tmpInspectionDetails.Rows[0]["PENDING_VEHICLES"].ToString(), out PendingVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["TOTAL_VEHICLE_INSPECTED"].ToString(), out TotalVehiclesInspected);
                    int.TryParse(tmpInspectionDetails.Rows[0]["RE_INSPECTION_VEHICLES"].ToString(), out ReInspectionVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["FRESH_VEHICLES"].ToString(), out FreshVehicles);
                    int.TryParse(tmpInspectionDetails.Rows[0]["TOTAL_DEFECTS_IDENTIFIED"].ToString(), out TotalDefetcsIdentified);
                    int.TryParse(tmpInspectionDetails.Rows[0]["CHECKED_ITEMS"].ToString(), out CheckedItems);
                    int.TryParse(tmpInspectionDetails.Rows[0]["DEFECTS_ADDED"].ToString(), out DefectsAdded);
                    int.TryParse(tmpInspectionDetails.Rows[0]["DECLARATION_ADDED"].ToString(), out DeclarationAdded);
                    int.TryParse(tmpInspectionDetails.Rows[0]["SPEC_ITEMS"].ToString(), out SpecItems);

                    op.pendingVehicles = PendingVehicles;
                    op.totalVehicleInspected = TotalVehiclesInspected;
                    op.reInspectionVehicles = ReInspectionVehicles;
                    op.freshVehicles = FreshVehicles;
                    op.totalDefectsIdentified = TotalDefetcsIdentified;
                    op.ItemsChecked = CheckedItems;
                    op.defectAdded = DefectsAdded;
                    op.declarationAdded = DeclarationAdded;
                    op.specItems = SpecItems;
                }
            }
            return rc;
        }
    }
}
