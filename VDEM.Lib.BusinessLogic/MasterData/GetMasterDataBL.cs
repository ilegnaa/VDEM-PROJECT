using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Lib.BusinessLogic.MasterData
{
    public class GetMasterDataBL : BusinessLogicBC
    {
        public GetMasterDataBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data queries
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all master data queries</returns>

        public int GetMasterData(ref GetMasterDataIP ip, ref GetMasterDataOP op)
        {
            List<TB_M_PROCESS_MASTER_SYNC> tmpSyncQueries = new List<TB_M_PROCESS_MASTER_SYNC>();
            DataTable oDtSyncMasterData = new DataTable();
            MasterDataDetails oMasterDetails = null;
            List<string> sParamValues = new List<string>();
            decimal pkId = 0;
            int schedulePkId = 0;
            string strQuery = string.Empty;
            if (ip.isMasterRecordSync)
            {
                 strQuery = @"
                                Declare @MASTER_DATA_COUNT int
                                Declare @PK_ID_DIVISION int
                                Declare @PK_ID_LAST_SCHEDULE int
                               

                                 SET @MASTER_DATA_COUNT = {0}; 
                                 SET @PK_ID_DIVISION = {1};
                               
                                 SELECT PK_ID, QUERY_STRING, IMAGE_CONTENT, FILE_PATH, SCHEDULE_PK_ID, TABLE_NAME
                                 FROM TB_M_PROCESS_MASTER_SYNC WHERE PK_ID > @MASTER_DATA_COUNT
                                 AND TABLE_NAME NOT IN ('TB_M_CHECK_ITEM_SFX_PR_MAP', 'TB_M_SPEC_CHECKLIST_MAPPING') AND (PK_ID_DIVISION = @PK_ID_DIVISION OR PK_ID_DIVISION IS NULL ) order by PK_ID

                                ";
                sParamValues.Add(ip.masterDataCount.ToString());
                sParamValues.Add(ip.pk_id_Division.ToString());
            }
            else
            {

                strQuery = @"
                               DECLARE @json NVARCHAR(MAX);

                               SET @json = '{0}'; 
 
                               SELECT S.PK_ID, S.QUERY_STRING, S.IMAGE_CONTENT, S.FILE_PATH, S.SCHEDULE_PK_ID, S.TABLE_NAME
                               FROM TB_M_PROCESS_MASTER_SYNC s
                               JOIN OPENJSON(@json)
                               WITH (
                                   SCHEDULE_PK_ID NUMERIC(18,0),
                                   LastSyncedPK_ID NUMERIC(18,0)
                               ) AS sync
                                   ON s.SCHEDULE_PK_ID = sync.SCHEDULE_PK_ID
                               WHERE s.PK_ID > sync.LastSyncedPK_ID ORDER BY S.SCHEDULE_PK_ID,S.PK_ID;

                                ";
                string jsonPayload = JsonConvert.SerializeObject(ip.scheduleList);
                sParamValues.Add(jsonPayload.ToString());
            }


            
            

            strQuery = string.Format(strQuery, sParamValues.ToArray());

            log.Info("Start : GetMasterData Select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId);

            //Gets all the queries where groupId is empty and the group queries where the device is added based on the masterDataCount sent from user
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtSyncMasterData);

            log.Info("Query: " + strQuery);
            log.Info("End : GetMasterData Select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (oDtSyncMasterData != null && oDtSyncMasterData.Rows != null && oDtSyncMasterData.Rows.Count > 0)
            {
                op.masterData = new List<MasterDataDetails>();
                foreach (DataRow dr in oDtSyncMasterData.Rows)
                {
                    oMasterDetails = new MasterDataDetails();
                    decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                    int.TryParse(dr["SCHEDULE_PK_ID"].ToString(), out schedulePkId);
                    oMasterDetails.pkId = pkId;
                    oMasterDetails.queryString = dr["QUERY_STRING"].ToString();
                    oMasterDetails.tableName = dr["TABLE_NAME"].ToString();
                    oMasterDetails.schedulePkId = schedulePkId;
                    op.masterData.Add(oMasterDetails);
                    
                }
            }
            return rc;
        }
    }
}
