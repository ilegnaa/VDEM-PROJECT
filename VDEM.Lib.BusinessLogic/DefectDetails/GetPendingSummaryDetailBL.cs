using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.PendingSummaryDetail;
namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    public class GetPendingSummaryDetailBL : BusinessLogicBC
    {
        public GetPendingSummaryDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to get process pending count
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int GetPendingSummaryDetail(ref GetPendingSummaryDetailIP ip, ref GetPendingSummaryDetailOP op)
        {
            List<string> sParamValues = new List<string>();
            DataTable tmpdtTable = new DataTable();
            DateTime ServerDateTime = DateTime.Now;
            TB_M_PENDING_SUMMARY pENDING_SUMMARY = new TB_M_PENDING_SUMMARY();
            List<TB_M_PENDING_SUMMARY> tB_M_PENDING_SUMMARY = new List<TB_M_PENDING_SUMMARY>();

            // Log input parameters
            log.Info($"Start : GetDefectSummaryDetails Input UserId: {ip.userId}, source: {ip.source}, DeviceId: {ip.deviceId}, ProcessCode: {ip.processCode}");

            // Prepare parameters for the SQL query
            sParamValues.Add(ip.lineID.ToString());
            sParamValues.Add(ip.processID.ToString());
            sParamValues.Add(ip.groupID.ToString());
            sParamValues.Add(ip.isSubAssy ? "1" : "0");
            sParamValues.Add(ip.SyncDataExpiryDays.ToString());
            sParamValues.Add(ServerDateTime.ToString("yyyy-MM-dd HH:mm:ss"));

            // SQL query to fetch pending defects and abnormal conditions
            string SqlQueryTemplate = @"
                                        DECLARE @LineID NUMERIC(18,0);
                                        DECLARE @ProcessID NUMERIC(18,0);
                                        DECLARE @GroupID NUMERIC(18,0);
                                        DECLARE @ISSUBASSY BIT;
                                        DECLARE @SyncDataExpiryDays INT;
                                        DECLARE @SCANNED_DATETIME DATETIME;
 
                                        SET @LineID = {0};
                                        SET @ProcessID = {1};
                                        SET @GroupID = {2};
                                        SET @ISSUBASSY = {3};
                                        SET @SyncDataExpiryDays = {4};
                                        SET @SCANNED_DATETIME = '{5}';
 
                                        WITH FilteredDefects AS (
                                            SELECT  
                                                VH.PK_ID_REASON,
                                                VH.PK_ID_AREA,
                                                VH.PK_ID_PROCESS,
                                                VH.INSPECTION_CHECK_ITEM,
                                                VH.VEHICLE_AREA,
                                                VH.PK_ID_VEHICLE,
                                                VH.PK_ID_SUBASSEMBLY,
                                                VH.DECLARATION_TYPE,
                                                VH.PK_ID_SPEC_CHECK_ITEM_MAP,
                                                VH.PK_ID AS PK_ID_VEH_DEFECT_H,
                                                VH.PK_ID_CHECKITEM,
                                                VH.PK_ID_PROBLEM_SRC,
                                                VH.PK_ID_SUB_ASSY_PART,
                                                MAX(VH.PK_ID) OVER (PARTITION BY VH.PK_ID_VEHICLE) AS MaxDefectPK
                                            FROM 
                                                TB_R_VEH_DEFECT_H VH  WITH (NOLOCK)
                                            WHERE 
                                                VH.IS_CLOSED = 0
                                                AND VH.DECLARATION_TYPE IN (5, 6, 8, 11)
                                                AND (
                                                    (@ProcessID != 0 AND VH.PK_ID_PROCESS = @ProcessID)
                                                    OR (@LineID != 0 AND VH.PK_ID_PROCESS IN (
                                                        SELECT PK_ID 
                                                        FROM TB_M_PROCESS_MASTER  WITH (NOLOCK)
                                                        WHERE PK_ID_LINE = @LineID
                                                    ))
                                                    OR (@GroupID != 0 AND VH.PK_ID_PROCESS IN (
                                                        SELECT PK_ID_PROCESS 
                                                        FROM TB_M_PROCESS_GROUP_MAP  WITH (NOLOCK)
                                                        WHERE PK_ID_GROUP = @GroupID
                                                    ))
                                              )
                                        ),
                                        DefectData AS (
                                            SELECT PK_ID_VEHICLE, PK_ID_CHECKITEM 
                                            FROM TB_R_VEH_DEFECT_H  WITH (NOLOCK)
                                            WHERE DECLARATION_TYPE = 6 AND DEFECT_DESCRIPTION IS NOT NULL
                                        ),
                                        VehicleData AS (
                                            SELECT d.PK_ID_VEHICLE, d.PK_ID_CHECKITEM, v.SUFFIX_CD, v.MANUAL_CD, 
                                                   CONCAT(v.SUFFIX_CD, v.MANUAL_CD) AS SUFFIX_NAME
                                            FROM DefectData d
                                            JOIN TB_R_VEHICLE v  WITH (NOLOCK) ON d.PK_ID_VEHICLE = v.PK_ID
                                        ),
                                        SpecFamilyData AS (
                                            SELECT v.PK_ID_VEHICLE, v.PK_ID_CHECKITEM, v.SUFFIX_NAME, s.FAMILY_NAME,
                                                   CASE WHEN s.PK_ID_SPECITEM IS NULL THEN 0 ELSE 1 END AS SpecFamilyDefect
                                            FROM VehicleData v
                                            LEFT JOIN TB_M_SPECITEM_FAMILY s  WITH (NOLOCK)
                                                ON v.PK_ID_CHECKITEM = s.PK_ID_SPECITEM AND v.SUFFIX_NAME = s.SUFFIX_NAME
                                        ),
                                        FinalCheck AS (
                                            SELECT s.PK_ID_VEHICLE, s.PK_ID_CHECKITEM, s.SUFFIX_NAME, s.FAMILY_NAME,
                                                   CASE WHEN f.PK_ID_CHECKITEM IS NULL THEN 0 ELSE 1 END AS FINALSPECFAMILYDEFECT
                                            FROM SpecFamilyData s
                                            LEFT JOIN TB_R_FAMILY_VEH_DEFECT_H f  WITH (NOLOCK)
                                                ON s.PK_ID_CHECKITEM = f.PK_ID_CHECKITEM 
                                                AND s.FAMILY_NAME = f.FAMILY_NAME
                                        )
 
                                        SELECT DISTINCT
                                            fd.PK_ID_REASON,
                                            fd.PK_ID_AREA,
                                            fd.PK_ID_PROCESS,
                                            fd.INSPECTION_CHECK_ITEM,
                                            fd.VEHICLE_AREA,
                                            PM.PROCESS_NAME,
                                            PM.PROCESS_CODE,
                                            PM.IS_MANDATORY,
                                            fd.DECLARATION_TYPE,
                                            fd.PK_ID_VEH_DEFECT_H,
                                            fd.PK_ID_VEHICLE,
                                            fd.PK_ID_CHECKITEM,
                                            fd.PK_ID_PROBLEM_SRC,
                                            fd.PK_ID_SPEC_CHECK_ITEM_MAP,
                                            fd.PK_ID_SUB_ASSY_PART,
                                            fd.PK_ID_SUBASSEMBLY,
                                            fd.MaxDefectPK, 
                                            CASE WHEN fd.PK_ID_REASON IS NULL OR fd.PK_ID_REASON = '0' 
                                                 THEN 'Inspection Miss' ELSE RM.REASON END AS REASON,
                                            CASE 
                                            WHEN @ISSUBASSY = 1 THEN SA.BODY_NO 
                                            ELSE V.BODY_NO 
                                        END AS BODY_NO,
                                            CASE 
                                                WHEN fd.DECLARATION_TYPE = 11 THEN SUBPART.SUB_ASSEMBLY_PART_NAME
                                                WHEN  @ISSUBASSY = 1
                                                     THEN SA.SUB_ASSEMBLY_PART_NUMBER
                                                ELSE NULL 
                                            END AS SUB_ASSEMBLY_PART_NUMBER,
                                            CASE WHEN @ISSUBASSY = 0
                                                 THEN V.VIN ELSE NULL END AS VIN,
                                            SCM.PK_ID_SPEC_CHECK_ITEM,
                                            ACM.PK_ID_ABNORMAL_CONDITION,
                                            fc.SUFFIX_NAME,
                                            fc.FAMILY_NAME,
                                            fc.FINALSPECFAMILYDEFECT,
                                            VPSH.APPLICABLE_SCHEDULE_ID,
                                            SCHEDULES.IS_MOBILE_SYNC_APPLICABLE,
                                            SCHEDULES.SCHEDULE_YEAR,                
                                            SCHEDULES.SCHEDULE_SEQUENCE              
                                        FROM 
                                            FilteredDefects fd
                                        LEFT JOIN 
                                            TB_M_REASON_MASTER RM  WITH (NOLOCK) ON fd.PK_ID_REASON = RM.PK_ID
                                        LEFT JOIN 
                                            TB_M_PROCESS_MASTER PM  WITH (NOLOCK) ON fd.PK_ID_PROCESS = PM.PK_ID
                                        LEFT JOIN 
                                            TB_R_VEHICLE V  WITH (NOLOCK) ON fd.PK_ID_VEHICLE = V.PK_ID
                                        LEFT JOIN 
                                            TB_R_SUBASSEMBLY SA  WITH (NOLOCK) ON fd.PK_ID_SUBASSEMBLY = SA.PK_ID
                                        LEFT JOIN 
                                            TB_M_SPEC_CHECKLIST_MAPPING SCM  WITH (NOLOCK) ON fd.PK_ID_SPEC_CHECK_ITEM_MAP = SCM.PK_ID
                                        LEFT JOIN 
                                            TB_M_CHKITEM_GR_ABNORML_CON_MAP ACM  WITH (NOLOCK) ON fd.PK_ID_CHECKITEM = ACM.PK_ID_INSP_CHEKITEM
                                            AND fd.PK_ID_PROBLEM_SRC = ACM.PK_ID_PROBLEM_SRC
                                        LEFT JOIN 
                                            FinalCheck fc  WITH (NOLOCK) ON fd.PK_ID_VEHICLE = fc.PK_ID_VEHICLE AND fd.PK_ID_CHECKITEM = fc.PK_ID_CHECKITEM
                                        LEFT JOIN 
                                            TB_R_VEH_PR_SCAN_HIST VPSH  WITH (NOLOCK)
                                            ON fd.PK_ID_PROCESS = VPSH.PK_ID_PROCESS
                                            AND (
                                                (@ISSUBASSY = 1 AND fd.PK_ID_SUBASSEMBLY = VPSH.PK_ID_SUBASSEMBLY)
                                                OR 
                                                (@ISSUBASSY = 0 AND fd.PK_ID_VEHICLE = VPSH.PK_ID_VEHICLE)
                                            )
                                        LEFT JOIN (
                                            SELECT 
                                                PK_ID AS APPLICABLE_SCHEDULE_ID,
                                                SCHEDULE_YEAR,                         
                                                SCHEDULE_SEQUENCE,                     
                                                CASE 
                                                    WHEN MOBILE_SYNCH_DATETIME IS NOT NULL 
                                                         AND MOBILE_SYNCH_DATETIME > @SCANNED_DATETIME 
                                                         AND DATEDIFF(DAY, SCHEDULE_IMPLIMENT_DATE, @SCANNED_DATETIME) >= @SyncDataExpiryDays 
                                                    THEN 1 ELSE 0 
                                                END AS IS_MOBILE_SYNC_APPLICABLE
                                            FROM TB_M_SCHEDULE  WITH (NOLOCK)
                                            WHERE IS_ACTIVE = 1
                                        ) SCHEDULES ON VPSH.APPLICABLE_SCHEDULE_ID = SCHEDULES.APPLICABLE_SCHEDULE_ID
                                        LEFT JOIN 
                                            TB_M_SUB_ASSEMBLY_PART_MASTER SUBPART  WITH (NOLOCK) ON fd.PK_ID_SUB_ASSY_PART = SUBPART.PK_ID
                                        
                                        WHERE NOT EXISTS (
                                            SELECT 1 
                                            FROM TB_R_TRIAL_VEH_MASTER TVM
                                            WHERE TVM.VIN = V.VIN
                                        ) AND (
                                                (@ISSUBASSY = 1 AND fd.PK_ID_SUBASSEMBLY IS NOT NULL AND fd.PK_ID_SUBASSEMBLY != 0) 
                                             OR (@ISSUBASSY = 0 AND fd.PK_ID_VEHICLE IS NOT NULL AND fd.PK_ID_VEHICLE != 0)
                                        )
                                        ORDER BY fd.MaxDefectPK DESC, fd.PK_ID_VEH_DEFECT_H ASC;
                                        ";


            // Format the SQL query with parameters
            SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());

            // Execute the SQL query
            string errorMessage = string.Empty;
            int rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);

            if (rc < 0)
            {
                op.returnValue = -2;
                op.returnMessage = errorMessage;
                return rc;
            }

           if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
{
    foreach (DataRow row in tmpdtTable.Rows)
    {
        int pkIdProblemSrc = row["PK_ID_PROBLEM_SRC"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_PROBLEM_SRC"]) : 0;

        string pkIdAbnormalCondition = string.Empty;

        // If DECLARATION_TYPE is 8, create a comma-separated list of PK_ID_ABNORMAL_CONDITION without duplicates
        if (Convert.ToInt32(row["DECLARATION_TYPE"]) == 8)
        {
            pkIdAbnormalCondition = string.Join(",",
                tmpdtTable.AsEnumerable()
                    .Where(r =>
                        Convert.ToInt32(r["DECLARATION_TYPE"]) == 8 &&
                        Convert.ToInt32(r["PK_ID_VEH_DEFECT_H"]) == Convert.ToInt32(row["PK_ID_VEH_DEFECT_H"]))
                    .OrderBy(r => r["PK_ID_ABNORMAL_CONDITION"])
                    .Select(r => r["PK_ID_ABNORMAL_CONDITION"].ToString())
                    .Distinct());
        }

                    pENDING_SUMMARY = new TB_M_PENDING_SUMMARY
                    {
                        INSPECTION_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString(),
                        VEHICLE_AREA = row["VEHICLE_AREA"].ToString(),
                        PROCESS_NAME = row["PROCESS_NAME"].ToString(),
                        PROCESS_CODE = row["PROCESS_CODE"].ToString(),
                        IS_MANDATORY = row["IS_MANDATORY"] != DBNull.Value ? Convert.ToInt32(row["IS_MANDATORY"]) : 0,
                        REASON = row["REASON"].ToString(),
                        BODY_NO = row["BODY_NO"].ToString(),
                        VIN_NO = row["VIN"].ToString(),
                        PK_ID_VEHICLE_AREA = row["PK_ID_AREA"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_AREA"]) : 0,
                        PK_ID_SPEC_CHECK_ITEM = row["PK_ID_SPEC_CHECK_ITEM"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_SPEC_CHECK_ITEM"]) : 0,
                        PK_ID_PROCESS = Convert.ToInt32(row["PK_ID_PROCESS"]),
                        PK_ID_VEH_DEFECT_H = Convert.ToInt32(row["PK_ID_VEH_DEFECT_H"]),
                        SUB_ASSEMBLY_PART_NUMBER = row["SUB_ASSEMBLY_PART_NUMBER"].ToString(),
                        PK_ID_INSPECTION_CHECK_ITEM = row["PK_ID_CHECKITEM"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_CHECKITEM"]) : 0,
                        DECLARATION_TYPE = Convert.ToInt32(row["DECLARATION_TYPE"]),
                        PK_ID_PROBLEM_SRC = pkIdProblemSrc,
                        PK_ID_ABNORMAL_CONDITIONS = pkIdAbnormalCondition,
                        SPEC_FAMILY_DEFECT = row["FINALSPECFAMILYDEFECT"] != DBNull.Value ? Convert.ToInt32(row["FINALSPECFAMILYDEFECT"]) : 0,
                        PK_ID_SPEC_CHECK_ITEM_MAP = row["PK_ID_SPEC_CHECK_ITEM_MAP"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_SPEC_CHECK_ITEM_MAP"]) : 0,
                        PK_ID_SUBPART = row["PK_ID_SUB_ASSY_PART"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_SUB_ASSY_PART"]) : 0,
                        PHOTO_PATH = "",
                        PK_ID_SUBASSEMBLY = row["PK_ID_SUBASSEMBLY"] != DBNull.Value ? Convert.ToInt32(row["PK_ID_SUBASSEMBLY"]) : 0,
                        APPLICABLE_SCHEDULE_ID = row["APPLICABLE_SCHEDULE_ID"] != DBNull.Value ? Convert.ToInt32(row["APPLICABLE_SCHEDULE_ID"]) : 0,
                        IS_MOBILE_SYNC_APPLICABLE = row["IS_MOBILE_SYNC_APPLICABLE"] != DBNull.Value && Convert.ToInt32(row["IS_MOBILE_SYNC_APPLICABLE"]) == 1,
                        SCHEDULE_YEAR = row["SCHEDULE_YEAR"] != DBNull.Value ? Convert.ToDecimal(row["SCHEDULE_YEAR"]) : 0,
                        SCHEDULE_SEQUENCE = row["SCHEDULE_SEQUENCE"].ToString() 
                    }
                ;

                    tB_M_PENDING_SUMMARY.Add(pENDING_SUMMARY);
    }
}


            op.tB_M_PENDING_SUMMARY = tB_M_PENDING_SUMMARY;
            op.isAPIResponseValid = true;

            log.Info($"Fetched defects count: {tmpdtTable.Rows.Count}");
            log.Info($"End : GetDefectSummaryDetails Execute query UserId: {ip.userId}, source: {ip.source}, DeviceId: {ip.deviceId}, ProcessCode: {ip.processCode}");

            return 1;
        }


    }
}
