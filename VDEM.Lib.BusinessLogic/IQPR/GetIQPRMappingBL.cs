using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using System.IO;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRMappingBL : BusinessLogicBC
    {
        public GetIQPRMappingBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for IQPR list
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for IQPR list</returns>
        public int GetIQPRMapping(ref GetIQPRListIP ip, ref GetIQPRListOP op)
        {
            DataTable tmpiqpr = new DataTable();
            string SqlQuery1 = @"SELECT PK_ID, IQPR_NO, 
                                CASE 
                                    WHEN DEFECT_TITLE IS NULL THEN DEFECT_DESCRIPTION
                                    WHEN DEFECT_TITLE = '' THEN DEFECT_DESCRIPTION
                                    ELSE DEFECT_TITLE
                                END AS DEFECT_TITLE
                                FROM TB_M_IQPR_GENERATION ";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpiqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpiqpr.Rows != null && tmpiqpr.Rows.Count > 0)
            {
                foreach (DataRow row in tmpiqpr.Rows)
                {
                    IQPRDATA data = new IQPRDATA();
                    data.PK_ID = (decimal)row["PK_ID"];
                    data.IQPR_NO = row["IQPR_NO"].ToString();
                    data.DEFECT_TITLE = row["DEFECT_TITLE"].ToString();
                    op.iqprData.Add(data);
                }
            }

            List<TB_M_IQPR_MAPPING> tmpMapping = new List<TB_M_IQPR_MAPPING>();
            whereCondition = "WHERE PK_ID_IQPR_GEN = " + ip.shift + " and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapping);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            GetIQPRGenerationDetailBL BL = new GetIQPRGenerationDetailBL(ref dbc);
            op.headerData = BL.getIqprHeaderData(ip.shift);

            if (tmpMapping.Count > 0)
            {
                List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
                whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1  order by VEHICLE_SUFFIX_CODE ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.suffixMaster = tmpSuffix;

                List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
                whereCondition = " Where PK_ID > 0 order by VEHICLE_MANUAL_CODE ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpMan)
                {
                    item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
                }

                op.tmpMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).ToList();

                List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
                whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by KATASHIKI_CD ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.katashikiMaster = tmpKatashiki;

                List<TB_M_BRAND_NAME> tmpBrandName = new List<TB_M_BRAND_NAME>();
                whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by BRAND_NAME ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrandName);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.brandMaster = tmpBrandName;

                

                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.lineMaster = tmpLine;

                string mappedIds = string.Join(",", tmpMapping.Select(x => x.MAPPED_PK_ID));

                List<TB_M_IQPR_GENERATION> tmpIqpr = new List<TB_M_IQPR_GENERATION>();
                whereCondition = "WHERE PK_ID in (" + mappedIds + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string inputValues = string.Join(",", tmpIqpr.Select(x => x.PK_ID));

                List<TB_M_IQPR_STATUS> tmpStatus = new List<TB_M_IQPR_STATUS>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + inputValues + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpStatus);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.iqprStatus = tmpStatus;

                string inputValues2 = string.Join(",", tmpIqpr.Select(x => x.PK_ID_DEFECT_H));

                List<CHECKITEM> defectHValues = new List<CHECKITEM>();

                if (inputValues2 != "")
                {
                    DataTable tmpDefects = new DataTable();
                    string SqlQuery = @"SELECT VW.DEFECT_NO, VW.PK_ID,
                                    CASE DECLARATION_TYPE 
                                    WHEN 1 THEN (SELECT PK_ID_DEFECT_PRIORITY FROM TB_M_INSP_CHECKITEM WHERE PK_ID = VW.PK_ID_CHECKITEM) 
                                    WHEN 2 THEN (SELECT 
                                                CASE ISNULL(PK_ID_DEFECT_PRIORITY, 0) WHEN 0 THEN 0  
			                                    ELSE PK_ID_DEFECT_PRIORITY END AS PK_ID_DEFECT_PRIORITY
                                                FROM TB_M_SPEC_CHECKLIST_MASTER WHERE PK_ID = VW.PK_ID_CHECKITEM) 
                                    ELSE 0
                                    END AS SLNO
                                    FROM VW_R_VEH_DEFECT_H VW WHERE VW.PK_ID IN (" + inputValues2 + ")";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefects);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpDefects.Rows != null && tmpDefects.Rows.Count > 0)
                    {
                        foreach (DataRow row in tmpDefects.Rows)
                        {
                            CHECKITEM tmpkt = new CHECKITEM();
                            tmpkt.PK_ID = Convert.ToInt32(row["PK_ID"]);
                            tmpkt.PRIORITY_VALUE = Convert.ToInt32(row["SLNO"]);
                            defectHValues.Add(tmpkt);
                        }
                    }
                }

                List<TB_M_IQPR_MAPPING> tmpMapp = new List<TB_M_IQPR_MAPPING>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + inputValues + ") and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in tmpIqpr)
                {
                    IQPRLIST list = new IQPRLIST();
                    list.PK_ID_DEFECT_H = item.PK_ID;
                    list.DEFECT_CREATED_DATE = item.DEFECT_CREATED_DATE;
                    list.SHIFT = item.SHIFT;
                    list.COLOUR = item.COLOUR;
                    list.SUFFIX = item.SUFFIX;
                    list.VIN = item.VIN;
                    list.IQPR_NO = item.IQPR_NO;
                    list.DEFECT_RESP = item.DEFECT_RESP;
                    list.DEFECT_RANK = item.DEFECT_RANK;
                    list.DEFECT_TITLE = item.DEFECT_TITLE;
                    list.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION;
                    list.REPLY_DUE_DATE = item.REPLY_DUE_DATE;
                    list.DEFECT_IMAGE = item.DEFECT_IMAGE;
                    list.BODY_NO = item.BODY_NO;
                    list.LINE = tmpLine.SingleOrDefault(x=>x.LINE_CODE.ToUpper() == item.DEFECT_IDENTIFIED_LINE.ToUpper()).LINE_NAME;
                    list.ABNORMAL_CONDITION = item.ABNORMAL_CONDITION;
                    list.priorityId = item.PK_ID_DEFECT_H != 0 ?
                                defectHValues.SingleOrDefault(x => x.PK_ID == item.PK_ID_DEFECT_H).PRIORITY_VALUE
                                : 0;
                    list.RepeatCount = tmpMapping.Where(x => x.PK_ID_IQPR_GEN == item.PK_ID).Count();
                    op.IQPRList.Add(list);
                }
                System.Threading.Tasks.Parallel.ForEach(op.IQPRList, (list) =>
                {
                    if (!string.IsNullOrWhiteSpace(list.DEFECT_IMAGE))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(list.DEFECT_IMAGE);

                        if (syncFile.Exists)
                        {
                            byte[] fileByteArr = System.IO.File.ReadAllBytes(list.DEFECT_IMAGE);
                            list.DEFECT_IMAGE = Convert.ToBase64String(fileByteArr);
                        }
                        else
                        {
                            list.DEFECT_IMAGE = "";
                        }
                    }
                });

                List<TB_M_IQPR_AUDIT> tmpAudit = new List<TB_M_IQPR_AUDIT>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + inputValues + ") and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAudit);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.iqprAudit = tmpAudit;

                foreach (var item in op.IQPRList)
                {
                    string folderPath = Path.Combine(ip.applicationPath, item.IQPR_NO);
                    if (Directory.Exists(folderPath))
                    {
                        item.isFilePresent = Directory.GetFiles(folderPath).Count() > 0 ? false : true;
                    }
                }
            }
            return rc;
        }

        public int GetIQPRTransaction(ref GetIQPRListIP ip, ref GetIQPRListOP op)
        {
            TB_M_IQPR_GENERATION tmpGen = new TB_M_IQPR_GENERATION();
            whereCondition = "WHERE IQPR_NO = '" + ip.shift + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpGen.PK_ID != 0)
            {
                List<TB_M_IQPR_TRANSACTION> tmpTrans = new List<TB_M_IQPR_TRANSACTION>();
                whereCondition = "WHERE PK_ID_IQPR_GEN = " + tmpGen.PK_ID.ToString() + " order by CREATED_DATE desc";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTrans);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.transactionData = tmpTrans;
            }

            return rc;
        }
    }
}
