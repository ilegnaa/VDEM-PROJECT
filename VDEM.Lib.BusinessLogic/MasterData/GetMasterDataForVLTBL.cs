using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Lib.BusinessLogic.MasterData
{
    public class GetMasterDataForVLTBL : BusinessLogicBC
    {
        public GetMasterDataForVLTBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data queries
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all master data queries</returns>

        public int GetMasterDataForVLT(ref GetMasterDataIP ip, ref GetMasterDataOP op)
        {
            List<TB_M_PROCESS_MASTER_SYNC_VLT> tmpSyncQueries = new List<TB_M_PROCESS_MASTER_SYNC_VLT>();
            DataTable oDtSyncMasterData = new DataTable();
            MasterDataDetails oMasterDetails = null;
            List<string> sParamValues = new List<string>();
            decimal pkId = 0;

            string strQuery = @"
                (SELECT PK_ID, QUERY_STRING, TABLE_NAME 
                 FROM TB_M_PROCESS_MASTER_SYNC_VLT 
                 WHERE PK_ID > {0} 
                   AND (PLANT_CD = '{1}' OR PLANT_CD = '' OR PLANT_CD IS NULL) 
                   AND (GROUP_ID IS NULL OR GROUP_ID = '')  
                   AND (PK_ID_DIVISION = '{3}' OR PK_ID_DIVISION IS NULL OR PK_ID_DIVISION = ''))

                UNION

                (SELECT PMS.PK_ID, PMS.QUERY_STRING, PMS.TABLE_NAME 
                 FROM TB_M_PROCESS_MASTER_SYNC_VLT PMS
                 JOIN TB_M_DEVICE_GROUP DG ON PMS.GROUP_ID = DG.GROUP_ID 
                 WHERE PK_ID > {0}
                   AND (PLANT_CD = '{1}' OR PLANT_CD = '' OR PLANT_CD IS NULL)
                   AND DG.DEVICE_ID = '{2}' 
                   AND (PK_ID_DIVISION = '{3}' OR PK_ID_DIVISION IS NULL OR PK_ID_DIVISION = '')))
                ORDER BY PK_ID";


            sParamValues.Add(ip.masterDataCount.ToString());
            sParamValues.Add(ip.plantCode);
            sParamValues.Add(ip.deviceId);
            sParamValues.Add(ip.pk_id_Division.ToString());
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
                    oMasterDetails.pkId = pkId;
                    oMasterDetails.queryString = dr["QUERY_STRING"].ToString();
                    oMasterDetails.tableName = dr["TABLE_NAME"].ToString();
                    op.masterData.Add(oMasterDetails);
                }
            }
            return rc;
        }
    }
}
