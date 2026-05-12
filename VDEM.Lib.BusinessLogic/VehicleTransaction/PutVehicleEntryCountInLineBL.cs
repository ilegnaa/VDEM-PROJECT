using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleTransaction;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class PutVehicleEntryCountInLineBL : BusinessLogicBC
    {
        public PutVehicleEntryCountInLineBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update vehicle entry count details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PutVehicleEntryCountInLine(ref PutVehicleEntryCountInLineIP ip, ref PutVehicleEntryCountInLineOP op)
        {
            List<string> pendingDefectQuery = new List<string>();
            string SqlQuery = string.Empty;
            DataSet oDsResults = new DataSet();
            DataTable dtPendingProcess = new DataTable();
            DataTable dtshopdetails = new DataTable();
            TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            List<int> insertedPkIds = new List<int>();
            int pk_id = 0;

            List<TB_M_LINE_MASTER> tmpLinediv = new List<TB_M_LINE_MASTER>();
            whereCondition = "WHERE PK_ID=" + ip.lineId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinediv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if(ip.lineId == 0)
            {
                log.Error("Error:"  +"Invalid Line END Scan");
                op.returnMessage = "Invalid Line END Scan";
                return -10;
            }
            decimal divid = ip.shopdivisionId==tmpLinediv[0].PK_ID_DIVISION? tmpLinediv[0].PK_ID_DIVISION: ip.shopdivisionId;
            op.divid = Convert.ToInt32(tmpLinediv[0].PK_ID_DIVISION);
            List<TB_M_DIVISION_MASTER> tmpdivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "WHERE PK_ID=" + divid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string Shopquery = @"select RM.PK_ID,RM.DEFECT_RESP_SHOP_CD from TB_M_DEFECT_RESP_MASTER RM
                                LEFT JOIN TB_M_DIVISION_MASTER DM on DM.PK_ID_DEFECT_RESP_SHOP = RM.PK_ID
                                where DM.PK_ID =" + divid;

            rc = dbc.ExecuteSql(ref errorMessage, Shopquery, ref dtshopdetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            for(int i=0;i< dtshopdetails.Rows.Count; i++)
            {
                op.shopid=Convert.ToInt32(dtshopdetails.Rows[i]["PK_ID"]);
                op.shopcode = dtshopdetails.Rows[i]["DEFECT_RESP_SHOP_CD"].ToString();
            }

            #region Data Validation
            whereCondition = " where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
            {
                op.returnMessage = "Invalid VinNo";
                op.returnValue = -1;
                return rc;
            }

            if (tmpVehicleDetails.KAKU_STATUS == false)
            {
                whereCondition = "  WHERE PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID + " AND PK_ID_LINE = " + ip.lineId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpEntryCount == null || tmpEntryCount.PK_ID == 0)
                {
                    tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
                    tmpEntryCount.PK_ID_LINE = ip.lineId; 
                    tmpEntryCount.PK_ID_VEHICLE = tmpVehicleDetails.PK_ID;
                    tmpEntryCount.ENTRY_COUNT = 0;

                    rc = dbc.Save(ref errorMessage, ref tmpEntryCount);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                tmpEntryCount.ENTRY_COUNT = tmpEntryCount.ENTRY_COUNT + 1;
                if (tmpEntryCount.ENTRY_COUNT == 0)
                {
                    tmpEntryCount.ENTRY_COUNT = 1;
                }

                #endregion

            #region PENDING PROCESS FOR QG DIVISIONS
                if (tmpVehicleDetails.IS_VEHICLE_IN_QI && divid == ip.QIdivisionId)
                {
                    string query = "EXEC dbo.SP_InsertPendingProcessData '" + ip.vinNo + "'";
                    rc = dbc.ExecureNonQuery(ref errorMessage, query);
                    if (rc < 0)
                    {
                        log.Error("message"+errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                #endregion


                //Below query is used to fetch if there is any pending process whenever user scans vehicle in web.

                SqlQuery = @"DECLARE @LineId NUMERIC(18,0)
                            DECLARE @VIN VARCHAR(100)
                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                            DECLARE @ENTRY_COUNT NUMERIC(18,0)

                            set @LineId = {0}
                            SET @VIN = '{1}'
						    SET @ENTRY_COUNT = {2}
						    SET @PK_ID_VEHICLE = {3}

                            IF EXISTS(SELECT 1 FROM TB_R_VEH_ENTRY_COUNT WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @LineId AND IS_RE_ENTRY_CONFIRMED = 1)
                            BEGIN
							    SELECT PM.PK_ID PK_ID_PROCESS,PM.PROCESS_CODE PROCESS_CODE
							    FROM TB_M_PROCESS_MASTER PM WITH (NOLOCK)
                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
							    OUTER APPLY
							    (
								    SELECT TOP 1 VEHICLE_ENTRY FROM TB_R_VEH_PR_SCAN_HIST WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1 --and VEHICLE_ENTRY = @ENTRY_COUNT
							    )RE_INSPECTION_STATUS
							    WHERE LM.IS_MANDATORY = 1 AND PM.IS_MANDATORY=1 AND PK_ID_LINE = @LineId AND RE_INSPECTION_STATUS.VEHICLE_ENTRY IS NULL AND PM.IS_ACTIVE=1 AND PM.PROCESS_CATEGORY <> 'Manufacturing Process'

                            END";

                List<string> sParams = new List<string>();
                sParams.Add(ip.lineId.ToString());
                sParams.Add(ip.vinNo);
                sParams.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                sParams.Add(tmpVehicleDetails.PK_ID.ToString());

                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dtPendingProcess);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (dtPendingProcess != null && dtPendingProcess.Rows != null && dtPendingProcess.Rows.Count > 0 && divid==ip.QIdivisionId)
                {
                    pendingDefectQuery = new List<string>();

                    //Below query is used to add pending process to db as defect

                    SqlQuery = @"
                                DECLARE @LineId NUMERIC(18,0)
                                DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                DECLARE @PROCESS_CODE VARCHAR(100)
                                DECLARE @DECLARATION_TYPE NUMERIC(18,0)
                                DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                DECLARE @DEFECT_SOURCE NUMERIC(18,0)
                                DECLARE @IS_CLOSED NUMERIC(18,0)
                                DECLARE @PK_ID_REASON NUMERIC(18,0)
                                DECLARE @DEFECT_RESP_SHOP VARCHAR(100)
                                DECLARE @DEFECT_DESCRIPTION VARCHAR(100)
                                DECLARE @SHOP_NAME VARCHAR(100)
                                DECLARE @CREATED_BY VARCHAR(100)
                                DECLARE @ENTRY_COUNT NUMERIC(18,0)
								DECLARE @SL_NO NUMERIC(18,0)
								DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
								DECLARE @USER_DEPT VARCHAR(100)
                                DECLARE @PK_ID_DIVISION NUMERIC(18,0)

                                set @LineId = {0}
                                SET @PK_ID_VEHICLE = {1}
								SET @CREATED_BY ='{2}'
                                SET @PK_ID_PROCESS = {3}
                                SET @PROCESS_CODE = '{4}'   
								SET @ENTRY_COUNT = {5}    
                                SET @PK_ID_DIVISION={6}
                                
                                /*SET @DECLARATION_TYPE = 5*/
                                SET @DEFECT_SOURCE = 2
                                SET @IS_CLOSED = 0
                                IF EXISTS(SELECT 1 FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE PK_ID_PROCESS=@PK_ID_PROCESS)
                                BEGIN
                                     SET @DECLARATION_TYPE = 5
                                END
                                ELSE
                                BEGIN
                                     SET @DECLARATION_TYPE = 6
                                END

								SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
								JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
								JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS

                                SELECT @PK_ID_REASON = RM.PK_ID,@DEFECT_DESCRIPTION = RM.REASON,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY WHERE RM.IS_ACTIVE = 1 AND RM.REASON = 'Inspection_Miss' AND PK_ID_DIVISION="+ ip.QIdivisionId + @"

								--SELECT @SL_NO = ISNULL(MAX(SL_NO),0) + 1 FROM TB_R_VEH_DEFECT_H WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
								SET @SL_NO = NULL 
								
                                IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(PK_ID_AREA,0) = 0 AND 
                                DECLARATION_TYPE = @DECLARATION_TYPE)
                                BEGIN
                                      UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                              PK_ID_AREA IS NULL AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0

                                      INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_RESP_SHOP,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,
                                      CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RESP_SHOP,PK_ID_REASON,INSPECTION_DEPT,PK_ID_DIVISION)
                                      VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@SHOP_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,
									  @CREATED_BY,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_REASON,@USER_DEPT,@PK_ID_DIVISION)

                                END
								SELECT @@IDENTITY PK_ID_DEFECT";

                    for (int i = 0; i < dtPendingProcess.Rows.Count; i++)
                    {
                        int pkIdProcess = 0;
                        oDsResults = new DataSet();
                        pendingDefectQuery = new List<string>();
                        int.TryParse(dtPendingProcess.Rows[i]["PK_ID_PROCESS"].ToString(), out pkIdProcess);
                        string processCode = dtPendingProcess.Rows[i]["PROCESS_CODE"].ToString();

                        sParams = new List<string>();
                        sParams.Add(ip.lineId.ToString());
                        sParams.Add(tmpVehicleDetails.PK_ID.ToString());
                        sParams.Add("VDEM");
                        sParams.Add(pkIdProcess.ToString());
                        sParams.Add(processCode);
                        sParams.Add(tmpEntryCount.ENTRY_COUNT.ToString());
                        sParams.Add(divid.ToString());

                        string pendingProcessSqlQuery = string.Format(SqlQuery, sParams.ToArray());
                        pendingDefectQuery.Add(pendingProcessSqlQuery);

                        rc = dbc.ExecuteSql(ref errorMessage, pendingDefectQuery, ref oDsResults);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (rc >= 0)
                        {
                            if (oDsResults != null && oDsResults.Tables != null)
                            {
                                for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                                {
                                    if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                                    {
                                        pk_id = 0;
                                        int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                                        insertedPkIds.Add(pk_id);
                                    }
                                }
                            }
                        }
                    }

                    //rc = dbc.ExecuteSql(ref errorMessage, pendingDefectQuery, ref oDsResults);
                    //if (rc < 0)
                    //{
                    //    log.Error("Error: " + errorMessage);
                    //    op.returnValue = rc;
                    //    op.returnMessage = errorMessage;
                    //    return rc;
                    //}
                }

                //Below query is used to update the vehicle entry count after vehicle scan in web
                if (divid == ip.QIdivisionId)
                {
                    SqlQuery = @"DECLARE @LineId NUMERIC(18,0)
                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)

                            set @LineId = {0}
                            SET @PK_ID_VEHICLE = {1}

                            UPDATE TB_R_VEH_ENTRY_COUNT SET ENTRY_COUNT = ENTRY_COUNT + 1,IS_RE_ENTRY_CONFIRMED = 0 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @LineId AND IS_RE_ENTRY_CONFIRMED = 1";
                }
                else
                {
                    SqlQuery = @"DECLARE @LineId NUMERIC(18,0)
                            DECLARE @PK_ID_VEHICLE NUMERIC(18,0)

                            set @LineId = {0}
                            SET @PK_ID_VEHICLE = {1}

                            UPDATE TB_R_VEH_ENTRY_COUNT SET ENTRY_COUNT = 1,IS_RE_ENTRY_CONFIRMED = 0 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_LINE = @LineId AND IS_RE_ENTRY_CONFIRMED = 1";
                }
                    sParams = new List<string>();
                    sParams.Add(ip.lineId.ToString());
                    sParams.Add(tmpVehicleDetails.PK_ID.ToString());

                    SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dtPendingProcess);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                
                SqlQuery = @"DECLARE @ENTRY_COUNT NUMERIC(18,0)

                        SELECT @ENTRY_COUNT = ENTRY_COUNT  FROM TB_R_VEH_ENTRY_COUNT WHERE PK_ID_VEHICLE = {0} AND PK_ID_LINE = {4} 

                        INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE,PK_ID_PROCESS,SCANNED_DATE,SCANNED_BY,VEHICLE_ENTRY,ACTION_INITIATED,LINE_CODE,PK_ID_LINE,PK_ID_DIVISION,SCAN_TYPE)
                        VALUES({0},{1},GETDATE(),'{2}',@ENTRY_COUNT,1,'{3}',{4},{5},'{6}')";

                sParams = new List<string>();
                sParams.Add(tmpVehicleDetails.PK_ID.ToString());
                sParams.Add("0");
                sParams.Add(ip.userId);
                sParams.Add(ip.lineCode);
                sParams.Add(ip.lineId.ToString());
                sParams.Add(divid.ToString());
                if(divid != ip.QIdivisionId)
                {
                    sParams.Add("WEB");
                }
                else
                {
                    sParams.Add("LINE END");
                }

                SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref dtPendingProcess);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                
                if (insertedPkIds.Count > 0)
                {
                    string InsertedIds = string.Join(",", insertedPkIds);

                    string SlNoUpdationQuery = @"WITH CTE AS(
                                            SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0} AND DEFECT_NO IS NOT NULL
                                            )
                                            UPDATE VDH SET SL_NO = CTE.SLNO FROM CTE
                                            JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({1}) AND VDH.DEFECT_NO IS NOT NULL ";

                    List<string> sParamValues = new List<string>();
                    sParamValues.Add(tmpVehicleDetails.PK_ID.ToString());
                    sParamValues.Add(InsertedIds);
                    SlNoUpdationQuery = string.Format(SlNoUpdationQuery, sParamValues.ToArray());

                    rc = dbc.ExecuteSql(ref errorMessage, SlNoUpdationQuery);
                    if (rc < 0)
                    {
                        log.Error("Error: SlNo Updation " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }
                }
                return 0;
            }

            return 0;
        }
    }
}
