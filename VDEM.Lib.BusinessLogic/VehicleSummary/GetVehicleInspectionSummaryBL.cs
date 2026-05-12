using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.VehicleSummary;



namespace VDEM.Lib.BusinessLogic.ProcessInspectionSummary
{
    public class GetVehicleInspectionSummaryBL : BusinessLogicBC
    {
        public GetVehicleInspectionSummaryBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch Process Inspection Summary on daily basis
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all process summary detais</returns>
        public int GetVehicleInspectionSummary(ref GetVehicleSummaryIP ip, ref GetVehicleSummaryOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            TB_R_VEH_DEFECT_H tB_R_VEH_DEFECT_H = new TB_R_VEH_DEFECT_H();
            DataTable tmpdtTable = new DataTable();
            DataTable dtRank = new DataTable();
            TB_R_VEHICLE tB_R_VEHICLE = new TB_R_VEHICLE();
            TB_M_RANK_SUMMARY rANK_SUMMARY = new TB_M_RANK_SUMMARY();
            List<TB_M_RANK_SUMMARY> tB_M_RANK_SUMMARY = new List<TB_M_RANK_SUMMARY>();
            if (ip.userDivID != 0 && ip.selectedShopID != 0 && ip.userShopID != 0 && ip.userShopID != 0 && (ip.lineID != 0 || ip.groupID != 0 || ip.processID != 0))
            {
                if (ip.OnShopSelected)
                {
                    SqlQueryTemplate = @"DECLARE @LineID NUMERIC(18,0),
                                        @ProcessID NUMERIC(18,0),
                                        @GroupID NUMERIC(18,0),
                                        @PK_ID_USER_SHOP NUMERIC(18,0),
                                        @PK_ID_USER_DIV NUMERIC(18,0),
                                        @PK_ID_SELECTED_DIV NUMERIC(18,0),
                                        @PK_ID_SELECTED_SHOP NUMERIC(18,0),
                                        @ISSUBASSEMBLY BIT;

                                        SET @LineID = {0};
                                        SET @ProcessID = {1};
                                        SET @GroupID = {2};
                                        SET @PK_ID_USER_SHOP = {3};
                                        SET @PK_ID_USER_DIV = {4};
                                        SET @PK_ID_SELECTED_DIV = {5};
                                        SET @PK_ID_SELECTED_SHOP = {6};
                                        SET @ISSUBASSEMBLY = {7};

                                        -- Main query with vehicle count, defect count, and declaration count
                                        WITH FilteredDefects AS (
                                            SELECT DISTINCT
                                                vehDefectH.PK_ID AS PK_ID_VEH_DEFECT_H,  
                                                vehDefectH.PK_ID_DEFECT_PROIRITY, 
                                                vehDefectH.DEFECT_DESCRIPTION, 
                                                vehDefectH.INSPECTION_CHECK_ITEM,                
                                                vehDefectH.ABNORMILITY_CONDITION,       
                                                vehDefectH.DECLARATION_TYPE, 
                                                vehDefectH.PK_ID_VEHICLE,      
                                                vehDefectH.PK_ID_DEFECT_RESP_LINE,
                                                vehDefectH.PK_ID_DEFECT_RESP_PROCESS,
                                                vehDefectH.PK_ID_SUBASSEMBLY, -- Ensure this column is included
                                                vehicle.IS_VEHICLE_IN_QI AS vehicle_in_qi,
                                                subassemby.IS_VEHICLE_IN_QI AS subassy_in_qi
                                                
                                            FROM 
                                                TB_R_VEH_DEFECT_H AS vehDefectH
                                            LEFT JOIN 
                                                TB_R_VEHICLE AS vehicle ON vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID
                                            LEFT JOIN 
                                                TB_R_SUBASSEMBLY AS subassemby ON vehDefectH.PK_ID_SUBASSEMBLY = subassemby.PK_ID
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
                                            WHERE 
                                                vehDefectH.IS_CLOSED = 0 
                                                AND vehDefectH.Declaration_Type IN (1, 2, 3, 4,9)
                                                AND (
                                                        (@ISSUBASSEMBLY = 1 AND subassemby.IS_VEHICLE_IN_QI = 0 AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL)
                                                        OR (@ISSUBASSEMBLY = 0 AND vehicle.IS_VEHICLE_IN_QI = 0 AND vehDefectH.PK_ID_VEHICLE IS NOT NULL)
                                                    )
                                                AND (
                                                    -- Feedback defects (Area and Spec)
                                                    (
                                                        (
                                                            -- Area defects (feedback)
                                                            feedback.PK_ID IS NOT NULL 
                                                            AND (
                                                                @LineID != 0 AND feedback.PK_ID_LINE = @LineID
                                                                OR @ProcessID != 0 AND feedback.PK_ID_PROCESS = @ProcessID
                                                                OR @GroupID != 0 AND feedback.PK_ID_PROCESS IN (
                                                                    SELECT PK_ID_PROCESS
                                                                    FROM TB_M_PROCESS_GROUP_MAP
                                                                    WHERE PK_ID_GROUP = @GroupID
                                                                )
                                                            )
                                                        )
                                                        OR
                                                        (
                                                            -- Spec defects (feedback)
                                                            specMap.PK_ID IS NOT NULL
                                                            AND (
                                                                @LineID != 0 AND specMap.PK_ID_LINE = @LineID
                                                                OR @ProcessID != 0 AND specMap.PK_ID_PROCESS = @ProcessID
                                                                OR @GroupID != 0 AND specMap.PK_ID_PROCESS IN (
                                                                    SELECT PK_ID_PROCESS
                                                                    FROM TB_M_PROCESS_GROUP_MAP
                                                                    WHERE PK_ID_GROUP = @GroupID
                                                                )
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
                                                                    (vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL 
                                                                     AND @LineID != 0 
                                                                     AND vehDefectH.PK_ID_DEFECT_RESP_LINE = @LineID)
                                                                    OR
                                                                    -- Check if PK_ID_DEFECT_RESP_PROCESS is not null and matches @ProcessID
                                                                    (vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL 
                                                                     AND @ProcessID != 0 
                                                                     AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS = @ProcessID)
                                                                    OR
                                                                    -- If both PK_ID_DEFECT_RESP_LINE and PK_ID_DEFECT_RESP_PROCESS are null, include the defect
                                                                    (vehDefectH.PK_ID_DEFECT_RESP_LINE IS NULL 
                                                                     AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NULL)
                                                                )
                                                            )
                                                        )
                                                    )
                                                )
                                            
                                            AND processMaster.PK_ID_DIVISION = @PK_ID_SELECTED_DIV
                                        )

                                        -- Main query to get the total counts
                                        SELECT
                                            COUNT(DISTINCT CASE WHEN @ISSUBASSEMBLY = 1 THEN PK_ID_SUBASSEMBLY ELSE PK_ID_VEHICLE END) AS TotalDistinctVehicles,  -- Distinct vehicle count
                                            COUNT(DISTINCT PK_ID_VEH_DEFECT_H) AS TotalDefects,          -- Total defect count
                                            COUNT(CASE WHEN DECLARATION_TYPE = 4 THEN 1 END) AS TotalDeclarations  -- Declaration count (Declaration_Type = 4)
                                        FROM 
                                            FilteredDefects;
                                        ;";
                    SqlQuery = @"DECLARE @LineID NUMERIC(18,0)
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

                                -- Query to obtain RankName and DefectCount, showing 0 if no defects exist
                                SELECT 
                                    rankMaster.DEFECT_RANK_NAME, 
                                    COALESCE(COUNT(DISTINCT vehDefectH.PK_ID), 0) AS TOTAL_DEFECTS -- Use COALESCE to return 0 when there are no defects
                                FROM 
                                    TB_M_DEFECT_RANK_MASTER AS rankMaster
                                LEFT JOIN 
                                    TB_R_VEH_DEFECT_H AS vehDefectH 
                                    ON rankMaster.PK_ID = vehDefectH.PK_ID_DEFECT_RANK
                                    AND vehDefectH.IS_CLOSED = 0
                                    AND vehDefectH.Declaration_Type IN (1, 2, 3, 4,9)
                                    AND (
                                        -- Feedback defects (Area and Spec)
                                        (
                                            (
                                                -- Area defects (feedback)
                                                EXISTS (
                                                    SELECT 1
                                                    FROM TB_M_PROCESS_AB_COND_MAP AS feedback
                                                    WHERE vehDefectH.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM 
                                                    AND vehDefectH.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION
                                                    AND feedback.IS_ACTIVE = 1
                                                    AND feedback.IS_MAPPED = 1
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
                                            )
                                            OR
                                            (
                                                -- Spec defects (feedback)
                                                EXISTS (
                                                    SELECT 1
                                                    FROM TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
                                                    WHERE vehDefectH.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
                                                    AND vehDefectH.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
                                                    AND specMap.IS_ACTIVE = 1
                                                    AND specMap.IS_MAPPED = 1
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
                                        )
                                        OR
                                        -- Non-feedback defects (Declaration Type 1, 2, 3, and 4)
                                        (
                                            NOT EXISTS (
                                                SELECT 1
                                                FROM TB_M_PROCESS_AB_COND_MAP AS feedback
                                                WHERE vehDefectH.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM 
                                                AND vehDefectH.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION
                                                AND feedback.IS_ACTIVE = 1
                                                AND feedback.IS_MAPPED = 1
                                            )
                                            AND NOT EXISTS (
                                                SELECT 1
                                                FROM TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
                                                WHERE vehDefectH.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
                                                AND vehDefectH.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
                                                AND specMap.IS_ACTIVE = 1
                                                AND specMap.IS_MAPPED = 1
                                            )
                                            AND vehDefectH.PK_ID_DEFECT_RESP_SHOP = @PK_ID_USER_SHOP
                                            AND (
                                                vehDefectH.Declaration_Type IN (1, 2)
                                                OR (
                                                    vehDefectH.Declaration_Type IN (3, 4,9)
                                                    AND (
                                                        (@LineID != 0 AND vehDefectH.PK_ID_DEFECT_RESP_LINE = @LineID)
                                                        OR (@ProcessID != 0 AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS = @ProcessID)
                                                        OR (vehDefectH.PK_ID_DEFECT_RESP_LINE IS NULL 
                                                            AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NULL)
                                                    )
                                                )
                                            )
                                        )
                                    )
                                    AND (( @ISSUBASSY = 0 AND vehDefectH.PK_ID_VEHICLE IS NOT NULL AND vehDefectH.PK_ID_VEHICLE IN (
                                        SELECT PK_ID FROM TB_R_VEHICLE WHERE IS_VEHICLE_IN_QI = 0
                                    )) OR (@ISSUBASSY = 1 AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL AND vehDefectH.PK_ID_SUBASSEMBLY IN (
                                        SELECT PK_ID FROM TB_R_SUBASSEMBLY WHERE IS_VEHICLE_IN_QI = 0
                                    )))
                                    AND EXISTS (
                                        SELECT 1
                                        FROM TB_M_PROCESS_MASTER AS processMaster
                                        WHERE vehDefectH.PK_ID_PROCESS = processMaster.PK_ID
                                        AND processMaster.PK_ID_DIVISION = @PK_ID_SELECTED_DIV
                                    )
                                GROUP BY 
                                    rankMaster.DEFECT_RANK_NAME,
	                                rankMaster.DISPLAY_SEQUENCE
                                ORDER BY 
    
	                                rankMaster.DISPLAY_SEQUENCE;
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
                                vehDefectH.PK_ID_SUBASSEMBLY,
                                vehDefectH.INSPECTION_CHECK_ITEM,
                                vehDefectH.ABNORMILITY_CONDITION
                            FROM 
                                TB_R_VEH_DEFECT_H AS vehDefectH
                            WHERE 
                                vehDefectH.IS_CLOSED = 0 
                                AND vehDefectH.DECLARATION_TYPE IN (1,2,3,4,9)
                                AND (
                                    (@ProcessID != 0 AND vehDefectH.PK_ID_PROCESS = @ProcessID)
                                    OR (@LineID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                        SELECT PK_ID 
                                        FROM TB_M_PROCESS_MASTER 
                                        WHERE PK_ID_LINE = @LineID 
                                        AND (@IsInspectionProcess = 0 OR PROCESS_CATEGORY = 'Inspection Process')
                                    ))
                                    OR (@GroupID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                        SELECT PK_ID_PROCESS 
                                        FROM TB_M_PROCESS_GROUP_MAP 
                                        WHERE PK_ID_GROUP = @GroupID
                                    ))
                                )
                        )

                        SELECT 
                            COUNT(DISTINCT CASE WHEN @ISSUBASSY = 1 THEN fd.PK_ID_SUBASSEMBLY ELSE fd.PK_ID_VEHICLE END) AS TotalDistinctVehicles,
                            COUNT(DISTINCT fd.PK_ID_VEH_DEFECT_H) AS TotalDefects,
                            SUM(CASE WHEN fd.DECLARATION_TYPE = 4 THEN 1 ELSE 0 END) AS TotalDeclarations
                        FROM 
                            FilteredDefects fd
                        LEFT JOIN TB_R_VEHICLE AS veh
                            ON fd.PK_ID_VEHICLE = veh.PK_ID
                        LEFT JOIN TB_R_SUBASSEMBLY AS subassy
                            ON fd.PK_ID_SUBASSEMBLY = subassy.PK_ID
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
                            AND ((@ISSUBASSY = 0 AND veh.IS_VEHICLE_IN_QI = 0 AND fd.PK_ID_VEHICLE IS NOT NULL)
                                 OR (@ISSUBASSY = 1 AND subassy.IS_VEHICLE_IN_QI = 0 AND fd.PK_ID_SUBASSEMBLY IS NOT NULL));
                        ";

                    SqlQuery = @"DECLARE @LineID NUMERIC(18, 0), 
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
                        vehDefectH.PK_ID_SUBASSEMBLY,
                        vehDefectH.PK_ID_DEFECT_RANK,
                        vehDefectH.INSPECTION_CHECK_ITEM,
                        vehDefectH.ABNORMILITY_CONDITION,
                        veh.IS_VEHICLE_IN_QI
                    FROM 
                        TB_R_VEH_DEFECT_H AS vehDefectH
                    LEFT JOIN TB_R_VEHICLE AS veh 
                        ON vehDefectH.PK_ID_VEHICLE = veh.PK_ID
                    LEFT JOIN TB_R_SUBASSEMBLY AS subassy 
                        ON vehDefectH.PK_ID_SUBASSEMBLY = subassy.PK_ID
                    WHERE 
                        vehDefectH.IS_CLOSED = 0 
                        AND (
                            (@ISSUBASSY = 0 AND veh.IS_VEHICLE_IN_QI = 0 AND vehDefectH.PK_ID_VEHICLE IS NOT NULL)
                            OR (@ISSUBASSY = 1 AND subassy.IS_VEHICLE_IN_QI = 0 AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL)
                        )
                        AND vehDefectH.DECLARATION_TYPE IN (1,2,3,4,9)
                        AND (
                            (@ProcessID != 0 AND vehDefectH.PK_ID_PROCESS = @ProcessID)
                            OR (@LineID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                SELECT PK_ID 
                                FROM TB_M_PROCESS_MASTER 
                                WHERE PK_ID_LINE = @LineID 
                                AND (@IsInspectionProcess = 0 OR PROCESS_CATEGORY = 'Inspection Process')
                            ))
                            OR (@GroupID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                SELECT PK_ID_PROCESS 
                                FROM TB_M_PROCESS_GROUP_MAP 
                                WHERE PK_ID_GROUP = @GroupID
                            ))
                        )
                 ),

                 DefectsWithFeedback AS (
                    SELECT
                        fd.PK_ID_VEH_DEFECT_H,
                        fd.PK_ID_DEFECT_RANK,
                        feedback.PK_ID_CHECK_ITEM AS IsFeedbackPresent
                    FROM 
                        FilteredDefects fd
                    LEFT JOIN TB_M_PROCESS_AB_COND_MAP AS feedback
                        ON fd.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM
                        AND fd.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION
                        AND feedback.PK_ID_DIVISION = @SelectedDivId
                        AND feedback.IS_ACTIVE = 1
                        AND feedback.IS_MAPPED = 1
                    LEFT JOIN TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
                        ON fd.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
                        AND fd.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
                        AND specMap.PK_ID_DIVISION = @SelectedDivId
                        AND specMap.IS_ACTIVE = 1
                        AND specMap.IS_MAPPED = 1
                    WHERE 
                        feedback.PK_ID_CHECK_ITEM IS NOT NULL 
                        OR specMap.PK_ID_SPEC_CHECK_ITEM IS NOT NULL 
                        OR (feedback.PK_ID_CHECK_ITEM IS NULL 
                            AND specMap.PK_ID_SPEC_CHECK_ITEM IS NULL 
                            AND fd.PK_ID_DEFECT_RESP_SHOP = @SelectedShopId)
                 )

                 SELECT 
                    rankMaster.DEFECT_RANK_NAME,
                    ISNULL(COUNT(DISTINCT df.PK_ID_VEH_DEFECT_H), 0) AS TOTAL_DEFECTS
                 FROM 
                    TB_M_DEFECT_RANK_MASTER AS rankMaster
                 LEFT JOIN DefectsWithFeedback df
                    ON rankMaster.PK_ID = df.PK_ID_DEFECT_RANK
                 GROUP BY 
                    rankMaster.DEFECT_RANK_NAME,
                    rankMaster.DISPLAY_SEQUENCE
                 ORDER BY 
                    rankMaster.DISPLAY_SEQUENCE;";
                }


                log.Info("Start : GetVehicleInspectionSummary Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                sParamValues = new List<string>();
                sParamValues.Add(ip.lineID.ToString());
                sParamValues.Add(ip.processID.ToString());
                sParamValues.Add(ip.groupID.ToString());
                sParamValues.Add(ip.userShopID.ToString());
                sParamValues.Add(ip.userDivID.ToString());
                sParamValues.Add(ip.selectedDivID.ToString());
                sParamValues.Add(ip.selectedShopID.ToString());
                sParamValues.Add(ip.IsSubAssy == false ? "0":"1");
                sParamValues.Add(ip.isInspectionProcess.ToString());


                tmpdtTable = new DataTable();
                SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                dtRank = new DataTable();
                SqlQuery = string.Format(SqlQuery, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dtRank);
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
                        int VehicleCount = 0, TotalDefectsCount = 0, TotalDecalarationCount = 0;
                       
                        int.TryParse(row["TotalDistinctVehicles"].ToString(), out VehicleCount);
                        int.TryParse(row["TotalDefects"].ToString(), out TotalDefectsCount);
                        int.TryParse(row["TotalDeclarations"].ToString(), out TotalDecalarationCount);
                        op.TotalDeclaration = TotalDecalarationCount;
                        op.TotalVehiclesCount = VehicleCount;
                        op.TotalDefectsCount = TotalDefectsCount;

                    }

                }
                if(dtRank.Rows != null && dtRank.Rows.Count > 0)
                {
                    tB_M_RANK_SUMMARY = new List<TB_M_RANK_SUMMARY>();

                    foreach (DataRow row in dtRank.Rows)
                    {
                        int TotalRankDefects = 0;

                        int.TryParse(row["TOTAL_DEFECTS"].ToString(), out TotalRankDefects);

                        rANK_SUMMARY = new TB_M_RANK_SUMMARY();
                        rANK_SUMMARY.DEFECT_COUNT = TotalRankDefects;
                        rANK_SUMMARY.RANK_NAME =  row["DEFECT_RANK_NAME"].ToString();
                        tB_M_RANK_SUMMARY.Add(rANK_SUMMARY);

                    }

                }

                op.tB_M_RANK_SUMMARY = tB_M_RANK_SUMMARY;           
                log.Info("Defects count: " + QuerLists.Count);
                log.Info("End : PostAddedDefectDetails Execute query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);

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
