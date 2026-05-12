using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.Notification;

namespace VDEM.Lib.BusinessLogic.Notification
{ 
    public class UpdateDeviceTokenBL : BusinessLogicBC
    {
        public UpdateDeviceTokenBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch Process Inspection Summary on daily basis
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all process summary detais</returns>
        public int UpdateDeviceToken(ref DeviceTokenIP ip, ref DeviceTokenOp op)
        {
            String SqlQueryTemplate = String.Empty;
            String SqlQuery = String.Empty;
            List<String> sParamValues = null;
            List<String> QuerLists = new List<String>();
            TB_M_FIREBASE_TOKEN tB_M_FIREBASE_TOKEN = new TB_M_FIREBASE_TOKEN();
            DataTable tmpdtTable = new DataTable();
            DataTable dtRank = new DataTable();
            if (!string.IsNullOrWhiteSpace(ip.deviceId))
            {
                SqlQuery = @" DECLARE @USER_ID VARCHAR(20)
                                  DECLARE @PK_ID_DIVISION NUMERIC(18,0)
                                  DECLARE @PK_ID_LINE NUMERIC(18,0)
                                  DECLARE @PK_ID_GROUP NUMERIC(18,0)
                                  DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                  DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
                                  DECLARE @DEVICE_ID VARCHAR(100)
                                  DECLARE @DEVICE_TOKEN VARCHAR(250)
                                  DECLARE @CREATED_BY VARCHAR(20)
                                  DECLARE @UPDATE_BY VARCHAR(20)
                                  DECLARE @IS_ACTIVE BIT
                                  DECLARE @IS_QG_PENDING BIT
                

                                  SET @USER_ID = '{0}'
                                  SET @PK_ID_DIVISION = {1}
                                  SET @PK_ID_LINE = {2}
                                  SET @PK_ID_GROUP = {3}
                                  SET @PK_ID_PROCESS = {4}
                                  SET @DEVICE_ID = '{5}'
                                  SET @DEVICE_TOKEN = '{6}'
                                  SET @CREATED_BY = '{7}'
                                  SET @UPDATE_BY = '{8}'
                                  SET @IS_ACTIVE = {9}
                                  SET @IS_QG_PENDING = {10}
                                  SET @PK_ID_DEFECT_RESP_SHOP = {11}
                                   IF NOT EXISTS(SELECT 1 FROM TB_M_FIREBASE_TOKEN WITH (NOLOCK) WHERE DEVICE_ID = '{5}')   
                                   BEGIN
                                        INSERT INTO TB_M_FIREBASE_TOKEN(
					               USER_ID,PK_ID_DIVISION,PK_ID_LINE,PK_ID_GROUP,PK_ID_PROCESS,DEVICE_ID,DEVICE_TOKEN,CREATED_BY,CREATED_DATE,IS_ACTIVE, PK_ID_USER_SHOP,IS_QG_PENDING )
					               VALUES(@USER_ID,@PK_ID_DIVISION,@PK_ID_LINE,@PK_ID_GROUP,@PK_ID_PROCESS,@DEVICE_ID,@DEVICE_TOKEN,@CREATED_BY,GETDATE(),@IS_ACTIVE, @PK_ID_DEFECT_RESP_SHOP, @IS_QG_PENDING)
                                    END
                                    ELSE
                                    BEGIN
                                       UPDATE TB_M_FIREBASE_TOKEN SET USER_ID = @USER_ID,PK_ID_DIVISION = @PK_ID_DIVISION,PK_ID_LINE = @PK_ID_LINE, PK_ID_GROUP = @PK_ID_GROUP, PK_ID_PROCESS = @PK_ID_PROCESS, DEVICE_TOKEN = @DEVICE_TOKEN, UPDATE_BY = @UPDATE_BY, UPDATE_DATE = GETDATE(), IS_ACTIVE = @IS_ACTIVE, PK_ID_USER_SHOP = @PK_ID_DEFECT_RESP_SHOP, IS_QG_PENDING = @IS_QG_PENDING  WHERE DEVICE_ID = @DEVICE_ID 
                                    END";
                sParamValues = new List<string>();
                tmpdtTable = new DataTable();
                sParamValues.Add(ip.userId);
                sParamValues.Add(Convert.ToString(ip.divisionId));
                sParamValues.Add(Convert.ToString(ip.lineId));
                sParamValues.Add(Convert.ToString(ip.grpId));
                sParamValues.Add(Convert.ToString(ip.processId));
                sParamValues.Add(ip.deviceId);
                sParamValues.Add(ip.deviceToken);
                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.userId);
                sParamValues.Add(ip.is_Active == true ? "1" : "0");
                sParamValues.Add(ip.is_Qg_Pending == true ? "1" : "0");
                sParamValues.Add(Convert.ToString(ip.shopId));

                SqlQuery = string.Format(SqlQuery, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                else
                {
                    return 0;
                }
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
