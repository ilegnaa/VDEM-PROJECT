using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.VisualBasic;
using System.Globalization;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRDetailsBL : BusinessLogicBC
    {
        public GetIQPRDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific IQPR.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        public int GetIQPRDetails(ref GetIQPRDetailsIP ip, ref GetIQPRDetailsOP op)
        {
            string inputValue = string.Join(",", ip.pkId.Select(x => x));

            DataTable oData = new DataTable();
            string strQuery = @"SELECT 
                                IG.PK_ID, IG.PLANT_NAME, IG.MODEL, IG.DEFECT_CREATED_DATE, IG.SHIFT,IG.VIN,
                                IG.BODY_NO, IG.ASSY_NO, IG.SUFFIX, IG.COLOUR, IG.IQPR_NO, 
                                IG.DEFECT_RESP, IG.DEFECT_RANK, IG.PROBLEM_DATE, IG.DEFECT_IDENTIFIED_BY,
                                IG.DEFECT_IDENTIFIED_LINE, IG.DEFECT_VERIFIED_BY, IG.DEFECT_CATEGORY, 
                                IG.REPLY_DUE_DATE, IG.STANDARD , IG.ACTUAL, IG.INFORMATION_GIVEN_TO ,
                                IG.DEFECT_TITLE, IG.SPEC_CONDITION,IG.ABNORMAL_CONDITION, IG.DEFECT_DESCRIPTION , GENSUB_DATE_TIME.CREATED_DATE AS GENSUB_DATE_TIME,

                                IR.OUTFLOW_ROOT_CAUSE ,IR.OUTFLOW_COUNTER_MEASURE , IR.OUTFLOW_PMR_LINKAGE , IR.OUTFLOW_VIN_NO,IR.OUTFLOW_DATE,
                                IR.BUILTIN_ROOT_CAUSE ,IR.BUILTIN_COUNTER_MEASURE , IR.BUILTIN_PMR_LINKAGE , IR.BUILTIN_VIN_NO,IR.BUILTIN_DATE,

                                CASE WHEN IR.TKM_LINE_STOP = 1 
                                THEN 'YES'
                                ELSE 'NO' END AS TKM_LINE_STOP,

                                CASE WHEN IR.IS_REPAIR_RECORD = 1 
                                THEN CONCAT('YES', ' - ' ,IR.REPAIR_RECORD)
                                ELSE '' END AS REPAIR_RECORD,

                                CASE WHEN IR.IS_PART_DEFECT = 1 
                                THEN CONCAT('YES', ' - ' ,IR.PART_DEFECT)
                                ELSE '' END AS PART_DEFECT,

                                CASE WHEN IR.IS_QA_NETWORK_ITEM = 1 
                                THEN CONCAT('YES', ' - ' ,IR.QA_NETWORK_ITEM)
                                ELSE '' END AS QA_NETWORK_ITEM,

                                CASE WHEN IR.IS_ABNORMAL_CONDITION = 1 
                                THEN CONCAT('YES', ' - ' ,IR.ABNORMAL_CONDITION)
                                ELSE '' END AS ABNORMAL_CONDITION_G,

                                CASE WHEN IR.IS_STANDARD_WORK = 1 
                                THEN CONCAT('YES', ' - ' ,IR.STANDARD_WORK)
                                ELSE '' END AS STANDARD_WORK,

                                CASE WHEN IR.IS_SKILL = 1 
                                THEN CONCAT('YES', ' - ' ,IR.SKILL)
                                ELSE '' END AS SKILL,

                                CASE WHEN IR.IS_ENVIRONMENT = 1 
                                THEN CONCAT('YES', ' - ' ,IR.ENVIRONMENT)
                                ELSE '' END AS ENVIRONMENT,

                                IR.FEEDBACK,

                                IA.SHIFT_NAME_W , IA.RESULT_W , IA.COMMENTS_W,
                                IA.SHIFT_NAME_Y , IA.RESULT_Y , IA.COMMENTS_Y,
                                IA.SHIFT_NAME_O , IA.RESULT_O , IA.COMMENTS_O,

                                COUNTERMEASURE_W.AUDIT_RESULT_W ,
                                COUNTERMEASURE_Y.AUDIT_RESULT_Y,
                                COUNTERMEASURE_O.AUDIT_RESULT_O,

                                CASE WHEN IQPRSTATUS.IS_IQPR_CLOSED = 1
                                THEN 'CLOSED' ELSE 'OPEN'  END AS IQPRSTATUS

                                FROM TB_M_IQPR_GENERATION IG
                                LEFT JOIN TB_M_IQPR_REPLY IR ON IG.PK_ID = IR.PK_ID_IQPR_GEN
                                LEFT JOIN TB_M_IQPR_AUDIT IA ON IG.PK_ID = IA.PK_ID_IQPR_GEN AND IA.IS_ACTIVE = 1
                                OUTER APPLY(
                                 SELECT IT.CREATED_DATE FROM TB_M_IQPR_TRANSACTION IT WHERE IT.PK_ID_IQPR_GEN = IG.PK_ID AND IQPR_PAGE = 1 AND IQPR_ACTION = 'Submit'
                                )GENSUB_DATE_TIME
                                OUTER APPLY(
                                 SELECT TOP 1 IC.AUDIT_RESULT as AUDIT_RESULT_W FROM TB_M_IQPR_COUNTERMEASURE IC WHERE IC.PK_ID_IQPR_GEN = IG.PK_ID AND IC.SHIFT_NAME='W' ORDER BY CREATED_DATE DESC
                                )COUNTERMEASURE_W
                                OUTER APPLY(
                                 SELECT TOP 1 IC.AUDIT_RESULT as AUDIT_RESULT_Y  FROM TB_M_IQPR_COUNTERMEASURE IC WHERE IC.PK_ID_IQPR_GEN = IG.PK_ID AND IC.SHIFT_NAME='Y' ORDER BY CREATED_DATE DESC
                                )COUNTERMEASURE_Y
                                OUTER APPLY(
                                 SELECT TOP 1 IC.AUDIT_RESULT as AUDIT_RESULT_O  FROM TB_M_IQPR_COUNTERMEASURE IC WHERE IC.PK_ID_IQPR_GEN = IG.PK_ID AND IC.SHIFT_NAME='O' ORDER BY CREATED_DATE DESC
                                )COUNTERMEASURE_O
                                OUTER APPLY(
                                 SELECT  ISS.IS_IQPR_CLOSED FROM TB_M_IQPR_STATUS ISS WHERE ISS.PK_ID_IQPR_GEN = IG.PK_ID 
                                )IQPRSTATUS

                                WHERE IG.PK_ID in (" + inputValue + ")";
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
                    IQPR_DETAIL tmpIqpr = new IQPR_DETAIL();

                    tmpIqpr.PK_ID = (decimal)row["PK_ID"];
                    tmpIqpr.Plant = row["PLANT_NAME"].ToString();
                    tmpIqpr.Model = row["MODEL"].ToString();                  
                    tmpIqpr.Shift = row["SHIFT"].ToString();

                    DateTime defectDate = (DateTime)row["DEFECT_CREATED_DATE"];
                    tmpIqpr.Date = defectDate.ToString("dd-MM-yyyy hh:mm:ss tt");
                    tmpIqpr.Time = defectDate.ToString("hh:mm:ss tt");

                    tmpIqpr.Vin_No = row["VIN"].ToString();
                    tmpIqpr.Body_No = row["BODY_NO"].ToString();
                    tmpIqpr.Assy_No = row["ASSY_NO"].ToString();
                    tmpIqpr.Suffix = row["SUFFIX"].ToString();
                    tmpIqpr.Color = row["COLOUR"].ToString();
                    tmpIqpr.IQPR_No = row["IQPR_NO"].ToString();
                    tmpIqpr.Defect_Responsibility = row["DEFECT_RESP"].ToString();
                    tmpIqpr.Defect_Rank = row["DEFECT_RANK"].ToString();

                    DateTime problemDate = (DateTime)row["PROBLEM_DATE"];
                    tmpIqpr.Problem_Found_Date = problemDate.ToString("dd-MM-yyyy hh:mm:ss tt");

                    tmpIqpr.Defect_Identified_By = row["DEFECT_IDENTIFIED_BY"].ToString();
                    tmpIqpr.Defect_Identified_Line = row["DEFECT_IDENTIFIED_LINE"].ToString();
                    tmpIqpr.Defect_Verified_By = row["DEFECT_VERIFIED_BY"].ToString();
                    tmpIqpr.Defect_Category = row["DEFECT_CATEGORY"].ToString();

                    DateTime replyDueDate = (DateTime)row["REPLY_DUE_DATE"];
                    tmpIqpr.Reply_Due_Date = replyDueDate.ToString("dd-MM-yyyy");
                    
                    tmpIqpr.Standard_Value = row["STANDARD"].ToString();
                    tmpIqpr.Actual_Value = row["ACTUAL"].ToString();
                    tmpIqpr.Info_Given_To = row["INFORMATION_GIVEN_TO"].ToString();
                    tmpIqpr.Defect_Title = row["DEFECT_TITLE"].ToString();
                    tmpIqpr.Abnormal_Condition = !String.IsNullOrEmpty(row["SPEC_CONDITION"].ToString()) ? row["SPEC_CONDITION"].ToString()+"(" +row["ABNORMAL_CONDITION"].ToString()+")": row["ABNORMAL_CONDITION"].ToString();
                    tmpIqpr.Defect_Description = row["DEFECT_DESCRIPTION"].ToString();

                    if (row["GENSUB_DATE_TIME"] == DBNull.Value || row["GENSUB_DATE_TIME"] == null)
                    {
                        tmpIqpr.IQPR_Generation_Submitted_Date_And_Time = string.Empty;
                    }
                    else
                    {
                        DateTime genSubDate = (DateTime)row["GENSUB_DATE_TIME"];
                        tmpIqpr.IQPR_Generation_Submitted_Date_And_Time = genSubDate.ToString("dd-MM-yyyy hh:mm:ss tt");
                    }

                    tmpIqpr.Outflow_Root_Cause = row["OUTFLOW_ROOT_CAUSE"].ToString();
                    tmpIqpr.Outflow_Countermeasure = row["OUTFLOW_COUNTER_MEASURE"].ToString();
                    tmpIqpr.Outflow_PMRS_Linkage = row["OUTFLOW_PMR_LINKAGE"].ToString();
                    if (row["OUTFLOW_DATE"] == DBNull.Value || row["OUTFLOW_DATE"] == null)
                    {
                        tmpIqpr.Outflow_Implementation_Date = string.Empty;
                    }
                    else
                    {
                        DateTime outflowDate = (DateTime)row["OUTFLOW_DATE"];
                        tmpIqpr.Outflow_Implementation_Date = outflowDate.ToString("dd-MM-yyyy hh:mm:ss tt");
                    }
                    tmpIqpr.Outflow_Implementation_VIN_No = row["OUTFLOW_VIN_NO"].ToString();

                    tmpIqpr.Builtin_Root_Cause = row["BUILTIN_ROOT_CAUSE"].ToString();
                    tmpIqpr.Builtin_Countermeasure = row["BUILTIN_COUNTER_MEASURE"].ToString();
                    tmpIqpr.Builtin_PMRS_Linkage = row["BUILTIN_PMR_LINKAGE"].ToString();
                    if (row["BUILTIN_DATE"] == DBNull.Value || row["BUILTIN_DATE"] == null)
                    {
                        tmpIqpr.Builtin_Implementation_Date = string.Empty;
                    }
                    else
                    {
                        DateTime builtinDate = (DateTime)row["BUILTIN_DATE"];
                        tmpIqpr.Builtin_Implementation_Date = builtinDate.ToString("dd-MM-yyyy hh:mm:ss tt");
                    }
                    tmpIqpr.Builtin_Implementation_VIN_No = row["BUILTIN_VIN_NO"].ToString();

                    tmpIqpr.TKM_LINE_STOP = row["TKM_LINE_STOP"].ToString();
                    tmpIqpr.Part_Defect_Reason = row["PART_DEFECT"].ToString();
                    tmpIqpr.QA_Network_Item_Reason = row["QA_NETWORK_ITEM"].ToString();
                    tmpIqpr.Repair_Record_Reason = row["REPAIR_RECORD"].ToString();
                    tmpIqpr.Abnormal_Condition_Reason = row["ABNORMAL_CONDITION_G"].ToString();
                    tmpIqpr.Standard_Work_Reason = row["STANDARD_WORK"].ToString();
                    tmpIqpr.Skill_Reason = row["SKILL"].ToString();
                    tmpIqpr.Environment_Reason = row["ENVIRONMENT"].ToString();
                    tmpIqpr.Manager_Feedback = row["FEEDBACK"].ToString();

                    tmpIqpr.Shift_W = row["SHIFT_NAME_W"].ToString();
                    tmpIqpr.Result_W = row["RESULT_W"].ToString();
                    tmpIqpr.Commnets_W = row["COMMENTS_W"].ToString();
                    tmpIqpr.Shift_Y = row["SHIFT_NAME_Y"].ToString();
                    tmpIqpr.Result_Y = row["RESULT_Y"].ToString();
                    tmpIqpr.Commnets_Y = row["COMMENTS_Y"].ToString();
                    tmpIqpr.Shift_O = row["SHIFT_NAME_O"].ToString();
                    tmpIqpr.Result_O = row["RESULT_O"].ToString();
                    tmpIqpr.Commnets_O = row["COMMENTS_O"].ToString();

                    //tmpIqpr.CounterMeasure_Sustainance_Audit = row["AUDIT_RESULT"].ToString();
                    tmpIqpr.AUDIT_RESULT_W = row["AUDIT_RESULT_W"].ToString();
                    tmpIqpr.AUDIT_RESULT_Y = row["AUDIT_RESULT_Y"].ToString();
                    tmpIqpr.AUDIT_RESULT_O = row["AUDIT_RESULT_O"].ToString();
                    tmpIqpr.IQPR_Status = row["IQPRSTATUS"].ToString();

                    op.iqprDetail.Add(tmpIqpr);
                }
            }

            if (op.iqprDetail.Count > 0)
            {
                string reValues = string.Join(",", op.iqprDetail.Select(x => x.PK_ID));
                List<TB_M_IQPR_MAPPING> tmpMappingForNew = new List<TB_M_IQPR_MAPPING>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + reValues + ") and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMappingForNew);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string reValuesGen = string.Join(",", tmpMappingForNew.Select(x => x.MAPPED_PK_ID).Distinct());

                if(reValuesGen == "") 
                {
                    reValuesGen = "0";
                }
                List<TB_M_IQPR_GENERATION> tmpGeneration = new List<TB_M_IQPR_GENERATION>();
                whereCondition = "WHERE PK_ID in (" + reValuesGen + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGeneration);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_IQPR_STATUS> tmpStatus = new List<TB_M_IQPR_STATUS>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + reValues + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpStatus);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_M_IQPR_TRANSACTION> tmpTransaction = new List<TB_M_IQPR_TRANSACTION>();
                whereCondition = "WHERE PK_ID_IQPR_GEN in (" + reValues + ")";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransaction);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in op.iqprDetail)
                {
                    int delay = 0;
                    int delay_Repeat = 0;
                    string dateString = item.Reply_Due_Date;
                    DateTime today = DateTime.Today;
                    DateTime subDate = DateTime.Now;
                    DateTime dateTimeValue;
                    var mappingList = tmpMappingForNew.Where(x => x.PK_ID_IQPR_GEN == item.PK_ID).Select(x => x.MAPPED_PK_ID).ToList();
                    var iqprlist = tmpGeneration.Where(t => (mappingList).Contains(t.PK_ID)).ToList();
                    var result = tmpStatus.SingleOrDefault(x => x.PK_ID_IQPR_GEN == item.PK_ID).IS_IQPR_REPLY;
                    var tranResult = tmpTransaction.Where(x => x.PK_ID_IQPR_GEN == item.PK_ID && x.IQPR_SECTION == "Reply Countermeasure" && x.IQPR_ACTION == "Submit").ToList();

                    if (tranResult.Count > 1)
                    {
                        subDate = tranResult[tranResult.Count - 1].CREATED_DATE;
                    }
                    else if (tranResult.Count == 1)
                    {
                        subDate = tranResult[0].CREATED_DATE;
                    }

                    item.Past_Frequency_Occurrence_Details =  string.Join(",", iqprlist.Select(x => x.IQPR_NO));
                    item.IQPR_Repeat_No = tmpMappingForNew.Where(x => x.PK_ID_IQPR_GEN == item.PK_ID).Count().ToString();
                    if (result == false)
                    {
                        if (DateTime.TryParseExact(dateString, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTimeValue))
                        {
                            if (today > dateTimeValue) 
                            {
                                TimeSpan difference = today - dateTimeValue;
                                delay = difference.Days;
                            }
                        }
                    }
                    else if (result == true)
                    {
                        if (DateTime.TryParseExact(dateString, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTimeValue))
                        {
                            if (subDate > dateTimeValue)
                            {
                                TimeSpan difference = subDate - dateTimeValue;
                                delay = difference.Days;
                            }
                        }
                    }

                    item.Reply_Delay_Days = delay.ToString();

                    if (iqprlist.Count > 0)
                    {
                        var tempRes = iqprlist.OrderByDescending(x => x.DEFECT_CREATED_DATE).ToList();
                        DateTime dateTimeValueRep;
                        string dateStringRep = item.Date;
                        if (DateTime.TryParseExact(dateStringRep, "dd-MM-yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTimeValueRep))
                        {
                            double differenceindays = Math.Abs(((dateTimeValueRep - tempRes[0].DEFECT_CREATED_DATE.Value).TotalMilliseconds) / (1000 * 60 * 60 * 24));
                            delay_Repeat = (int)Math.Ceiling(differenceindays);
                        }
                    }

                    item.Defect_Repeatability = delay_Repeat.ToString() + " days";
                }
            }

            return rc;
        }
    }
}
