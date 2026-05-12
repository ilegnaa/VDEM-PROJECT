using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Interface.DefectSummary;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Database;

namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    public class GetDefectSummaryDetailsBL : BusinessLogicBC
    {
        public GetDefectSummaryDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>

        public int GetDefectSummaryDetails(ref GetDefectSummaryIP ip, ref GetDefectSummaryOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            TB_R_VEH_DEFECT_H tB_R_VEH_DEFECT_H = new TB_R_VEH_DEFECT_H();
            DataTable tmpdtTable = new DataTable();
            TB_R_VEHICLE tB_R_VEHICLE = new TB_R_VEHICLE();
            TB_R_DEFECT_SUMMARY dEFECT_SUMMARY = new TB_R_DEFECT_SUMMARY();
            List<TB_R_DEFECT_SUMMARY> tB_M_DEFECT_SUMMARY = new List<TB_R_DEFECT_SUMMARY>();
            if (ip.userDivID != 0 && ip.selectedShopID != 0 && ip.userShopID != 0 && ip.userShopID != 0 && (ip.lineID != 0 || ip.groupID != 0 || ip.processID != 0))
            {
                if (ip.OnShopSelected)
                {
                    SqlQueryTemplate = @"
                                        DECLARE @LineID NUMERIC(18,0)
DECLARE @ProcessID NUMERIC(18,0)
DECLARE @GroupID NUMERIC(18,0)
DECLARE @PK_ID_USER_SHOP NUMERIC(18,0)
DECLARE @PK_ID_USER_DIV NUMERIC(18,0)
DECLARE @PK_ID_SELECTED_DIV NUMERIC(18,0)
DECLARE @PK_ID_SELECTED_SHOP NUMERIC(18,0)
DECLARE @ISSUBASSY BIT
 
SET @LineID = {0}
SET @ProcessID = {1}
SET @GroupID = {2}
SET @PK_ID_USER_SHOP = {3}
SET @PK_ID_USER_DIV = {4}
SET @PK_ID_SELECTED_DIV = {5}
SET @PK_ID_SELECTED_SHOP = {6}
SET @ISSUBASSY = {7}
 
SELECT DISTINCT
    vehDefectH.PK_ID AS PK_ID_VEH_DEFECT_H,
    vehDefectH.PK_ID_DEFECT_PROIRITY,
    vehDefectH.DEFECT_DESCRIPTION,
    vehDefectH.INSPECTION_CHECK_ITEM,
    vehDefectH.ABNORMILITY_CONDITION,
    vehDefectH.DECLARATION_TYPE,
    vehDefectH.PK_ID_DEFECT_RANK,  
    rankMaster.DEFECT_RANK_NAME AS DEFECT_RANK_NAME,  
    vehicle.PK_ID AS PK_ID_VEHICLE,
    subAssembly.PK_ID AS PK_ID_SUBASSEMBLY,
    CASE 
        WHEN @ISSUBASSY = 1 THEN subAssembly.SUB_ASSEMBLY_PART_NUMBER
        ELSE vehicle.BODY_NO
    END AS BODY_NO,
    vehicle.VIN,
    vehicle.IS_VEHICLE_IN_QI,
    subAssembly.IS_VEHICLE_IN_QI AS SUBASSY_IN_QI,
    subAssembly.SUB_ASSEMBLY_PART_NUMBER
FROM 
    TB_R_VEH_DEFECT_H AS vehDefectH
LEFT JOIN 
    TB_R_VEHICLE AS vehicle 
    ON vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID
LEFT JOIN 
    TB_R_SUBASSEMBLY AS subAssembly
    ON vehDefectH.PK_ID_SUBASSEMBLY = subAssembly.PK_ID
LEFT JOIN 
    TB_M_PROCESS_AB_COND_MAP AS feedback 
    ON vehDefectH.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM 
    AND vehDefectH.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION 
    AND feedback.IS_ACTIVE = 1
    AND feedback.IS_MAPPED = 1
LEFT JOIN 
    TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
    ON vehDefectH.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
    AND vehDefectH.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
    AND specMap.IS_ACTIVE = 1
    AND specMap.IS_MAPPED = 1
LEFT JOIN 
    TB_M_PROCESS_MASTER AS processMaster
    ON vehDefectH.PK_ID_PROCESS = processMaster.PK_ID
LEFT JOIN 
    TB_M_DEFECT_RANK_MASTER AS rankMaster  
    ON vehDefectH.PK_ID_DEFECT_RANK = rankMaster.PK_ID  
WHERE 
    vehDefectH.IS_CLOSED = 0 
    AND vehDefectH.Declaration_Type IN (1, 2, 3, 4,9)
        AND ((@ISSUBASSY = 0 AND vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID AND vehDefectH.PK_ID_VEHICLE IS NOT NULL) OR (@ISSUBASSY = 1 AND vehDefectH.PK_ID_SUBASSEMBLY =subAssembly.PK_ID AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL ))

    AND (
        -- Feedback defects (Area and Spec)
        (
            (
                -- Area defects (feedback)
                feedback.PK_ID IS NOT NULL 
                AND (
                    (@LineID != 0 AND feedback.PK_ID_LINE = @LineID)
                    OR (@ProcessID != 0 AND feedback.PK_ID_PROCESS = @ProcessID)
                    OR (@GroupID != 0 AND feedback.PK_ID_PROCESS IN (
                        SELECT PK_ID_PROCESS
                        FROM TB_M_PROCESS_GROUP_MAP
                        WHERE PK_ID_GROUP = @GroupID
                    ))
                )
            )
            OR
            (
                -- Spec defects (feedback)
                specMap.PK_ID IS NOT NULL
                AND (
                    (@LineID != 0 AND specMap.PK_ID_LINE = @LineID)
                    OR (@ProcessID != 0 AND specMap.PK_ID_PROCESS = @ProcessID)
                    OR (@GroupID != 0 AND specMap.PK_ID_PROCESS IN (
                        SELECT PK_ID_PROCESS
                        FROM TB_M_PROCESS_GROUP_MAP
                        WHERE PK_ID_GROUP = @GroupID
                    ))
                )
            )
        )
        OR
        -- Non-feedback defects (Declaration Type 1, 2, 3, and 4)
        (
            feedback.PK_ID IS NULL 
            AND specMap.PK_ID IS NULL -- Ensure that it's not a feedback defect
            AND vehDefectH.PK_ID_DEFECT_RESP_SHOP = @PK_ID_USER_SHOP
            AND (
                -- Non-feedback defects for Declaration Type 1 and 2
                vehDefectH.Declaration_Type IN (1, 2)
                OR
                -- Non-feedback defects for Declaration Type 3 and 4 with additional checks
                (
                    vehDefectH.Declaration_Type IN (3, 4, 9)
                    AND (
                        -- Check if PK_ID_DEFECT_RESP_LINE is not null and matches @LineID
                        ((vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL 
                        OR @LineID != 0 )
                        AND vehDefectH.PK_ID_DEFECT_RESP_LINE = @LineID)
                        OR
                        -- Check if PK_ID_DEFECT_RESP_PROCESS is not null and matches @ProcessID
                        ((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL 
                        AND @ProcessID != 0 )
                        AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS = @ProcessID)
                        OR
                        -- Check if PK_ID_DEFECT_RESP_PROCESS is not null and matches @GroupID
                        ((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL 
                        AND @GroupID != 0 )
                        AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS IN (
                            SELECT PK_ID_PROCESS
                            FROM TB_M_PROCESS_GROUP_MAP
                            WHERE PK_ID_GROUP = @GroupID
                        ))
                        OR
                        -- Check if PK_ID_DEFECT_RESP_LINE matches the line of the process
                        (((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0)
                        AND vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND vehDefectH.PK_ID_DEFECT_RESP_LINE <> 0
                        AND @ProcessID != 0)
                        AND vehDefectH.PK_ID_DEFECT_RESP_LINE = (select PK_ID_LINE from TB_M_PROCESS_MASTER where PK_ID = @ProcessID ))
						OR
						(((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS  NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0 ) AND vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND vehDefectH.PK_ID_DEFECT_RESP_LINE <> 0
                        AND @GroupID != 0 )
                        AND vehDefectH.PK_ID_DEFECT_RESP_LINE = (select PK_ID_LINE from TB_M_GROUP_MASTER where PK_ID = @GroupID ))
                    OR
                    -- If both PK_ID_DEFECT_RESP_LINE and PK_ID_DEFECT_RESP_PROCESS are null, include the defect
                    ((vehDefectH.PK_ID_DEFECT_RESP_LINE IS NULL OR vehDefectH.PK_ID_DEFECT_RESP_LINE = 0)
                        AND (vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0) AND vehDefectH.PK_ID_DEFECT_RESP_SHOP = @PK_ID_USER_SHOP)
                )
            )
        )
    )
)
        AND processMaster.PK_ID_DIVISION = @PK_ID_SELECTED_DIV order by vehDefectH.PK_ID desc;
;
                              ";
                }
                else if (ip.ByShopSelected)
                {
                    SqlQueryTemplate = @"DECLARE @LineID NUMERIC(18, 0), 
       @ProcessID NUMERIC(18, 0), 
       @GroupID NUMERIC(18, 0),
       @UserDivId NUMERIC(18, 0), 
       @UserShopId NUMERIC(18, 0),
       @SelectedDivId NUMERIC(18, 0), 
       @SelectedShopId NUMERIC(18, 0),
       @ISSUBASSY BIT,
       @IsInspectionProcess BIT;

    SET @LineID = {0};  
    SET @ProcessID = {1};
    SET @GroupID = {2};  
    SET @UserShopId = {3};
    SET @UserDivId = {4};

    SET @SelectedDivId = {5};
    SET @SelectedShopId = {6};
    SET @ISSUBASSY = {7};
    SET @IsInspectionProcess = {8}; 
	
    WITH FilteredDefects AS (
        SELECT 
            vehDefectH.PK_ID AS PK_ID_VEH_DEFECT_H,  
            vehDefectH.PK_ID_DEFECT_PROIRITY, 
            vehDefectH.DEFECT_DESCRIPTION, 
            vehDefectH.PK_ID_CHECKITEM,                
            vehDefectH.PK_ID_CONDITION,       
            vehDefectH.DECLARATION_TYPE,
            vehDefectH.PK_ID_PROCESS,
            vehDefectH.PK_ID_DEFECT_RESP_SHOP,
            vehDefectH.IS_CLOSED,
            vehDefectH.PK_ID_VEHICLE,
            vehDefectH.INSPECTION_CHECK_ITEM,
            vehDefectH.ABNORMILITY_CONDITION,
            vehDefectH.PK_ID_SUBASSEMBLY,
            vehDefectH.PK_ID_DEFECT_RANK  
        FROM 
            TB_R_VEH_DEFECT_H AS vehDefectH
        WHERE 
            vehDefectH.IS_CLOSED = 0 
            AND vehDefectH.DECLARATION_TYPE IN (1,2,3,4,9)
            AND (
                    (
                        ( vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL and @ISSUBASSY = 1)
                        OR ( vehDefectH.PK_ID_VEHICLE IS NOT NULL and @ISSUBASSY = 0)
                    )
                )
            AND (
                (
                    (@ProcessID != 0 AND vehDefectH.PK_ID_PROCESS = @ProcessID)
                    OR (@LineID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                        SELECT PK_ID 
                        FROM TB_M_PROCESS_MASTER 
                        WHERE PK_ID_LINE = @LineID
                    ))
                    OR (@GroupID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                        SELECT PK_ID_PROCESS 
                        FROM TB_M_PROCESS_GROUP_MAP 
                        WHERE PK_ID_GROUP = @GroupID
                    ))
                )
                AND
                (
                    @IsInspectionProcess = 0
                    OR vehDefectH.PK_ID_PROCESS IN (
                        SELECT PK_ID 
                        FROM TB_M_PROCESS_MASTER
                        WHERE PROCESS_CATEGORY = 'Inspection Process'
                    )
                )
            )
    )

    SELECT DISTINCT
        fd.PK_ID_VEH_DEFECT_H, 
        fd.PK_ID_DEFECT_PROIRITY, 
        fd.DEFECT_DESCRIPTION,
        fd.PK_ID_CHECKITEM,
        fd.PK_ID_CONDITION,
        fd.DECLARATION_TYPE,
        fd.PK_ID_PROCESS,
        fd.PK_ID_DEFECT_RESP_SHOP,
        fd.IS_CLOSED,
        veh.PK_ID AS PK_ID_VEHICLE,
        sub.PK_ID AS PK_ID_SUBASSEMBLY,
        CASE 
              WHEN @ISSUBASSY = 1 THEN sub.SUB_ASSEMBLY_PART_NUMBER
              ELSE veh.BODY_NO
        END AS BODY_NO,
        veh.VIN,
        veh.IS_VEHICLE_IN_QI,
        sub.IS_VEHICLE_IN_QI AS SUBASSY_IN_QI,
        sub.SUB_ASSEMBLY_PART_NUMBER,
        fd.INSPECTION_CHECK_ITEM,
        fd.ABNORMILITY_CONDITION,
        fd.PK_ID_DEFECT_RANK, 
        drm.DEFECT_RANK_NAME AS DEFECT_RANK_NAME
    FROM 
        FilteredDefects fd
    LEFT JOIN TB_R_VEHICLE AS veh
        ON fd.PK_ID_VEHICLE = veh.PK_ID
    LEFT JOIN TB_R_SUBASSEMBLY AS sub
        ON fd.PK_ID_SUBASSEMBLY = sub.PK_ID
    LEFT JOIN TB_M_DEFECT_RANK_MASTER AS drm  
        ON fd.PK_ID_DEFECT_RANK = drm.PK_ID   
    LEFT JOIN TB_M_PROCESS_AB_COND_MAP AS feedback
        ON fd.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM
        AND fd.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION
        AND feedback.PK_ID_DIVISION = @SelectedDivId
        AND feedback.IS_ACTIVE = 1
    LEFT JOIN TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
        ON fd.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
        AND fd.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
        AND specMap.PK_ID_DIVISION = @SelectedDivId
        AND specMap.IS_ACTIVE = 1
    WHERE 
        (
            feedback.PK_ID_CHECK_ITEM IS NOT NULL 
            OR specMap.PK_ID_SPEC_CHECK_ITEM IS NOT NULL 
            OR (feedback.PK_ID_CHECK_ITEM IS NULL 
                AND specMap.PK_ID_SPEC_CHECK_ITEM IS NULL 
                AND fd.PK_ID_DEFECT_RESP_SHOP = @SelectedShopId)
        )
    ORDER BY 
        fd.PK_ID_VEH_DEFECT_H DESC;";
                }


                log.Info("Start : GetDefectSummaryDetails Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                sParamValues = new List<string>();
                sParamValues.Add(ip.lineID.ToString());
                sParamValues.Add(ip.processID.ToString());
                sParamValues.Add(ip.groupID.ToString());
                sParamValues.Add(ip.userShopID.ToString());
                sParamValues.Add(ip.userDivID.ToString());
                sParamValues.Add(ip.selectedDivID.ToString());
                sParamValues.Add(ip.selectedShopID.ToString());
                sParamValues.Add(ip.isSubAssy == true ? "1" : "0");
                sParamValues.Add(ip.isInspectionProcess.ToString());


                tmpdtTable = new DataTable();
                SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;

                    log.Info("Error : GetDefectSummaryDetailsBL Execute query " + SqlQueryTemplate + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                    return rc;

                }
                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {

                    foreach (DataRow row in tmpdtTable.Rows)
                    {
                        double VehicleId = 0, DefectId = 0, PK_ID_CheckItemPriority = 0, SubAssemblyId = 0;
                        int declarationtype = 0;
                        double.TryParse(row["PK_ID_VEH_DEFECT_H"].ToString(), out DefectId);
                        double.TryParse(row["PK_ID_VEHICLE"].ToString(), out VehicleId);
                        double.TryParse(row["PK_ID_SUBASSEMBLY"].ToString(), out SubAssemblyId);
                        double.TryParse(row["PK_ID_DEFECT_PROIRITY"].ToString(), out PK_ID_CheckItemPriority);
                        int.TryParse(row["DECLARATION_TYPE"].ToString(), out declarationtype);
                        dEFECT_SUMMARY = new TB_R_DEFECT_SUMMARY();
                        dEFECT_SUMMARY.PK_ID_VEH_DEFECT_H = DefectId;
                        if(!ip.isSubAssy)
                        {
                            dEFECT_SUMMARY.PK_ID_VEHICLE = VehicleId;
                            dEFECT_SUMMARY.VIN_NO = row["VIN"].ToString();
                            dEFECT_SUMMARY.IS_VEHICLE_IN_QI = Convert.ToBoolean(row["IS_VEHICLE_IN_QI"].ToString());
                        }
                        else
                        {
                            dEFECT_SUMMARY.PK_ID_SUBASSEMBLY = SubAssemblyId;
                            dEFECT_SUMMARY.SUB_ASSEMBLY_PART_NUMBER = row["SUB_ASSEMBLY_PART_NUMBER"].ToString();
                            dEFECT_SUMMARY.IS_VEHICLE_IN_QI = Convert.ToBoolean(row["SUBASSY_IN_QI"].ToString());

                        }
                        
                        dEFECT_SUMMARY.PK_ID_CHK_ITEM_PRIORITY = PK_ID_CheckItemPriority;
                        dEFECT_SUMMARY.BODY_NO = row["BODY_NO"].ToString();
                        dEFECT_SUMMARY.DEFECT_RANK_NAME = row["DEFECT_RANK_NAME"].ToString();

                        dEFECT_SUMMARY.DEFECT_DESCRIPTION = (declarationtype == 1 || declarationtype == 2) ? (Convert.ToString(row["INSPECTION_CHECK_ITEM"]) + " " + Convert.ToString(row["ABNORMILITY_CONDITION"]).ToUpper()) : Convert.ToString(row["DEFECT_DESCRIPTION"]);
                        tB_M_DEFECT_SUMMARY.Add(dEFECT_SUMMARY);


                    }

                }


                op.tB_M_DEFECT_SUMMARY = tB_M_DEFECT_SUMMARY;
                op.isAPIResponseValid = true;
               
                log.Info("End : GetDefectSummaryDetailsBL Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

                return 1;
            }
            else
            {
                op.returnValue = 0;
                op.returnMessage = "Provided input is not required for validation";
                return 0;
            }

        }
    }
}
