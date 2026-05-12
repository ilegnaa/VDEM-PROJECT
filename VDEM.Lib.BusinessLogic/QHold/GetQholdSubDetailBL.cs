using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.QHold;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static VDEM.Lib.Interface.QHold.GetQholdSubDetailOP;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQholdSubDetailBL : BusinessLogicBC
    {
        public GetQholdSubDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int GetQholdSubDetail(ref GetQholdSubDetailIP ip, ref GetQholdSubDetailOP op)
        {
            TB_M_REASON_QHOLD tmpsub = new TB_M_REASON_QHOLD();
            whereCondition = "WHERE PK_ID = " + ip.pkId;

            int rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsub);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.qholdSub = tmpsub;
            if (!string.IsNullOrWhiteSpace(tmpsub.DEFECT_IMAGE))
            {
                System.IO.FileInfo syncFile = new System.IO.FileInfo(tmpsub.DEFECT_IMAGE);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpsub.DEFECT_IMAGE);
                    tmpsub.DEFECT_IMAGE = Convert.ToBase64String(filebyteArr);
                }
            }

            List<TB_M_QHOLDLOG_VIN> tmpVinDetail = new List<TB_M_QHOLDLOG_VIN>();
            string vinWhereCondition = "WHERE PK_ID_REASON = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, vinWhereCondition, ref tmpVinDetail);

            if (rc < 0)
            {
                log.Error("Error fetching VIN details: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vinDetails = tmpVinDetail;
            if (tmpVinDetail.Count == 0)
            {
                op.Vehiclevin = new List<VehicleDetail>();
                return rc;
            }
            //string vinList = string.Join(",", tmpVinDetail.Select(v => $"'{v.VIN}'"));
            string vinList = string.Join(",", tmpVinDetail.Select(v => $"'{v.VIN.Replace("'", "''")}'"));

            string sqlQuery = $@"WITH DistinctVehicle AS (
                                    SELECT
                                        B.BRAND_NAME,               
                                        M.MODEL_NAME,
                                        VW.VIN,
                                        VW.BODY_NO,
                                        VW.ASSEMBLY_SEQ_NO,
                                        VW.SUFFIX_CD,
                                        E.ENGINE_NAME,
                                        VW.COLOR_CD,
                                        VW.UPDATE_ON,
                                        QV.QHOLD_APPLY_DATETIME,
                                        VW.KAKU_STATUS,
                                        QV.PK_ID,
                                        QV.QHOLD_APPLY_STATUS,
                                        QV.UPDATE_BY,
                                        QV.UPDATE_DATE,
                                        QV.SHIFT_NAME,

                                    ROW_NUMBER() OVER (PARTITION BY VW.VIN ORDER BY QV.UPDATE_DATE DESC) AS rn,VW.MANUAL_CD,
                                       CASE 
            WHEN QV.QHOLD_APPLY_STATUS IN ('Applied', 'Deleted') THEN 
                (SELECT TOP 1 DV1.DEFECT_NO 
                 FROM VW_R_VEH_DEFECT_H DV1 
                 WHERE QV.PK_ID_REASON = DV1.PK_ID_QHOLD_NO AND VW.PK_ID = DV1.PK_ID_VEHICLE
                 ORDER BY DV1.UPDATE_DATE DESC)
            ELSE NULL
        END AS DEFECT_NO
                                    FROM 
                                        VW_R_VEHICLE VW
                                    JOIN TB_M_QHOLDLOG_VIN QV ON VW.VIN = QV.VIN
                                    JOIN TB_M_REASON_QHOLD RQ ON QV.PK_ID_REASON = RQ.PK_ID
                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                    JOIN TB_M_SUFFIX_MASTER S ON VW.SUFFIX_CD = S.VEHICLE_SUFFIX_CODE and S.PK_ID_KATASHIKI = KM1.PK_ID
                                    JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID 
                                    JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID 
                                    LEFT JOIN VW_R_VEH_DEFECT_H DV ON VW.PK_ID = DV.PK_ID_VEHICLE
                                    LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                                    WHERE QV.PK_ID_REASON = {ip.pkId} AND VW.IS_VEHICLE_IN_QI = 1 AND VW.VIN IN ({vinList}))

                                    SELECT BRAND_NAME, MODEL_NAME, VIN,BODY_NO,ASSEMBLY_SEQ_NO,SUFFIX_CD,ENGINE_NAME,COLOR_CD,
                                           UPDATE_ON,QHOLD_APPLY_DATETIME,KAKU_STATUS, PK_ID,QHOLD_APPLY_STATUS,UPDATE_BY,UPDATE_DATE,SHIFT_NAME, DEFECT_NO, REPLACE(COALESCE(SUFFIX_CD + '-', '') + MANUAL_CD, '-', '') AS SUFFIX_MANUAL_CD
                                    FROM DistinctVehicle WHERE rn = 1";


            DataTable vehicleDetailsTable = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref vehicleDetailsTable);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            HashSet<string> processedVins = new HashSet<string>();
            if (vehicleDetailsTable.Rows.Count > 0)
            {
                foreach (DataRow row in vehicleDetailsTable.Rows)
                {
                    string vin = row["VIN"].ToString();
                    processedVins.Add(vin);
                    VehicleDetail vehicleDetail = new VehicleDetail
                    {
                        PK_ID = (decimal)row["PK_ID"],
                        BRAND_NAME = row["BRAND_NAME"].ToString(),
                        MODEL_NAME = row["MODEL_NAME"].ToString(),
                        //VIN = vinDetail.VIN,
                        //VIN = row["VIN"].ToString(),
                        VIN = vin,
                        BODY_NO = row["BODY_NO"].ToString(),
                        ASSEMBLY_SEQ_NO = row["ASSEMBLY_SEQ_NO"].ToString(),
                        SUFFIX_CD = row["SUFFIX_MANUAL_CD"].ToString(),
                        ENGINE_NAME = row["ENGINE_NAME"].ToString(),
                        COLOR_CD = row["COLOR_CD"].ToString(),
                        UPDATE_ON = row["UPDATE_ON"] != DBNull.Value ? (DateTime?)row["UPDATE_ON"] : null,
                        QHOLD_APPLY_DATETIME = row["QHOLD_APPLY_DATETIME"] != DBNull.Value ? (DateTime?)row["QHOLD_APPLY_DATETIME"]: null,
                        QHOLD_APPLY_STATUS = row["QHOLD_APPLY_STATUS"].ToString(),
                        KAKU_STATUS = row["KAKU_STATUS"] != DBNull.Value && Convert.ToBoolean(row["KAKU_STATUS"]) ? "Yes" : "No",
                        UPDATE_BY = row["UPDATE_BY"].ToString(),
                        UPDATE_DATE = row["UPDATE_DATE"] != DBNull.Value ? (DateTime?)row["UPDATE_DATE"] : null,
                        SHIFT_NAME = row["SHIFT_NAME"].ToString(),
                        DEFECT_NO = row["DEFECT_NO"].ToString()
                    };
                    op.Vehiclevin.Add(vehicleDetail);
                }
            }
            //else
            //{
            //    VehicleDetail vehicleDetail = new VehicleDetail
            //    {
            //        PK_ID = 0,
            //        VIN = null,
            //        QHOLD_APPLY_STATUS = null,
            //        QHOLD_APPLY_DATETIME = null,
            //        BODY_NO = null,
            //        ASSEMBLY_SEQ_NO = null,
            //        SUFFIX_CD = null,
            //        ENG_PREFIX = null,
            //        COLOR_CD = null,
            //        UPDATE_ON = null,
            //        BRAND_NAME = null,
            //        MODEL_NAME = null,
            //        KAKU_STATUS = null,
            //        UPDATE_BY = null,
            //        UPDATE_DATE = null,
            //        SHIFT_NAME = null,
            //        DEFECT_NO = null
            //    };
            //    op.Vehiclevin.Add(vehicleDetail);
            //}
            foreach (string vin in vinList.Split(',').Select(v => v.Trim('\'')))
            {
                if (!processedVins.Contains(vin))
                {
                    op.Vehiclevin.Add(new VehicleDetail
                    {
                        PK_ID = 0,
                        VIN = vin,
                        QHOLD_APPLY_STATUS = "Apply pending"
                    });
                }
            }
                return rc;
        }
    }
}




