using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.DefectDetailsInlineRepair;

namespace VDEM.Lib.BusinessLogic.DefectDetailsInlineRepair
{
    public class PostDefectDetailsInlineRepairBL : BusinessLogicBC
    {
        public PostDefectDetailsInlineRepairBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PostDefectDetailsInlineRepair(ref PostDefectDetailsInlineRepairIP ip, ref PostDefectDetailsInlineRepairOP op)
        {
            DataTable tmpDefectdetail = new DataTable();
            string SqlQuery = string.Empty;
            try
            {
                SqlQuery = @"  SELECT 
                                -- Vehicle & Subassembly Details
                                ISNULL(V.SUFFIX_CD, SUB.SUFFIX_CD) AS SUFFIX_CD,
                                ISNULL(V.COLOR_CD, SUB.COLOR_CD) AS COLOR_CD,
                                ISNULL(V.BODY_NO, SUB.BODY_NO) AS BODY_NO,
                                ISNULL(V.ASSEMBLY_SEQ_NO, SUB.ASSEMBLY_SEQ_NO) AS ASSEMBLY_SEQ_NO,
                                V.PK_ID AS PK_ID_VEHICLE,
                                SUB.PK_ID AS PK_ID_SUBASSEMBLY,
                                SUB.SUB_ASSEMBLY_PART_NUMBER,
                                V.VIN,
                                V.IS_VEHICLE_IN_QI,
                                -- Defect Details
                                D.CREATED_BY,
                                D.CREATED_DATE,
                                D.DEFECT_NO,
                                D.DEFECT_DESCRIPTION,
                                D.INSPECTION_CHECK_ITEM,
                                D.ABNORMILITY_CONDITION,
                                D.VEHICLE_AREA,
                                D.DEFECT_RANK,
                                D.DEFECT_RESP_SHOP,
                                D.DEFECT_CATAGORY,
                                D.DEFECT_PHOTO_PATH,
                                D.DECLARATION_TYPE,
                                PM.PROCESS_NAME,
                                D.PK_ID_SUB_ASSY_PART,
                                D.PK_ID_PROCESS,

                                CASE 
                                    WHEN D.DECLARATION_TYPE = 2 THEN D.PK_ID_CHECKITEM
                                    ELSE 0 
                                END AS PK_ID_CHECKITEM,
                                CASE 
                                    WHEN D.DECLARATION_TYPE = 2 THEN SCMA.SPEC_CHECK_ITEM_NAME
                                    ELSE NULL
                                END AS SPEC_CHECK_ITEM_NAME,
                                CASE 
                                    WHEN D.DECLARATION_TYPE = 2 THEN 
                                        CASE 
                                            WHEN SCMA.GALC_FLAG = 1 THEN SCMA.GALC_STD_FIELD 
                                            WHEN SCMA.GALC_FLAG = 0 AND SCMA.PART_SCAN_FLAG = 0 THEN SC.SPEC_CONDITION
                                            WHEN SCMA.GALC_FLAG = 0 AND SCMA.PART_SCAN_FLAG = 1 THEN SC.STANDARD_CONDITION
                                            ELSE NULL
                                        END 
                                    ELSE NULL
                                END AS SPEC_CONDITION,
                                CASE 
                                    WHEN D.DECLARATION_TYPE = 2 THEN 
                                        CASE 
                                            WHEN SCMA.GALC_FLAG = 1 THEN 'Standard GALC Number ' 
                                            WHEN SCMA.GALC_FLAG = 0 AND SCMA.PART_SCAN_FLAG = 0 THEN 'Standard Spec Condition'
                                            WHEN SCMA.GALC_FLAG = 0 AND SCMA.PART_SCAN_FLAG = 1 THEN 'Standard Part Number'
                                            ELSE NULL
                                        END 
                                    ELSE NULL
                                END AS SPEC_CONDITION_LABEL,
                                CASE 
                                    WHEN D.DECLARATION_TYPE = 2 THEN SC.PHOTO_PATH
                                    ELSE NULL
                                END AS PHOTO_PATH
                            FROM TB_R_VEH_DEFECT_H D
                            LEFT JOIN TB_R_VEHICLE V ON D.PK_ID_VEHICLE = V.PK_ID 
                            LEFT JOIN TB_R_SUBASSEMBLY SUB ON D.PK_ID_SUBASSEMBLY = SUB.PK_ID
                            JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = D.PK_ID_PROCESS
                            -- Join Specification Check Mapping (Only when DECLARATION_TYPE = 2)
                            LEFT JOIN TB_M_SPEC_CHECKLIST_MAPPING SCM 
                                ON D.PK_ID_SPEC_CHECK_ITEM_MAP = SCM.PK_ID
                            LEFT JOIN TB_M_SPEC_CONDITION SC 
                                ON SCM.PK_ID_STANDARD_SPEC = SC.PK_ID 
                            LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCMA
	                            ON SCM.PK_ID_SPEC_CHECK_ITEM = SCMA.PK_ID
                            WHERE D.PK_ID = {0}";

                List<String> sParams = new List<String>();
                sParams.Add(ip.PK_ID_VEH_DEFECT_H.ToString());
                SqlQuery = string.Format(SqlQuery, sParams.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectdetail);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpDefectdetail.Rows != null && tmpDefectdetail.Rows.Count > 0)
                {
                    op.BODY_NO = tmpDefectdetail.Rows[0]["BODY_NO"].ToString();
                    op.VIN = Convert.ToString(tmpDefectdetail.Rows[0]["VIN"].ToString());
                    op.ASSEMBLY_SEQ_NO = tmpDefectdetail.Rows[0]["ASSEMBLY_SEQ_NO"].ToString();
                    op.SUFFIX_CD = tmpDefectdetail.Rows[0]["SUFFIX_CD"].ToString();
                    op.COLOR_CD = tmpDefectdetail.Rows[0]["COLOR_CD"].ToString();
                    op.CREATED_BY = tmpDefectdetail.Rows[0]["CREATED_BY"].ToString();
                    op.CREATED_DATE = Convert.ToDateTime(tmpDefectdetail.Rows[0]["CREATED_DATE"])
                      .ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    op.DEFECT_NO = tmpDefectdetail.Rows[0]["DEFECT_NO"].ToString();
                    op.DEFECT_DESCRIPTION = tmpDefectdetail.Rows[0]["DEFECT_DESCRIPTION"].ToString();
                    op.INSPECTION_CHECK_ITEM = tmpDefectdetail.Rows[0]["INSPECTION_CHECK_ITEM"].ToString();
                    op.ABNORMILITY_CONDITION = tmpDefectdetail.Rows[0]["ABNORMILITY_CONDITION"].ToString();
                    op.VEHICLE_AREA = tmpDefectdetail.Rows[0]["VEHICLE_AREA"].ToString();
                    op.DEFECT_RANK = tmpDefectdetail.Rows[0]["DEFECT_RANK"].ToString(); 
                    op.DEFECT_RESP_SHOP = tmpDefectdetail.Rows[0]["DEFECT_RESP_SHOP"].ToString();
                    op.DEFECT_CATAGORY = tmpDefectdetail.Rows[0]["DEFECT_CATAGORY"].ToString();
                    op.DEFECT_PHOTO_PATH = tmpDefectdetail.Rows[0]["DEFECT_PHOTO_PATH"].ToString();
                    op.PROCESS_NAME= tmpDefectdetail.Rows[0]["PROCESS_NAME"].ToString() ;
                    op.IS_VEHICLE_IN_QI = tmpDefectdetail.Rows[0]["IS_VEHICLE_IN_QI"] == DBNull.Value ? false: Convert.ToBoolean(tmpDefectdetail.Rows[0]["IS_VEHICLE_IN_QI"]); 
                    op.DECLARATION_TYPE = Convert.ToInt32(tmpDefectdetail.Rows[0]["DECLARATION_TYPE"].ToString());
                    op.SUB_ASSEMBLY_PART_NUMBER = Convert.ToString(tmpDefectdetail.Rows[0]["SUB_ASSEMBLY_PART_NUMBER"].ToString());
                    op.PK_ID_CHECKITEM =Convert.ToInt32( tmpDefectdetail.Rows[0]["PK_ID_CHECKITEM"].ToString());
                    op.SPEC_CONDITION = tmpDefectdetail.Rows[0]["SPEC_CONDITION"].ToString();
                    op.PHOTO_PATH = tmpDefectdetail.Rows[0]["PHOTO_PATH"].ToString();
                    op.SPEC_CHECK_ITEM_NAME = tmpDefectdetail.Rows[0]["SPEC_CHECK_ITEM_NAME"].ToString();
                    op.SPEC_CONDITION_LABEL = tmpDefectdetail.Rows[0]["SPEC_CONDITION_LABEL"].ToString();
                    if (tmpDefectdetail.Rows[0]["PK_ID_SUB_ASSY_PART"] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(tmpDefectdetail.Rows[0]["PK_ID_SUB_ASSY_PART"].ToString()))
                    {
                        op.PK_ID_SUB_ASSY_PART = Convert.ToDecimal(tmpDefectdetail.Rows[0]["PK_ID_SUB_ASSY_PART"].ToString());
                    }
                    else
                    {
                        op.PK_ID_SUB_ASSY_PART = 0;
                    }
                    op.PK_ID_PROCESS = Convert.ToDecimal(tmpDefectdetail.Rows[0]["PK_ID_PROCESS"].ToString());
                    if (!string.IsNullOrWhiteSpace(op.DEFECT_PHOTO_PATH))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(op.DEFECT_PHOTO_PATH);
                        if (syncFile != null)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(syncFile.FullName);
                            op.DEFECT_PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            op.DEFECT_PHOTO_PATH = "";
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(op.PHOTO_PATH))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(op.PHOTO_PATH);
                        if (syncFile != null)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(syncFile.FullName);
                            op.PHOTO_PATH = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            op.PHOTO_PATH = "";
                        }
                    }
                    if(op.DECLARATION_TYPE == 9)
                    {
                        if (op.DEFECT_DESCRIPTION.Contains("Suffix Mismatch")|| op.DEFECT_DESCRIPTION.Contains("Color Mismatch"))
                        {
                            var parts = op.DEFECT_DESCRIPTION.Split(':');
                            if (parts.Length > 1)
                            {
                                op.ACTUAL_CONDITION = parts[1].Trim(); // This will give you the GlobalVehicleSuffix
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
            }

            return rc;
        }
    }
}
