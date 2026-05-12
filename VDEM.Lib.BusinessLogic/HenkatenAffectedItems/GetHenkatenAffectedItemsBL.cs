using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenAffectedDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenAffectedItems
{
    public class GetHenkatenAffectedItemsBL : BusinessLogicBC
    {
        public GetHenkatenAffectedItemsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>-
        /// Retrieves Henkaten affected details based on the input parameter.
        /// </summary>
        /// <param name="ip">Input parameters for fetching Henkaten affected vehicle details.</param>
        /// <param name="op">Output object containing fetched data.</param>
        /// <returns>Execution status: 1 for success, negative values for errors.</returns>
        public int GetHenkatenAffectedItems(ref GetHenkatenAffectedItemsIP ip, ref GetHenkatenAffectedItemsOP op)
        {

            whereCondition = " WHERE HV.IS_ACTIVE = 1  AND HD.PK_ID IN " +
                "(SELECT PK_ID_HENKATEN FROM TB_R_HENKATEN_VEHICLE_MAP WHERE IS_ACTIVE = 1 and PK_ID_VEHICLE = " + ip.PK_ID_VEHICLE + ")";

            string SqlQuery = @"
                SELECT
                HD.PK_ID,
                HD.HENKATEN_REG_NO,
                HD.HENKATEN_DESCRIPTION,
                DM.DIVISION_CODE,
                LM.LINE_NAME,
                PM.PROCESS_NAME,
                HC.HENKATHEN_CATEGORY_NAME,
                MHC.HENKATHEN_CONDITION_NAME,
                HD.HENKATEN_ACTION,
                RV.VIN AS START_VIN,
                SM.SHIFT_NAME AS START_SHIFT,
                HD.CREATED_BY,
                HD.CREATED_DATE,
                VRV.VIN AS END_VIN,
                MSM.SHIFT_NAME AS END_SHIFT,
                -- HD.START_PK_ID_SUB_ASSY,
                -- HD.END_PK_ID_SUB_ASSY,
                HD.UPDATE_BY,
                HD.UPDATEDATE,
                -- HD.PK_ID_DEFINED_HENKATHEN,
                -- HD.HENKATHEN_NAME,
                -- HD.IS_HENKATEN_COMPLETED,
                COUNT(HV.PK_ID_VEHICLE) AS TOTAL_VEHICLE_REGISTERED,
                COUNT(CASE WHEN HV.KAKU_STATUS = 1 THEN 1 END) AS TOTAL_VEHICLE_KAKU,
                CASE 
                    WHEN HD.IS_HENKATEN_COMPLETED = 1 THEN 'Completed' 
                    ELSE 'In Progress' 
                END AS HENKATEN_STATUS
            FROM 
                TB_R_HENKATEN_DETAILS HD
            LEFT JOIN 
                TB_R_HENKATEN_VEHICLE_MAP HV 
                ON HV.PK_ID_HENKATEN = HD.PK_ID
            LEFT JOIN 
                TB_M_USER_MASTER UM 
                ON UM.USER_ID = HD.UPDATE_BY
            LEFT JOIN TB_M_SHIFT_MASTER MSM ON MSM.PK_ID=UM.PK_ID_SHIFT
            LEFT JOIN 
                VW_R_VEHICLE RV 
                ON RV.PK_ID = HD.START_PK_ID_VEHICLE
            LEFT JOIN 
                VW_R_VEHICLE VRV 
                ON VRV.PK_ID = HD.END_PK_ID_VEHICLE
	            LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID = HD.PK_ID_DIVISION
	            LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = HD. PK_ID_LINE
	            LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = HD.PK_ID_PROCESS
	            LEFT JOIN TB_M_HENKATHEN_CATEGORY HC ON HC.PK_ID=HD.PK_ID_HENKATEN_CATEGORY
	            LEFT JOIN TB_M_HENKATHEN_CONDITION MHC ON MHC.PK_ID=HD.PK_ID_HENKATEN_CONDITION
	            LEFT JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID=HD.PK_ID_SHIFT"
                + whereCondition +
                @" GROUP BY 
                    HD.PK_ID,
                    HD.HENKATEN_REG_NO,
                    HD.HENKATEN_DESCRIPTION,
                    DM.DIVISION_CODE,
                    LM.LINE_NAME,
                    PM.PROCESS_NAME,
                    HC.HENKATHEN_CATEGORY_NAME,
                    MHC.HENKATHEN_CONDITION_NAME,
                    HD.HENKATEN_ACTION,
                    RV.VIN,
                    SM.SHIFT_NAME,
                    HD.CREATED_BY,
                    HD.CREATED_DATE,
                    VRV.VIN,
                    MSM.SHIFT_NAME,
                    HD.UPDATE_BY,
                    HD.UPDATEDATE,
                    HD.IS_HENKATEN_COMPLETED;";

            // Execute the query
            DataTable tmpHenkatenAffected = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpHenkatenAffected);

            // Handle errors
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            // Populate the result
            if (tmpHenkatenAffected.Rows.Count > 0)
            {
                foreach (DataRow row in tmpHenkatenAffected.Rows)
                {
                    AFFECTED_HENAKTEN_DETAILS tmpkt = new AFFECTED_HENAKTEN_DETAILS
                    {
                        HENKATEN_ID = row["PK_ID"] != DBNull.Value ? row["PK_ID"].ToString() : string.Empty,
                        HENKATEN_REG_NO = row["HENKATEN_REG_NO"].ToString(),
                        HENKATEN_DESCRIPTION = row["HENKATEN_DESCRIPTION"].ToString(),
                        DIVISION_CODE = row["DIVISION_CODE"] != DBNull.Value ? row["DIVISION_CODE"].ToString() : string.Empty,
                        LINE_NAME = row["LINE_NAME"] != DBNull.Value ? row["LINE_NAME"].ToString() : string.Empty,
                        PROCESS_NAME = row["PROCESS_NAME"] != DBNull.Value ? row["PROCESS_NAME"].ToString() : string.Empty,
                        HENKATHEN_CATEGORY_NAME = row["HENKATHEN_CATEGORY_NAME"] != DBNull.Value ? row["HENKATHEN_CATEGORY_NAME"].ToString() : string.Empty,
                        HENKATHEN_CONDITION_NAME = row["HENKATHEN_CONDITION_NAME"] != DBNull.Value ? row["HENKATHEN_CONDITION_NAME"].ToString() : string.Empty,
                        HENKATEN_ACTION = row["HENKATEN_ACTION"] != DBNull.Value ? row["HENKATEN_ACTION"].ToString() : string.Empty,
                        START_VIN = row["START_VIN"] != DBNull.Value ? row["START_VIN"].ToString() : string.Empty,
                        START_SHIFT = row["START_SHIFT"] != DBNull.Value ? row["START_SHIFT"].ToString() : string.Empty,
                        CREATED_BY = row["CREATED_BY"].ToString(),
                        CREATED_DATE = row["CREATED_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATED_DATE"]) : null,
                        END_VIN = row["END_VIN"] != DBNull.Value ? row["END_VIN"].ToString() : string.Empty,
                        END_SHIFT = row["END_SHIFT"] != DBNull.Value ? row["END_SHIFT"].ToString() : string.Empty,
                        UPDATE_BY = row["UPDATE_BY"] != DBNull.Value ? row["UPDATE_BY"].ToString() : string.Empty,
                        UPDATEDATE = row["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATEDATE"]) : null,
                        TOTAL_VEHICLE_REGISTERED = row["TOTAL_VEHICLE_REGISTERED"] != DBNull.Value ? Convert.ToDecimal(row["TOTAL_VEHICLE_REGISTERED"]) : 0,
                        TOTAL_VEHICLE_KAKU = row["TOTAL_VEHICLE_KAKU"] != DBNull.Value ? Convert.ToDecimal(row["TOTAL_VEHICLE_KAKU"]) : 0,
                        HENKATEN_STATUS = row["HENKATEN_STATUS"] != DBNull.Value ? row["HENKATEN_STATUS"].ToString() : string.Empty,

                    };

                    op.affectedHenkatenDetails.Add(tmpkt);
                }
            }

            string SqlQueryCritical = @"DECLARE @PK_ID_VEHICLE INT = " + ip.PK_ID_VEHICLE +
                                @";  
                                With sfxDetails as(
                                  select 
                                    PK_ID_MODEL 
                                  from 
                                    TB_M_SUFFIX_MASTER 
                                  where 
                                    PK_ID = (
                                      SELECT 
                                        TOP 1 PK_ID_SUFFIX 
                                      FROM 
                                        TB_R_HENKATEN_VEHICLE_MAP 
                                      WHERE 
                                        PK_ID_VEHICLE = @PK_ID_VEHICLE
                                    )
                                ), 
                                SpecCheckItem AS(
                                  --Get the check item from the spec checklist master(only for spec items)
                                  SELECT 
                                    PK_ID, 
                                    SPEC_CHECK_ITEM_NAME 
                                  FROM 
                                    TB_M_SPEC_CHECKLIST_MASTER cm 
                                    INNER JOIN sfxDetails sfx ON cm.PK_ID_MODEL_CODE = sfx.PK_ID_MODEL
                                ), 
                                InspCheckItem AS(
                                  SELECT 
                                    PK_ID, 
                                    VEHICLE_INSPECTION_CHECK_ITEM 
                                  FROM 
                                    TB_M_INSP_CHECKITEM ici 
                                    INNER JOIN sfxDetails SFX ON ici.PK_ID_MODEL_CODE = SFX.PK_ID_MODEL
                                ), 
                                DefectHistory AS(
                                  SELECT 
                                    DH.PK_ID, 
                                    DH.PK_ID_PROCESS, 
                                    DH.PK_ID_CHECKITEM, 
                                    DH.PK_ID_CHEKITEM_GR_ABR_CON, 
                                    DH.DECLARATION_TYPE, 
                                    DH.IS_CLOSED,
                                    dh.ABNORMILITY_CONDITION,
                                    DH.PK_ID_SELECTED_SPEC_CON
                                  FROM 
                                    VW_R_VEH_DEFECT_H DH 
                                  WHERE 
                                    PK_ID_VEHICLE = @PK_ID_VEHICLE
                                ), 
                                DefectDetails AS (
                                  SELECT 
                                    outerVD.PK_ID_VEH_DEFECT, 
                                    outerVD.REINSPECTION_DECISION 
                                  FROM 
                                    VW_R_VEH_DEFECT_D outerVD 
                                    INNER JOIN VW_R_VEH_DEFECT_H vh ON vh.PK_ID = outerVD.PK_ID_VEH_DEFECT 
                                  WHERE 
                                    outerVD.PK_ID = (
                                      SELECT 
                                        MAX(innerVD.PK_ID) 
                                      FROM 
                                        VW_R_VEH_DEFECT_D innerVD 
                                      WHERE 
                                        innerVD.PK_ID_VEH_DEFECT = outerVD.PK_ID_VEH_DEFECT
                                    ) 
                                    AND vh.PK_ID_VEHICLE = @PK_ID_VEHICLE
                                ) --Main Query
                                SELECT 
                                  HD.HENKATEN_REG_NO, 
                                  DM.DIVISION_CODE, 
                                  PM.PROCESS_NAME, 
                                  --Select check item name based on spec item or regular inspection item
                                  CASE WHEN CI.IS_SPEC_ITEM = 0 THEN ICI.VEHICLE_INSPECTION_CHECK_ITEM ELSE SCM.SPEC_CHECK_ITEM_NAME END AS PK_ID_CHECKITEM, 
                                  --Derived check item name
                                  --AC.ABNORMAL_CONDITION_NAME, 
                                    CASE WHEN CI.IS_SPEC_ITEM = 0 then AC.ABNORMAL_CONDITION_NAME 
								    ELSE 
								        CASE WHEN DH.PK_ID IS NOT NULL THEN COALESCE(dh.ABNORMILITY_CONDITION,'') + CASE 
																			 WHEN msc.AB_CONDITION IS NOT NULL THEN ' (' + msc.AB_CONDITION + ')'
																		ELSE '' END
									    ELSE NULL
									    END  
							        END AS ABNORMAL_CONDITION_NAME, 
                                  --Conditional inspector details
                                  CI.INSPECTED_BY AS INSPECTED_BY, 
                                  CI.INSPECTED_DATE AS INSPECTED_DATE, 
                                  (
                                    SELECT 
                                      SM.SHIFT_NAME 
                                    FROM 
                                      TB_M_CALENDER_MASTER CM 
                                      JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT 
                                    WHERE 
                                      CI.INSPECTED_DATE >= FROM_DATE 
                                      AND CI.INSPECTED_DATE <= TO_DATE 
                                      AND PK_ID_SHIFT_TIMING = (
                                        SELECT 
                                          PK_ID 
                                        FROM 
                                          TB_M_SHIFT_TIMING_MASTER 
                                        WHERE 
                                          Convert(Time, CI.INSPECTED_DATE) >= FROM_TIME 
                                          AND Convert(Time, CI.INSPECTED_DATE) <= TO_TIME 
                                          AND SHIFT_YEAR = YEAR(CI.INSPECTED_DATE)
                                      )
                                  ) as INSPECTED_SHIFT, 
                                  --Defect - related fields
                                  CASE WHEN DH.PK_ID IS NOT NULL THEN 'YES' -- Defect record exists in header
                                  WHEN ISNULL(CI.INSPECTED_BY, '') <> '' THEN 'NO' ELSE '' END AS DEFECT, 
                                  CASE WHEN DH.PK_ID IS NOT NULL 
                                  AND VD.REINSPECTION_DECISION IS NOT NULL THEN VD.REINSPECTION_DECISION WHEN DH.PK_ID IS NOT NULL 
                                  AND VD.REINSPECTION_DECISION IS NULL THEN 'Start Inspection' WHEN ISNULL(CI.INSPECTED_BY, '') <> '' THEN 'No Defect' ELSE '' END AS INSPECTION_STATUS 
                                FROM 
                                  TB_R_CRITICAL_CHECKITEMS CI -- Joining with the latest scan history for vehicle inspection details
                                  LEFT JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = CI.PK_ID_DIVISION 
                                  LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = CI.PK_ID_PROCESS 
                                  LEFT JOIN InspCheckItem ICI ON CI.PK_ID_CHECKITEM = ICI.PK_ID 
                                  AND CI.IS_SPEC_ITEM = 0 
                                  LEFT JOIN SpecCheckItem SCM ON CI.PK_ID_CHECKITEM = SCM.PK_ID 
                                  AND CI.IS_SPEC_ITEM = 1 
                                  LEFT JOIN DefectHistory DH ON CI.PK_ID_PROCESS = DH.PK_ID_PROCESS 
                                  AND CI.PK_ID_CHECKITEM = DH.PK_ID_CHECKITEM 
                                  AND(
                                    (
                                      CI.IS_SPEC_ITEM = 0 
                                      AND DH.DECLARATION_TYPE = 1 
                                      AND CI.PK_ID_CHEKITEM_GR_ABR_CON = DH.PK_ID_CHEKITEM_GR_ABR_CON
                                    ) 
                                    OR (
                                      CI.IS_SPEC_ITEM = 1 
                                      AND DH.DECLARATION_TYPE = 2
                                    )
                                  ) 
                                  LEFT JOIN TB_M_SPEC_CONDITION msc on msc.PK_ID = DH.PK_ID_SELECTED_SPEC_CON
                                  LEFT JOIN DefectDetails VD ON VD.PK_ID_VEH_DEFECT = DH.PK_ID 
                                  LEFT JOIN TB_R_HENKATEN_DETAILS HD ON HD.PK_ID = CI.PK_ID_HENKATEN 
                                  LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON AC.PK_ID = CI.PK_ID_ABNORMAL_CONDITION 
                                  LEFT JOIN TB_M_USER_MASTER UM ON UM.USER_ID = CI.INSPECTED_BY 
                                  LEFT JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = UM.PK_ID_SHIFT -- Filter by vehicle ID and active flag
                                WHERE 
                                  CI.IS_ACTIVE = 1 
                                  AND CI.PK_ID_VEHICLE = @PK_ID_VEHICLE 
                                  AND CI.PK_ID_HENKATEN>0
                                ORDER BY 
                                  HD.HENKATEN_REG_NO, 
                                  DM.DIVISION_CODE, 
                                  PM.PROCESS_NAME, 
                                  CI.IS_SPEC_ITEM";

            // Execute the query
            DataTable tmpHenkatenCritical = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryCritical, ref tmpHenkatenCritical);

            // Handle errors
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            // Populate the result
            if (tmpHenkatenCritical.Rows.Count > 0)
            {
                foreach (DataRow row in tmpHenkatenCritical.Rows)
                {
                    HENKATEN_CRITICAL_CHECK_ITEMS tmpHk = new HENKATEN_CRITICAL_CHECK_ITEMS
                    {
                        
                        HENKATEN_REG_NO = row["HENKATEN_REG_NO"] != DBNull.Value ? row["HENKATEN_REG_NO"].ToString() : string.Empty,
                        DIVISION_CODE = row["DIVISION_CODE"] != DBNull.Value ? row["DIVISION_CODE"].ToString() : string.Empty,
                        PROCESS_NAME = row["PROCESS_NAME"] != DBNull.Value ? row["PROCESS_NAME"].ToString() : string.Empty,
                        CRITICAL_CHECK_SPEC_ITEM = row["PK_ID_CHECKITEM"] != DBNull.Value ? row["PK_ID_CHECKITEM"].ToString() : string.Empty,
                        ABNORMAL_CONDITION_NAME = row["ABNORMAL_CONDITION_NAME"] != DBNull.Value ? row["ABNORMAL_CONDITION_NAME"].ToString() : string.Empty,
                        INSPECTED_BY = row["INSPECTED_BY"] != DBNull.Value ? row["INSPECTED_BY"].ToString() : string.Empty,
                        INSPECTED_DATE = row["INSPECTED_DATE"] != DBNull.Value ? Convert.ToDateTime(row["INSPECTED_DATE"]) : null,
                        INSPECTED_SHIFT = row["INSPECTED_SHIFT"] != DBNull.Value ? row["INSPECTED_SHIFT"].ToString() : string.Empty,
                        DEFECT = row["DEFECT"] != DBNull.Value ? row["DEFECT"].ToString() : string.Empty,
                        INSPECTION_STATUS = row["INSPECTION_STATUS"] != DBNull.Value ? row["INSPECTION_STATUS"].ToString() : string.Empty
                    };
                    op.henkatenCriticalCheckItemsList.Add(tmpHk);
                }
            }
            return rc;
        }



    }
}
