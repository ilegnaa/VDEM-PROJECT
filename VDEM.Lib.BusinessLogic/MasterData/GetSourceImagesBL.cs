using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Lib.BusinessLogic.MasterData
{
    public class GetSourceImagesBL : BusinessLogicBC
    {
        public GetSourceImagesBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to get all images
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing all images</returns>

        public int GetSourceImages(ref GetSourceImagesIP ip, ref GetSourceImagesOP op)
        {
            DataTable oDtSourceImages = new DataTable();
            ImageDetails oImgDetails = null;
            List<string> sParamValues = new List<string>();

            string strQuery = @"
                            (SELECT PK_ID,IMAGE_CONTENT,FILE_PATH FROM TB_M_PROCESS_MASTER_SYNC 
                            WHERE IMAGE_CONTENT is not null AND IMAGE_CONTENT <> '' AND FILE_PATH is NOT null AND FILE_PATH <> '' AND
                            (GROUP_ID IS NULL OR GROUP_ID = '') AND PK_ID > {0} AND PLANT_CD IN('{1}','',NULL) AND (PK_ID_DIVISION = {3} OR PK_ID_DIVISION IS NULL OR PK_ID_DIVISION=0))

                UNION

                            SELECT PMS.PK_ID,PMS.IMAGE_CONTENT,PMS.FILE_PATH FROM TB_M_PROCESS_MASTER_SYNC PMS 
                            JOIN TB_M_DEVICE_GROUP DG ON PMS.GROUP_ID = DG.GROUP_ID
                            WHERE PMS.IMAGE_CONTENT is not null AND PMS.IMAGE_CONTENT <> '' AND PMS.FILE_PATH is NOT null AND PMS.FILE_PATH <> ''
                            AND PMS.PK_ID > {0} AND PMS.PLANT_CD IN('{1}','',NULL) AND DG.DEVICE_ID = '{2}' AND (PMS.PK_ID_DIVISION = {3} OR PMS.PK_ID_DIVISION IS NULL OR PMS.PK_ID_DIVISION=0) ORDER BY PK_ID";

            sParamValues.Add(ip.imageCount.ToString());
            sParamValues.Add(ip.plantCode);
            sParamValues.Add(ip.deviceId);
            sParamValues.Add(ip.pk_id_Division.ToString());
            strQuery = string.Format(strQuery, sParamValues.ToArray());

            log.Info("Start : GetSourceImages Select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId);

            //Gets all the images where groupId is empty and the group queries where the device is added based on the imageCount sent from user
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtSourceImages);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            log.Info("Query: " + strQuery);
            log.Info("End : GetSourceImages Select query UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId);
            if (oDtSourceImages != null && oDtSourceImages.Rows != null && oDtSourceImages.Rows.Count > 0)
            {
                decimal pkId = 0;
                foreach (DataRow dr in oDtSourceImages.Rows)
                {
                    decimal.TryParse(dr["PK_ID"].ToString(), out pkId);
                    oImgDetails = new ImageDetails();
                    oImgDetails.pkId = pkId;
                    oImgDetails.imageContent = dr["IMAGE_CONTENT"].ToString();
                    oImgDetails.filePath = dr["FILE_PATH"].ToString();
                    op.imageLists.Add(oImgDetails);
                }
            }
            return rc;
        }
    }
}
