using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleTransaction;
using System.Data;
using VDEM.Lib.BusinessLogic.Report;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class PostInspectionMissVehicleDetailsBL : BusinessLogicBC
    {
        public PostInspectionMissVehicleDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific vehicle.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing vehicle data</returns>
        public int PostInspectionMissVehicleDetails(ref PostInspectionMissVehicleDetailsIP ip, ref PostInspectionMissVehicleDetailsOP op)
        {
            string SqlQuery = string.Empty;
            List<string> sParamValues = new List<string>();
            DataTable tmpdtTable = new DataTable();
            TB_M_PROCESS_MASTER tB_M_PROCESS_MASTER = new TB_M_PROCESS_MASTER();
            List<String> QuerLists = new List<String>();
            TB_R_VEH_ENTRY_COUNT tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            whereCondition = " Where PROCESS_CODE = '" + ip.processCode + "'";
            DataSet oDsResults = new DataSet();

            rc = dbc.Select(ref errorMessage, whereCondition, ref tB_M_PROCESS_MASTER);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            
            #region Pending Process
            if (ip.vehicleID != null && ip.vehicleID.Count > 0)
            {

                foreach(var vehicleId in ip.vehicleID)
                {
                    whereCondition = "  WHERE PK_ID_VEHICLE = " + vehicleId + " AND PK_ID_LINE = " + tB_M_PROCESS_MASTER.PK_ID_LINE;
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
                        tmpEntryCount.PK_ID_LINE = tB_M_PROCESS_MASTER.PK_ID_LINE;
                        tmpEntryCount.PK_ID_VEHICLE =Convert.ToDecimal( vehicleId);
                        tmpEntryCount.ENTRY_COUNT = 0;

                        rc = dbc.Save(ref errorMessage, ref tmpEntryCount);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    if (tmpEntryCount.ENTRY_COUNT == 0)
                    {
                        tmpEntryCount.ENTRY_COUNT = 1;
                    }
                    else
                    {
                        tmpEntryCount.ENTRY_COUNT = tmpEntryCount.ENTRY_COUNT + 1;

                    }

                    sParamValues = new List<String>();
                    string SqlInsertQueryTemplate = string.Empty;
                    List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                    whereCondition = " WHERE PK_ID_VEHICLE = " + vehicleId + " AND DECLARATION_TYPE = 5 AND PK_ID_PROCESS = " + tB_M_PROCESS_MASTER.PK_ID + " AND (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND IS_CLOSED = 0 AND VEHICLE_ENTRY = " + tmpEntryCount.ENTRY_COUNT + 1;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectH);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                                            DECLARE @PK_ID_PROCESS NUMERIC(18,0)  
										                    DECLARE @USER_DEPT VARCHAR(100)
                                                            DECLARE @USER_ID VARCHAR(50)
                                                            DECLARE @PROCESS_CODE VARCHAR(50)
                                                            DECLARE @ENTRY_COUNT NUMERIC(18,0)
										                    DECLARE @SL_NO NUMERIC(18,0)
                                                            DECLARE @PK_ID_DIVISION NUMERIC(18,0)

                                                            SET @PK_ID_VEHICLE = {0}
                                                            SET @PK_ID_PROCESS = {1}
                                                            SET @USER_ID = '{2}'
                                                            SET @PROCESS_CODE = '{3}'
                                                            SET @ENTRY_COUNT = {4}
                                                            SET @PK_ID_DIVISION = {5}

										                    SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
										                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
										                    JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS
										
                                                            IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                            (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0)
                                                                BEGIN
                                                                    UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                                (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0
                                                            END

                                                            INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,PROCESS_CD,
                                                            IS_CLOSED,CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,INSPECTION_DEPT,PK_ID_DIVISION
                                                            )
                                                            VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,5,1,@PROCESS_CODE,0,@USER_ID,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@USER_DEPT,@PK_ID_DIVISION)

										                    SELECT @@IDENTITY PK_ID_DEFECT";
                    if (tmpDefectH == null || tmpDefectH.Count() == 0)
                    {
                        sParamValues = new List<string>();
                        SqlQuery = string.Empty;
                        sParamValues.Add(vehicleId.ToString());
                        sParamValues.Add(tB_M_PROCESS_MASTER.PK_ID.ToString());
                        sParamValues.Add(ip.userId.ToString());
                        sParamValues.Add(tB_M_PROCESS_MASTER.PROCESS_CODE);
                        sParamValues.Add((tmpEntryCount.ENTRY_COUNT + 1).ToString());
                        sParamValues.Add(ip.DivisionId.ToString());
                        SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                        QuerLists.Add(SqlQuery);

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
                }

                

            }
            #endregion
            return rc;
        }
    }
}
