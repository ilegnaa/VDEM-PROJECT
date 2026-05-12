using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.QHold;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Drawing.Charts;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQholdSubListBL : BusinessLogicBC
    {
        public GetQholdSubListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetQholdSubList(ref GetQholdSubListIP ip, ref GetQholdSubListOP op)
        {
            List<VehicleDetailList> vehicleDetailLists = new List<VehicleDetailList>();
            int rc = 0;
            string vinCheckQuery = $"SELECT COUNT(1) FROM VW_R_VEHICLE WHERE VIN = '{ip.vin}'";
            System.Data.DataTable checkvinTable = new System.Data.DataTable();
            int vinExists = dbc.ExecuteSql(ref errorMessage, vinCheckQuery, ref checkvinTable);
            if (vinExists < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = vinExists;
                return vinExists;
            }

            bool vinInVW_R_VEHICLE = Convert.ToInt32(checkvinTable.Rows[0][0]) > 0;
            string sqlQuery;
            if (!string.IsNullOrEmpty(ip.brandName) || !string.IsNullOrEmpty(ip.engineName) || !string.IsNullOrEmpty(ip.suffixName) ||
                !string.IsNullOrEmpty(ip.colorName) || !string.IsNullOrEmpty(ip.vin) || !string.IsNullOrEmpty(ip.bodyNo) || !string.IsNullOrEmpty(ip.assyNo) || !string.IsNullOrEmpty(ip.modelName))
            {
                if (ip.statusName != "Apply pending" || vinInVW_R_VEHICLE)
                {
                    StringBuilder whereCondition = new StringBuilder("WHERE RQ.PK_ID > 0");
                    if (ip.shiftName != "ALL")
                    {
                        whereCondition.Append(" AND SN.PK_ID = '" + ip.shiftName + "'");
                    }
                    if (ip.brandName != "ALL")
                    {
                        whereCondition.Append(" AND BRAND_NAME = '" + ip.brandName + "'");
                    }
                    if (ip.engineName != "ALL")
                    {
                        whereCondition.Append(" AND ENGINE_NAME = '" + ip.engineName + "'");
                    }
                    if (ip.suffixName != "ALL")
                    {
                        if (ip.suffixName.Length == 2)
                        {
                            whereCondition.Append(" AND VW.SUFFIX_CD = '" + ip.suffixName + "'");
                        }
                        else
                        {
                            whereCondition.Append(" AND CONCAT(VW.SUFFIX_CD, VW.MANUAL_CD) = '" + ip.suffixName + "'");
                        }
                        //whereCondition.Append(" AND CONCAT(VW.SUFFIX_CD,VW.MANUAL_CD) = '" + ip.suffixName + "'");
                    }

                    if (ip.colorName != "ALL")
                    {
                        whereCondition.Append(" AND COLOR_CD = '" + ip.colorName + "'");
                    }
                    if (!string.IsNullOrEmpty(ip.vin))
                    {
                        whereCondition.Append(" AND QV.VIN = '" + ip.vin + "'");
                    }
                    if (!string.IsNullOrEmpty(ip.bodyNo))
                    {
                        whereCondition.Append(" AND BODY_NO = '" + ip.bodyNo + "'");
                    }
                    if (!string.IsNullOrEmpty(ip.assyNo))
                    {
                        whereCondition.Append(" AND ASSEMBLY_SEQ_NO = '" + ip.assyNo + "'");
                    }
                    if (ip.statusName != "ALL")
                    {
                        whereCondition.Append(" AND QV.QHOLD_APPLY_STATUS = '" + ip.statusName + "'");
                    }
                    if (ip.qholdNo > 0)
                    {
                        whereCondition.Append("AND QV.PK_ID_REASON = '" + ip.qholdNo + "'");
                    }
                    if (ip.modelName != "ALL")
                    {
                        whereCondition.Append(" AND MODEL_NAME = '" + ip.modelName + "'");
                    }
                    sqlQuery = $@"WITH DistinctVeh AS (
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
                                ROW_NUMBER() OVER (PARTITION BY VW.VIN ORDER BY QV.UPDATE_DATE DESC) AS rn,
                                       DV.DEFECT_NO, VW.MANUAL_CD
                            FROM 
                                VW_R_VEHICLE VW
                            JOIN TB_M_QHOLDLOG_VIN QV ON VW.VIN = QV.VIN
                            JOIN TB_M_REASON_QHOLD RQ ON QV.PK_ID_REASON = RQ.PK_ID
                            LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                            JOIN TB_M_SUFFIX_MASTER S ON VW.SUFFIX_CD = S.VEHICLE_SUFFIX_CODE and S.PK_ID_KATASHIKI = KM1.PK_ID
                            JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID 
                            JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID 
                            JOIN TB_M_SHIFT_MASTER SN ON RQ.SHIFT_NAME = SN.SHIFT_NAME
                            LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                            LEFT JOIN VW_R_VEH_DEFECT_H DV ON VW.PK_ID = DV.PK_ID_VEHICLE AND QV.PK_ID_REASON = DV.PK_ID_QHOLD_NO
                            {whereCondition} )
                            SELECT BRAND_NAME, MODEL_NAME, VIN, BODY_NO, ASSEMBLY_SEQ_NO, SUFFIX_CD, ENGINE_NAME, COLOR_CD,
                                           UPDATE_ON, QHOLD_APPLY_DATETIME, KAKU_STATUS, PK_ID, QHOLD_APPLY_STATUS, UPDATE_BY, UPDATE_DATE, SHIFT_NAME, DEFECT_NO, REPLACE(COALESCE(SUFFIX_CD + '-', '') + MANUAL_CD, '-', '') AS SUFFIX_MANUAL_CD
                                    FROM DistinctVeh WHERE rn = 1";
                }
                else
                {
                    StringBuilder whereCondition = new StringBuilder("WHERE  1=1");
                    if (ip.qholdNo > 0)
                    {
                        whereCondition.Append("AND QV.PK_ID_REASON = '" + ip.qholdNo + "'");
                    }
                    if (!string.IsNullOrEmpty(ip.vin))
                    {
                        whereCondition.Append($" AND VIN = '{ip.vin}'");
                    }
                    if (ip.statusName == "Apply pending")
                    {
                        whereCondition.Append(" AND QHOLD_APPLY_STATUS = 'Apply pending'");
                    }
                    sqlQuery = $@"
                              SELECT 
                           NULL AS BRAND_NAME,               
                           NULL AS MODEL_NAME,
                           VIN,
                           NULL AS BODY_NO,
                           NULL AS ASSEMBLY_SEQ_NO,
                           NULL AS SUFFIX_MANUAL_CD,
                           NULL AS ENGINE_NAME,
                           NULL AS COLOR_CD,
                           NULL AS UPDATE_ON,
                           NULL AS KAKU_STATUS,
                           NULL AS PK_ID,
                           QHOLD_APPLY_STATUS,
                           NULL AS QHOLD_APPLY_DATETIME,
                           NULL AS UPDATE_BY,
                           NULL AS UPDATE_DATE,
                           NULL AS SHIFT_NAME,
                           NULL AS DEFECT_NO
                       FROM TB_M_QHOLDLOG_VIN QV
                       JOIN TB_M_REASON_QHOLD RQ ON QV.PK_ID_REASON = RQ.PK_ID
                              {whereCondition}";
                }
                System.Data.DataTable subDetailsTable = new System.Data.DataTable();
                rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref subDetailsTable);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (DataRow row in subDetailsTable.Rows)
                {
                    vehicleDetailLists.Add(new VehicleDetailList
                    {
                        PK_ID = row["PK_ID"] != DBNull.Value ? (decimal)row["PK_ID"] : 0,
                        BRAND_NAME = row["BRAND_NAME"]?.ToString(),
                        MODEL_NAME = row["MODEL_NAME"]?.ToString(),
                        VIN = row["VIN"]?.ToString(),
                        BODY_NO = row["BODY_NO"]?.ToString(),
                        ASSEMBLY_SEQ_NO = row["ASSEMBLY_SEQ_NO"]?.ToString(),
                        SUFFIX_CD = row["SUFFIX_MANUAL_CD"]?.ToString(),
                        ENGINE_NAME = row["ENGINE_NAME"]?.ToString(),
                        COLOR_CD = row["COLOR_CD"]?.ToString(),
                        UPDATE_ON = row["UPDATE_ON"] != DBNull.Value ? (DateTime?)row["UPDATE_ON"] : null,
                        QHOLD_APPLY_STATUS = row["QHOLD_APPLY_STATUS"]?.ToString(),
                        QHOLD_APPLY_DATETIME = row["QHOLD_APPLY_DATETIME"] != DBNull.Value ? (DateTime?)row["QHOLD_APPLY_DATETIME"] : null,
                        KAKU_STATUS = row["KAKU_STATUS"] != DBNull.Value && Convert.ToBoolean(row["KAKU_STATUS"]) ? "Yes" : "No",
                        UPDATE_BY = row["UPDATE_BY"]?.ToString(),
                        UPDATE_DATE = row["UPDATE_DATE"] != DBNull.Value ? (DateTime?)row["UPDATE_DATE"] : null,
                        SHIFT_NAME = row["SHIFT_NAME"]?.ToString(),
                        DEFECT_NO = row["DEFECT_NO"]?.ToString()
                    });
                }
            }
            op.subVinList = vehicleDetailLists;
            return rc;
        }


    }
}