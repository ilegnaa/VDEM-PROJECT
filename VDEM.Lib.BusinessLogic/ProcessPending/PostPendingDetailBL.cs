using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using System.Data;
using VDEM.Lib.Database;
using System.IO;
using System.Net.Mail;
using DocumentFormat.OpenXml.Wordprocessing;
using VDEM.Lib.Interface.ProcessPending;

namespace VDEM.Lib.BusinessLogic.ProcessPending
{
    public class PostPendingDetailBL : BusinessLogicBC
    {
        public PostPendingDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        public int PostPendingDetail(ref PostPendingDetailIP ip, ref PostPendingDetailOP op)
        {
            string SqlQuery = string.Empty;
            // Initialize the variables
            TB_R_VEHICLE tbrVehDtls = new TB_R_VEHICLE();
            TB_R_SUBASSEMBLY tbrSubAssyDtls = new TB_R_SUBASSEMBLY();
            double VehicleId = 0;
            double SubAssyVehicleId = 0;
            string ProcessCode = string.Empty;
            bool IsDeclarePending = true;
            if (ip.isSubAssy)
            {

                whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.vehicleVIN + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrSubAssyDtls);

                if (rc > 0 && tbrSubAssyDtls != null)  // Check if result is valid
                {
                    // Fetch PK_ID for Sub-Assembly
                    double.TryParse(tbrSubAssyDtls.PK_ID.ToString(), out SubAssyVehicleId);
                }
            }
            else
            {
                whereCondition = " where KAKU_STATUS = 0 AND VIN = '" + ip.vehicleVIN + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbrVehDtls);
                if (rc > 0 && tbrVehDtls != null)  // Check if result is valid
                {
                    // Fetch PK_ID for Vehicle
                    double.TryParse(tbrVehDtls.PK_ID.ToString(), out VehicleId);
                }
            }

            List<string> sParamValues = new List<string>();
            List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
            TB_M_PROCESS_MASTER tbmProcessDtls = new TB_M_PROCESS_MASTER();
            List<TB_R_CRITICAL_CHECKITEMS> tB_R_CRITICAL_CHECKITEMS = new List<TB_R_CRITICAL_CHECKITEMS>();
            List<string> QuerLists = new List<string>();
            DataSet oDsResults = new DataSet();
            if (ip.processID > 0)
            {
                whereCondition = " where PK_ID = '" + ip.processID + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tbmProcessDtls);
                if (rc > 0 && tbmProcessDtls != null)  // Check if result is valid
                {
                    // Fetch PK_ID for Vehicle
                    ProcessCode = tbmProcessDtls.PROCESS_CODE;
                    if (tbmProcessDtls.IS_MANDATORY == false)
                    {
                        if (ip.isSubAssy)
                        {
                            whereCondition = " where PK_ID_HENKATEN > 0 AND PK_ID_PROCESS = " + ip.processID + " and PK_ID_SUB_ASSY = " + VehicleId;
                        }
                        else
                        {
                            whereCondition = " where PK_ID_HENKATEN > 0 AND PK_ID_PROCESS = " + ip.processID + " and PK_ID_VEHICLE = " + VehicleId;

                        }

                        rc = dbc.Select(ref errorMessage, whereCondition, ref tB_R_CRITICAL_CHECKITEMS);
                        if (tB_R_CRITICAL_CHECKITEMS == null || tB_R_CRITICAL_CHECKITEMS.Count <= 0)
                        {
                            IsDeclarePending = false;
                            op.returnMessage = "The process aborted is a Non Mandatory Process. It cannot be declared pending";
                            op.returnValue = -2;
                            return rc;
                        }
                        else
                        {
                            IsDeclarePending = true;
                        }
                    }
                }
            }



            if ((VehicleId != 0 || SubAssyVehicleId != 0) && IsDeclarePending)
            {
                sParamValues = new List<string>();
                string SqlInsertQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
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

                                                   IF EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE 
                                                   ((@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
                                                   OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) )
                                                   AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                   (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0)
                                                   BEGIN
                                                       UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1, IS_CLOSED = 1 WHERE 
                                                       ((@PK_ID_VEHICLE IS NOT NULL AND PK_ID_VEHICLE = @PK_ID_VEHICLE) 
                                                       OR (@PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY) )
                                                       AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
                                                       (PK_ID_AREA IS NULL OR PK_ID_AREA = 0) AND DECLARATION_TYPE = 5 AND IS_REOCCURED = 0
                                                   END

                                                   INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE, PK_ID_SUBASSEMBLY, PK_ID_PROCESS, 
                                                   DECLARATION_TYPE, DEFECT_SOURCE, PROCESS_CD, IS_CLOSED, CREATED_BY, CREATED_DATE, 
                                                   VEHICLE_ENTRY, IS_REOCCURED, SL_NO, INSPECTION_DEPT, PK_ID_DIVISION)
                                                   VALUES(@PK_ID_VEHICLE, @PK_ID_SUBASSEMBLY, @PK_ID_PROCESS, 5, 1, @PROCESS_CODE, 0, 
                                                   @USER_ID, GETDATE(), @ENTRY_COUNT, 0, @SL_NO, @USER_DEPT, @PK_ID_DIVISION)

                                                   IF @PK_ID_VEHICLE IS NOT NULL
                                                   BEGIN
                                                       SELECT DEFECT.PK_ID, VEH.VIN AS VIN FROM TB_R_VEH_DEFECT_H DEFECT
                                                       JOIN TB_R_VEHICLE VEH ON DEFECT.PK_ID_VEHICLE = VEH.PK_ID
                                                       WHERE DEFECT.PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                   END
                                                   ELSE IF @PK_ID_SUBASSEMBLY IS NOT NULL
                                                   BEGIN
                                                       SELECT DEFECT.PK_ID, SUB.SUB_ASSEMBLY_PART_NUMBER AS VIN FROM TB_R_VEH_DEFECT_H DEFECT
                                                       JOIN TB_R_SUBASSEMBLY SUB ON DEFECT.PK_ID_SUBASSEMBLY = SUB.PK_ID
                                                       WHERE DEFECT.PK_ID_SUBASSEMBLY = @PK_ID_SUBASSEMBLY
                                                   END";

                if (tmpDefectH == null || tmpDefectH.Count == 0)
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

                    sParamValues.Add(ip.processID.ToString());
                    sParamValues.Add(ip.userId?.ToString() ?? "NULL");
                    sParamValues.Add(ProcessCode.ToString());
                    sParamValues.Add("1");
                    sParamValues.Add(tbmProcessDtls.PK_ID_DIVISION.ToString());
                    SqlQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());

                    QuerLists.Add(SqlQuery);
                }
            }

            if (QuerLists.Count > 0)
            {
                int rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref oDsResults);
                if (rc < 0)
                {
                    log.Error("Error - Executing: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                else
                {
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
                            ip.VIN = ip.vehicleVIN;
                            ip.Process_Name = tbmProcessDtls.PROCESS_NAME;



                        }
                    }
                }
            }

            op.returnValue = 0;
            op.returnMessage = "Success";
            return 0;
        }
    }
}
