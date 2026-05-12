using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRGenerationDetailBL : BusinessLogicBC
    {
        public GetIQPRGenerationDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        public int GetIQPRGenerationDetail(ref GetIQPRGenerationDetailIP ip, ref GetIQPRGenerationDetailOP op)
        {
            TB_M_IQPR_GENERATION tmpIqpr = new TB_M_IQPR_GENERATION();
            whereCondition = ip.hasDefect ? "Where PK_ID_DEFECT_H = " + ip.pkId : "Where PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.hasDefect && tmpIqpr.PK_ID == 0)
            {
                DataTable tmpDefect = new DataTable();
                string SqlQuery = $@"select PLANT_NAME , MODEL_NAME AS MODEL, VDH.CREATED_DATE AS DEFECT_CREATED_DATE,
                                    SUBSTRING(DEFECT_NO, CHARINDEX('-', DEFECT_NO) + 1, 1) AS SHIFT,VW.ASSEMBLY_SEQ_NO AS ASSY_NO,
                                    VW.BODY_NO , VW.COLOR_CD AS COLOUR, CONCAT(VW.SUFFIX_CD, VW.MANUAL_CD) AS SUFFIX , VW.VIN,
                                    VDH.CREATED_DATE AS PROBLEM_DATE , DEFECT_DETAILS.DEFECT_RESP_SHOP_NAME AS DEFECT_RESP,
                                    CASE ISNULL(DEFECT_DETAILS.DEFECT_RANK_NAME , 'EMPTY') WHEN 'EMPTY' THEN VDH.DEFECT_RANK
                                    ELSE DEFECT_DETAILS.DEFECT_RANK_NAME END AS DEFECT_RANK ,
                                    VDH.CREATED_BY AS DEFECT_IDENTIFIED_BY,
                                    VDH.DEFECT_CATAGORY AS DEFECT_CATEGORY,
                                    SUBSTRING(VDH.DEFECT_NO, 1, 2) AS DEFECT_IDENTIFIED_LINE,
                                    CASE VDH.DECLARATION_TYPE 
                                        WHEN 3 THEN VDH.DEFECT_DESCRIPTION
                                        WHEN 4 THEN VDH.DEFECT_DESCRIPTION
                                        WHEN 7 THEN VDH.DEFECT_DESCRIPTION
                                    ELSE VDH.INSPECTION_CHECK_ITEM END AS DEFECT_TITLE,
                                    VDH.DEFECT_PHOTO_PATH as DEFECT_IMAGE,
									CASE WHEN SPEC_DETAILS.ABNORMAL_CONDITION_FROM_AGP IS NOT NULL or SPEC_DETAILS.ABNORMAL_CONDITION_FROM_SC IS NOT NULL THEN
                                    CASE WHEN SPEC_DETAILS.ABNORMAL_CONDITION_FROM_AGP IS NOT NULL THEN SPEC_DETAILS.ABNORMAL_CONDITION_FROM_AGP
									ELSE SPEC_DETAILS.ABNORMAL_CONDITION_FROM_SC END 
                                    ELSE CASE WHEN SC.AB_CONDITION IS NULL AND SPEC_DETAILS.ABNORMAL_CONDITION_FROM_SC IS NULL THEN SC.AB_CONDITION
									ELSE VDH.ABNORMILITY_CONDITION END END  AS ABNORMAL_CONDITION,
                                    CASE WHEN SC.PART_SCAN_FLAG =0 or SC.PART_SCAN_FLAG IS NULL or (VDH.PK_ID_SELECTED_SPEC_CON = 0 and VDH.PK_ID_CHEKITEM_GR_ABR_CON=0)
									THEN SC.SPEC_CONDITION
									ELSE  VDH.DEFECT_DESCRIPTION END as SPEC_CONDITION
                                    from VW_R_VEH_DEFECT_H VDH
                                    LEFT JOIN VW_R_VEHICLE VW ON VW.PK_ID = VDH.PK_ID_VEHICLE 
                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM on replace(KM.KATASHIKI_CD,'-','') = replace(VW.MODEL_CD,'-','')
                                    LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD and KM.PK_ID = SM.PK_ID_KATASHIKI
                                    LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = SM.PK_ID_PLANT
                                    LEFT JOIN TB_M_MODEL_MASTER MM ON MM.PK_ID = SM.PK_ID_MODEL
                                    OUTER APPLY(SELECT TOP 1  DRM.DEFECT_RESP_SHOP_NAME , DRK.DEFECT_RANK_NAME FROM VW_R_VEH_DEFECT_D VDD
                                    LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = VDD.PK_ID_RESP_SHOP
                                    LEFT JOIN TB_M_DEFECT_RANK_MASTER DRK ON DRK.PK_ID = VDD.PK_ID_RANK
                                    WHERE VDD.PK_ID_VEH_DEFECT = VDH.PK_ID 
                                    ORDER BY VDD.PK_ID DESC
                                    )DEFECT_DETAILS
									OUTER APPLY(
									SELECT CASE WHEN (VDH.PK_ID_SELECTED_SPEC_CON = 0 OR VDH.PK_ID_SELECTED_SPEC_CON IS NULL) OR ((VDH.PK_ID_SELECTED_SPEC_CON = 0 OR VDH.PK_ID_SELECTED_SPEC_CON IS NULL) AND (VDH.PK_ID_CHEKITEM_GR_ABR_CON = 0 OR VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NULL)) THEN VDH.ABNORMILITY_CONDITION ELSE  AC.ABNORMAL_CONDITION_NAME END AS ABNORMAL_CONDITION_FROM_AGP,
									CASE WHEN VDH.PK_ID_CHEKITEM_GR_ABR_CON=0 THEN AC2.ABNORMAL_CONDITION_NAME ELSE AC1.ABNORMAL_CONDITION_NAME END AS ABNORMAL_CONDITION_FROM_SC
									FROM VW_R_VEH_DEFECT_H VDH
									LEFT JOIN TB_M_SPEC_CONDITION SC ON VDH.PK_ID_SELECTED_SPEC_CON IS NOT NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND SC.PK_ID = VDH.PK_ID_SELECTED_SPEC_CON
									LEFT JOIN TB_M_CHKITEM_GR_ABNORML_CON_MAP AGP ON VDH.PK_ID_SELECTED_SPEC_CON IS NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NOT NULL AND AGP.PK_ID = VDH.PK_ID_CHEKITEM_GR_ABR_CON
									LEFT JOIN TB_M_ABNORMAL_CONDITION AC ON VDH.PK_ID_SELECTED_SPEC_CON IS NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NOT NULL AND AC.PK_ID = AGP.PK_ID_ABNORMAL_CONDITION
									LEFT JOIN TB_M_ABNORMAL_CONDITION AC1 ON VDH.PK_ID_SELECTED_SPEC_CON IS NOT NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND AC1.ABNORMAL_CONDITION_NAME = SC.AB_CONDITION --COLLATE Latin1_General_BIN
									LEFT JOIN TB_M_SPEC_CONDITION SC1 ON VDH.PK_ID_SELECTED_SPEC_CON IS NOT NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NOT NULL AND SC1.PK_ID = VDH.PK_ID_SELECTED_SPEC_CON
									LEFT JOIN TB_M_ABNORMAL_CONDITION AC2 ON VDH.PK_ID_SELECTED_SPEC_CON IS NOT NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NOT NULL AND AC2.ABNORMAL_CONDITION_NAME = SC1.AB_CONDITION
									WHERE VDH.PK_ID = {ip.pkId} -- AND (
											--(VDH.PK_ID_SELECTED_SPEC_CON IS NOT NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NULL AND SC.AB_CONDITION COLLATE Latin1_General_BIN = AC1.ABNORMAL_CONDITION_NAME COLLATE Latin1_General_BIN)
											--OR
											--(VDH.PK_ID_SELECTED_SPEC_CON IS NULL AND VDH.PK_ID_CHEKITEM_GR_ABR_CON IS NOT NULL AND AC.ABNORMAL_CONDITION_NAME COLLATE Latin1_General_BIN IS NOT NULL)
									--)
                                    )SPEC_DETAILS
                                    OUTER APPLY(
										SELECT SC.SPEC_CONDITION,SCM.PART_SCAN_FLAG,SC.AB_CONDITION FROM VW_R_VEH_DEFECT_H VDH
										JOIN TB_M_SPEC_CONDITION SC ON SC.PK_ID = VDH.PK_ID_SELECTED_SPEC_CON
                                        JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID= SC.PK_ID_SPEC_CHECKITEM
										WHERE VDH.PK_ID = {ip.pkId}
									)SC
                                    where vdh.PK_ID = {ip.pkId}";
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefect);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpDefect.Rows != null && tmpDefect.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefect.Rows)
                    {
                        TB_M_IQPR_GENERATION newIqpr = new TB_M_IQPR_GENERATION();
                        newIqpr.PLANT_NAME = row["PLANT_NAME"].ToString();
                        newIqpr.MODEL = row["MODEL"].ToString();
                        newIqpr.DEFECT_CREATED_DATE = (DateTime)row["DEFECT_CREATED_DATE"];
                        newIqpr.SHIFT = row["SHIFT"].ToString();
                        newIqpr.ASSY_NO = row["ASSY_NO"].ToString();
                        newIqpr.BODY_NO = row["BODY_NO"].ToString();
                        newIqpr.COLOUR = row["COLOUR"].ToString();
                        newIqpr.SUFFIX = row["SUFFIX"].ToString();
                        newIqpr.VIN = row["VIN"].ToString();
                        newIqpr.PROBLEM_DATE = (DateTime)row["PROBLEM_DATE"];
                        newIqpr.DEFECT_RESP = row["DEFECT_RESP"].ToString();
                        newIqpr.DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        newIqpr.DEFECT_IDENTIFIED_BY = row["DEFECT_IDENTIFIED_BY"].ToString();
                        newIqpr.DEFECT_IDENTIFIED_LINE = row["DEFECT_IDENTIFIED_LINE"].ToString().ToUpper();
                        newIqpr.DEFECT_CATEGORY = row["DEFECT_CATEGORY"].ToString();
                        newIqpr.DEFECT_TITLE = row["DEFECT_TITLE"].ToString();
                        newIqpr.DEFECT_IMAGE = row["DEFECT_IMAGE"].ToString();
                        newIqpr.ABNORMAL_CONDITION = row["ABNORMAL_CONDITION"].ToString();
                        newIqpr.SPEC_CONDITION = row["SPEC_CONDITION"].ToString() ;
                        op.iqprGeneration = newIqpr;
                    }
                    if (!String.IsNullOrEmpty(op.iqprGeneration.DEFECT_IMAGE))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(op.iqprGeneration.DEFECT_IMAGE);

                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(op.iqprGeneration.DEFECT_IMAGE);
                            op.iqprGeneration.DEFECT_IMAGE = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            op.iqprGeneration.DEFECT_IMAGE = string.Empty;
                        }
                    }
                    else
                    {
                        op.iqprGeneration.DEFECT_IMAGE = string.Empty;
                    }
                }
            }
            else
            {
                op.iqprGeneration = tmpIqpr;
                if (!String.IsNullOrEmpty(op.iqprGeneration.DEFECT_IMAGE)) { 
                System.IO.FileInfo syncFile = new System.IO.FileInfo(op.iqprGeneration.DEFECT_IMAGE);

                if (syncFile.Exists)
                {
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(op.iqprGeneration.DEFECT_IMAGE);
                    op.iqprGeneration.DEFECT_IMAGE = Convert.ToBase64String(filebyteArr);
                }
                else
                {
                    op.iqprGeneration.DEFECT_IMAGE = string.Empty;
                }
                }

                List<TB_M_IQPR_MAPPING> tmpMapping = new List<TB_M_IQPR_MAPPING>();
                whereCondition = "Where PK_ID_IQPR_GEN = " + op.iqprGeneration.PK_ID.ToString() + " and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapping);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpMapping.Count > 0)
                {
                    string inputValues = string.Join(",", tmpMapping.Select(x => x.MAPPED_PK_ID));

                    List<TB_M_IQPR_GENERATION> tmpObtValues = new List<TB_M_IQPR_GENERATION>();
                    whereCondition = "Where PK_ID in (" + inputValues + ") ORDER BY DEFECT_CREATED_DATE DESC";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpObtValues);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    foreach (var item in tmpObtValues)
                    {
                        PAST_DATA data = new PAST_DATA();
                        data.iqprNo = item.IQPR_NO;
                        data.iqprDate = item.DEFECT_CREATED_DATE;
                        data.PK_ID = item.PK_ID;
                        op.iqprPastData.Add(data);
                    }
                }
            }

            TB_M_IQPR_STATUS tmpSTatus = new TB_M_IQPR_STATUS();
            whereCondition = "Where PK_ID_IQPR_GEN = " + op.iqprGeneration.PK_ID.ToString()+" AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSTatus);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprStatus = tmpSTatus;

            IQPR_HEADER_DATA dataItem = new IQPR_HEADER_DATA();
            dataItem.DEFECT_TITLE = op.iqprGeneration.DEFECT_TITLE;
            dataItem.ABNORMAL_CONDITION = op.iqprGeneration.ABNORMAL_CONDITION;
            dataItem.SPEC_CONDITION = op.iqprGeneration.SPEC_CONDITION;
            dataItem.DEFECT_DESCRIPTION = op.iqprGeneration.DEFECT_DESCRIPTION;
            dataItem.DEFECT_CATEGORY = op.iqprGeneration.DEFECT_CATEGORY;
            dataItem.IQPR_NO = op.iqprGeneration.IQPR_NO;
            dataItem.RANK = op.iqprGeneration.DEFECT_RANK;
            dataItem.RESP = op.iqprGeneration.DEFECT_RESP;
            dataItem.LINE = op.iqprGeneration.DEFECT_IDENTIFIED_LINE;
            op.headerData = dataItem;

            List<TB_M_IQPR_TRANSACTION> tmpTransaction = new List<TB_M_IQPR_TRANSACTION>();
            whereCondition = "Where PK_ID_IQPR_GEN = " + op.iqprGeneration.PK_ID.ToString();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransaction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.transaction = tmpTransaction;

            return rc;
        }

        public IQPR_HEADER_DATA getIqprHeaderData(string pkid)
        {
            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "Where PK_ID > 0 AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);

            IQPR_HEADER_DATA data = new IQPR_HEADER_DATA();
            TB_M_IQPR_GENERATION tmpData = new TB_M_IQPR_GENERATION();
            whereCondition = "Where PK_ID = " + pkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
            data.DEFECT_TITLE = tmpData.DEFECT_TITLE;
            data.ABNORMAL_CONDITION = tmpData.ABNORMAL_CONDITION;
            data.SPEC_CONDITION = tmpData.SPEC_CONDITION;
            data.DEFECT_DESCRIPTION = tmpData.DEFECT_DESCRIPTION;
            data.DEFECT_CATEGORY = tmpData.DEFECT_CATEGORY;
            data.IQPR_NO = tmpData.IQPR_NO;
            data.RANK = tmpData.DEFECT_RANK;
            data.RESP = tmpData.DEFECT_RESP;
            data.LINE = tmpLine.SingleOrDefault(x => x.LINE_CODE == tmpData.DEFECT_IDENTIFIED_LINE.ToUpper()).LINE_NAME;
            return data;
        }

        public int GetVehicleDetails(ref GetIQPRGenerationDetailIP ip, ref GetIQPRGenerationDetailOP op)
        {
            DataTable oData = new DataTable();
            string strQuery = @"select BODY_NO, ASSEMBLY_SEQ_NO , CONCAT(SUFFIX_CD,MANUAL_CD) AS SUFFIX, COLOR_CD, SHIFTNAME.SHIFT_NAME AS SHIFT_NAME, VIN, PK_ID,
                                PLANT_NAME , MODEL_NAME
                                from VW_R_VEHICLE VR
                                OUTER APPLY(
	                                SELECT MM.MODEL_NAME , PM.PLANT_NAME FROM TB_M_SUFFIX_MASTER  SM 
                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SM.PK_ID_KATASHIKI
	                                LEFT JOIN TB_M_MODEL_MASTER MM ON MM.PK_ID = SM.PK_ID_MODEL
	                                LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = SM.PK_ID_PLANT
	                                WHERE SM.VEHICLE_SUFFIX_CODE = VR.SUFFIX_CD and replace(KM.KATASHIKI_CD,'-','') = replace(VR.MODEL_CD,'-','')
                                )PLANTDETAILS
                                OUTER APPLY(
	                                SELECT SHIFT_NAME FROM TB_M_SHIFT_MASTER WHERE PK_ID = 
	                                (SELECT PK_ID_SHIFT FROM TB_M_CALENDER_MASTER
	                                WHERE FROM_DATE <= getdate() AND TO_DATE >= getdate() AND PK_ID_SHIFT_TIMING = (SELECT TOP 1 PK_ID FROM TB_M_SHIFT_TIMING_MASTER
	                                WHERE CONVERT(TIME,FROM_TIME) <= CAST(getdate() AS TIME) AND CONVERT(TIME,TO_TIME) >= CAST(getdate() AS TIME)))
                                )SHIFTNAME
                                WHERE ISNULL(VR.MANUAL_CD,'')<>'' AND VR.VIN = '" + ip.pkId + "'";
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (oData.Rows != null && oData.Rows.Count > 0)
            {
                foreach (DataRow row in oData.Rows)
                {
                    VEHICLE_DATA tmpVehicle = new VEHICLE_DATA();
                    tmpVehicle.BODY_NO = row["BODY_NO"].ToString();
                    tmpVehicle.ASSY_NO = row["ASSEMBLY_SEQ_NO"].ToString();
                    tmpVehicle.SUFFIX = row["SUFFIX"].ToString();
                    tmpVehicle.COLOUR = row["COLOR_CD"].ToString();
                    tmpVehicle.SHIFT = row["SHIFT_NAME"].ToString();
                    tmpVehicle.VIN = row["VIN"].ToString();
                    tmpVehicle.MODEL_NAME = row["MODEL_NAME"].ToString();
                    tmpVehicle.PLANT_NAME = row["PLANT_NAME"].ToString();
                    tmpVehicle.PK_ID = (decimal)row["PK_ID"];
                    op.vehicleData = tmpVehicle;
                }
            }

            return rc;
        }
    }
}
