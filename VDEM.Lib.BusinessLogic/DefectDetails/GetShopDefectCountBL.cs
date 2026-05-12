using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShopDefectCount;
using VDEM.Lib.Database;
using System.Data;

namespace VDEM.Lib.BusinessLogic.DefectDetails
{
    public class GetShopDefectCountBL : BusinessLogicBC
    {
        public GetShopDefectCountBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>

        public int GetShopDefectCount(ref GetShopDefectCountIP ip, ref GetShopDefectCountOP op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            DataTable tmpdtTable = new DataTable();
            TB_M_SHOP_DEFECT_COUNT sHOP_DEFECT_COUNT = new TB_M_SHOP_DEFECT_COUNT();
            List<TB_M_SHOP_DEFECT_COUNT> tB_M_SHOP_DEFECT_COUNT = new List<TB_M_SHOP_DEFECT_COUNT>();
            if (ip.userDivID != 0 && ip.userShopID != 0 && (ip.OnShopSelected == true || ip.ByShopSelected == true))
            {
                if (ip.OnShopSelected)
                {
                    SqlQueryTemplate = @"
                                        DECLARE @LineID NUMERIC(18,0)
                                        DECLARE @ProcessID NUMERIC(18,0)
                                        DECLARE @GroupID NUMERIC(18,0)
                                        DECLARE @PK_ID_USER_SHOP NUMERIC(18,0)
                                        DECLARE @PK_ID_USER_DIV NUMERIC(18,0)
                                        DECLARE @ISSUBASSEMBLY BIT

                                        SET @LineID = {0}
                                        SET @ProcessID = {1}
                                        SET @GroupID = {2}
                                        SET @PK_ID_USER_SHOP = {3}
                                        SET @PK_ID_USER_DIV = {4}
                                        SET @ISSUBASSEMBLY = {5};


                                        WITH DefectDetails AS (
                                        SELECT DISTINCT
                                        vehDefectH.PK_ID as PK_ID_VEH_DEFECT_H,  
                                        vehDefectH.PK_ID_DEFECT_PROIRITY, 
                                        vehDefectH.DEFECT_DESCRIPTION, 
                                        vehDefectH.INSPECTION_CHECK_ITEM,                
                                        vehDefectH.ABNORMILITY_CONDITION,       
                                        vehDefectH.DECLARATION_TYPE, 
                                        vehDefectH.PK_ID_VEHICLE,
					                    vehDefectH.PK_ID_SUBASSEMBLY,     
                                        vehicle.BODY_NO,             
                                        vehicle.VIN,
                                        processMaster.PK_ID_DIVISION AS Division_ID
                                        FROM 
                                        TB_R_VEH_DEFECT_H AS vehDefectH
                                        LEFT JOIN 
                                        TB_R_VEHICLE AS vehicle 
					                     ON vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID
                                       LEFT JOIN TB_R_SUBASSEMBLY AS subassy
                                        ON vehDefectH.PK_ID_SUBASSEMBLY = subassy.PK_ID
                                       
                                        LEFT JOIN 
                                            TB_M_PROCESS_AB_COND_MAP AS feedback 
                                            ON vehDefectH.PK_ID_CHECKITEM = feedback.PK_ID_CHECK_ITEM 
                                            AND vehDefectH.PK_ID_CONDITION = feedback.PK_ID_ABNORMAL_CONDITION 
                                            AND feedback.IS_ACTIVE = 1                               
                                        LEFT JOIN 
                                            TB_M_PROCESS_SPEC_CONDITION_MAP AS specMap
                                            ON vehDefectH.PK_ID_CHECKITEM = specMap.PK_ID_SPEC_CHECK_ITEM
                                            AND vehDefectH.PK_ID_CONDITION = specMap.PK_ID_SPEC_CONDITION
                                            AND specMap.IS_ACTIVE = 1
                                        LEFT JOIN 
                                            TB_M_PROCESS_MASTER AS processMaster
                                            ON vehDefectH.PK_ID_PROCESS = processMaster.PK_ID
                                         WHERE 
                                            vehDefectH.IS_CLOSED = 0 
                                         AND vehDefectH.Declaration_Type IN (1, 2, 3, 4,9)
                                         AND((@ISSUBASSEMBLY = 0 AND vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID AND vehDefectH.PK_ID_VEHICLE IS NOT NULL) OR (@ISSUBASSEMBLY = 1 AND vehDefectH.PK_ID_SUBASSEMBLY =subassy.PK_ID AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL ))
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
                                        vehDefectH.Declaration_Type IN (3, 4,9)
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
                                                -- Check if PK_ID_DEFECT_RESP_PROCESS is not null and matches @ProcessID
                                                ((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NOT NULL 
                                                 AND @GroupID != 0 )
                                                 AND vehDefectH.PK_ID_DEFECT_RESP_PROCESS in (
                                                SELECT PK_ID_PROCESS
                                                FROM TB_M_PROCESS_GROUP_MAP
                                                WHERE PK_ID_GROUP = @GroupID
                                            ))
					                        OR

                                                -- Check if PK_ID_DEFECT_RESP_PROCESS is not null and matches @ProcessID
                                                (((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS  NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0 ) AND vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND vehDefectH.PK_ID_DEFECT_RESP_LINE <> 0
                                                 AND @ProcessID != 0 )
                                                 AND vehDefectH.PK_ID_DEFECT_RESP_LINE = (select PK_ID_LINE from TB_M_PROCESS_MASTER where PK_ID = @ProcessID ))
						                         OR
						                         (((vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS  NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0 ) AND vehDefectH.PK_ID_DEFECT_RESP_LINE IS NOT NULL AND vehDefectH.PK_ID_DEFECT_RESP_LINE <> 0
                                                 AND @GroupID != 0 )
                                                 AND vehDefectH.PK_ID_DEFECT_RESP_LINE = (select PK_ID_LINE from TB_M_GROUP_MASTER where PK_ID = @GroupID ))
                                        OR
                                        -- If both PK_ID_DEFECT_RESP_LINE and PK_ID_DEFECT_RESP_PROCESS are null, include the defect
                                        ((vehDefectH.PK_ID_DEFECT_RESP_LINE IS NULL OR vehDefectH.PK_ID_DEFECT_RESP_LINE = 0) AND (vehDefectH.PK_ID_DEFECT_RESP_PROCESS IS NULL OR vehDefectH.PK_ID_DEFECT_RESP_PROCESS = 0) AND
                                        vehDefectH.PK_ID_DEFECT_RESP_SHOP IS NOT NULL AND vehDefectH.PK_ID_DEFECT_RESP_SHOP = @PK_ID_USER_SHOP)
                                        )
                                        )
                                        )
                                    )
                                )
                        )
                        SELECT 
                            divMaster.PK_ID AS PK_ID_DIVISION,
                            defRespMaster.PK_ID AS PK_ID_DEFECT_RESP,
                            defRespMaster.DEFECT_RESP_SHOP_NAME,
                            COUNT(defDetails.PK_ID_VEH_DEFECT_H) AS Total_Defect_Count
                        FROM 
                            TB_M_DIVISION_MASTER AS divMaster
                        JOIN 
                            TB_M_DEFECT_RESP_MASTER AS defRespMaster
                            ON divMaster.PK_ID_DEFECT_RESP_SHOP = defRespMaster.PK_ID
                        LEFT JOIN 
                            DefectDetails AS defDetails
                            ON divMaster.PK_ID = defDetails.Division_ID
                        WHERE divMaster.IS_ACTIVE = 1
                        GROUP BY 
                            divMaster.PK_ID,
                            defRespMaster.PK_ID,
                            defRespMaster.DEFECT_RESP_SHOP_NAME
                        ORDER BY 
                        Total_Defect_Count desc
                          ";
                }
                else if (ip.ByShopSelected)
                {
                    SqlQueryTemplate = @"DECLARE @LineID NUMERIC(18, 0), 
                        @ProcessID NUMERIC(18, 0), 
                        @GroupID NUMERIC(18, 0),
                        @UserDivId NUMERIC(18, 0), 
                        @UserShopId NUMERIC(18, 0),
                        @ISSUBASSY BIT,
                        @IsInspectionProcess BIT;

                -- Example input values
                SET @LineID = {0};
                SET @ProcessID = {1};
                SET @GroupID = {2};
                SET @UserShopId = {3};
                SET @UserDivId = {4};
                SET @ISSUBASSY = {5};
                SET @IsInspectionProcess = {6};     

                -- Step 1: Filter relevant defects
                WITH FilteredDefects AS (
                    SELECT 
                        vehDefectH.PK_ID,
                        vehDefectH.PK_ID_CHECKITEM,                
                        vehDefectH.PK_ID_CONDITION,       
                        vehDefectH.PK_ID_PROCESS,
                        vehDefectH.PK_ID_DEFECT_RESP_SHOP,
                        vehDefectH.PK_ID_VEHICLE,
                        vehDefectH.PK_ID_SUBASSEMBLY,
                        vehDefectH.IS_CLOSED
                    FROM 
                        TB_R_VEH_DEFECT_H AS vehDefectH
                    LEFT JOIN TB_R_VEHICLE AS vehicle 
                        ON vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID
                    LEFT JOIN TB_R_SUBASSEMBLY AS subassy
                        ON vehDefectH.PK_ID_SUBASSEMBLY = subassy.PK_ID
                    WHERE 
                        vehDefectH.IS_CLOSED = 0
                        AND (
                            (@ISSUBASSY = 0 AND vehDefectH.PK_ID_VEHICLE = vehicle.PK_ID AND vehDefectH.PK_ID_VEHICLE IS NOT NULL)
                            OR
                            (@ISSUBASSY = 1 AND vehDefectH.PK_ID_SUBASSEMBLY = subassy.PK_ID AND vehDefectH.PK_ID_SUBASSEMBLY IS NOT NULL)
                        )
                        AND DECLARATION_TYPE IN (1, 2, 3, 4, 9)
                        AND (
                            (@ProcessID != 0 AND vehDefectH.PK_ID_PROCESS = @ProcessID)
                            OR
                            (@LineID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                SELECT PK_ID FROM TB_M_PROCESS_MASTER WHERE PK_ID_LINE = @LineID
                            ))
                            OR
                            (@GroupID != 0 AND vehDefectH.PK_ID_PROCESS IN (
                                SELECT PK_ID_PROCESS FROM TB_M_PROCESS_GROUP_MAP WHERE PK_ID_GROUP = @GroupID
                            ))
                        )
                        AND (
                            @IsInspectionProcess = 0
                            OR vehDefectH.PK_ID_PROCESS IN (
                                SELECT PK_ID 
                                FROM TB_M_PROCESS_MASTER 
                                WHERE PROCESS_CATEGORY = 'Inspection Process'
                            )
                        )
                ),

                -- Step 2: Classify all relevant defects into feedback and non-feedback
                RelevantDefects AS (
                    SELECT fd.PK_ID, fd.PK_ID_DEFECT_RESP_SHOP, fb.PK_ID_DIVISION
                    FROM FilteredDefects fd
                    JOIN TB_M_PROCESS_AB_COND_MAP fb
                        ON fd.PK_ID_CHECKITEM = fb.PK_ID_CHECK_ITEM
                        AND fd.PK_ID_CONDITION = fb.PK_ID_ABNORMAL_CONDITION
                    WHERE fb.IS_ACTIVE = 1 AND fb.IS_MAPPED = 1

                    UNION

                    SELECT fd.PK_ID, fd.PK_ID_DEFECT_RESP_SHOP, sp.PK_ID_DIVISION
                    FROM FilteredDefects fd
                    JOIN TB_M_PROCESS_SPEC_CONDITION_MAP sp
                        ON fd.PK_ID_CHECKITEM = sp.PK_ID_SPEC_CHECK_ITEM
                        AND fd.PK_ID_CONDITION = sp.PK_ID_SPEC_CONDITION
                    WHERE sp.IS_ACTIVE = 1 AND sp.IS_MAPPED = 1

                    UNION

                    SELECT fd.PK_ID, fd.PK_ID_DEFECT_RESP_SHOP, div.PK_ID AS PK_ID_DIVISION
                    FROM FilteredDefects fd
                    JOIN TB_M_DIVISION_MASTER div
                        ON fd.PK_ID_DEFECT_RESP_SHOP = div.PK_ID_DEFECT_RESP_SHOP
                    WHERE div.IS_ACTIVE = 1
                )

                -- Step 3: Final output
                SELECT 
                    div.PK_ID AS PK_ID_DIVISION,
                    dr.DEFECT_RESP_SHOP_NAME,
                    dr.PK_ID AS PK_ID_DEFECT_RESP,
                    COUNT(rd.PK_ID) AS Total_Defect_Count
                FROM 
                    TB_M_DIVISION_MASTER div
                JOIN TB_M_DEFECT_RESP_MASTER dr
                    ON div.PK_ID_DEFECT_RESP_SHOP = dr.PK_ID
                LEFT JOIN RelevantDefects rd
                    ON rd.PK_ID_DIVISION = div.PK_ID
                WHERE 
                    div.IS_ACTIVE = 1
                GROUP BY 
                    div.PK_ID,
                    dr.DEFECT_RESP_SHOP_NAME,
                    dr.PK_ID
                ORDER BY 
                    Total_Defect_Count DESC;";
                }

                log.Info("Start : GetDefectSummaryDetails Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                sParamValues = new List<string>();
                sParamValues.Add(ip.lineID.ToString());
                sParamValues.Add(ip.processID.ToString());

                sParamValues.Add(ip.groupID.ToString());
                sParamValues.Add(ip.userShopID.ToString());
                sParamValues.Add(ip.userDivID.ToString());
               
                sParamValues.Add(ip.IsSubAssy ? "1" : "0");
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
                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {

                    foreach (DataRow row in tmpdtTable.Rows)
                    {
                        int DivisionId = 0, ShopId = 0, Total_Defect_Count = 0;
                        int.TryParse(row["PK_ID_DIVISION"].ToString(), out DivisionId);
                        int.TryParse(row["PK_ID_DEFECT_RESP"].ToString(), out ShopId);
                        int.TryParse(row["Total_Defect_Count"].ToString(), out Total_Defect_Count);

                        sHOP_DEFECT_COUNT = new TB_M_SHOP_DEFECT_COUNT();
                        sHOP_DEFECT_COUNT.PK_ID_DIVISION = DivisionId;
                        sHOP_DEFECT_COUNT.PK_ID_DEFECT_RESP = ShopId;
                        sHOP_DEFECT_COUNT.DEFECT_COUNT = Total_Defect_Count;
                        sHOP_DEFECT_COUNT.SHOP_NAME = row["DEFECT_RESP_SHOP_NAME"].ToString();
                        tB_M_SHOP_DEFECT_COUNT.Add(sHOP_DEFECT_COUNT);
                    }

                }

                op.tB_M_SHOP_DEFECT_COUNT = tB_M_SHOP_DEFECT_COUNT;
                op.isAPIResponseValid = true;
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
