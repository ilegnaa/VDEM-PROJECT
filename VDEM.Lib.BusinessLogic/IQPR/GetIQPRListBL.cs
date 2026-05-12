using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.IQPR;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace VDEM.Lib.BusinessLogic.IQPR
{
    public class GetIQPRListBL : BusinessLogicBC
    {
        private string _startTime;
        private string _endTime;
        public GetIQPRListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetIQPRListIP ip)
        {
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        /// <summary>
        /// Business logic to fetch master data for IQPR list
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for IQPR list</returns>
        public int GetIQPRList(ref GetIQPRListIP ip, ref GetIQPRListOP op)
        {
            Initialize(ip);
            string fromDate = string.Empty;
            string toDate = string.Empty;

            if (ip.fromDate != "" && ip.toDate != "")
            {
                fromDate = DateTime.ParseExact(ip.fromDate + " "+ _startTime,
                               "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)
                               .ToString("yyyy-MM-dd HH:mm:ss");
                toDate = DateTime.ParseExact(ip.toDate + " "+ _endTime,
                             "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1)
                             .ToString("yyyy-MM-dd HH:mm:ss");
            }

            //whereCondition = "WHERE PK_ID > 0 AND IS_ACTIVE=1";
            whereCondition = "WHERE PK_ID > 0";

            if (ip.shift != "ALL")
            {
                whereCondition += " and SHIFT = '" + ip.shift + "' ";
            }
            if (ip.model != "ALL")
            {
                whereCondition += " and MODEL = '" + ip.model + "' ";
            }
            if (ip.color != "ALL")
            {
                whereCondition += " and COLOUR = '" + ip.color + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATEGORY = '" + ip.categoryName + "' ";
            }

            if (ip.rankName != "ALL")
            {
                whereCondition += " and DEFECT_RANK = '" + ip.rankName + "' ";
            }

            if (ip.resp != "ALL")
            {
                whereCondition += " and DEFECT_RESP = '" + ip.resp + "' ";
            }

            if (ip.description != "")
            {
                whereCondition += " AND (DEFECT_TITLE like '%" + ip.description + "%' or DEFECT_DESCRIPTION like '%" + ip.description + "%')";
            }

            if (ip.isConnected)
            {
                List<TB_M_IQPR_MAPPING> tmpCheck = new List<TB_M_IQPR_MAPPING>();
                string condition = "WHERE PK_ID_IQPR_GEN = " + ip.iqprId + " and IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, condition, ref tmpCheck);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string CheckValues = string.Join(",", tmpCheck.Select(x => x.MAPPED_PK_ID));
                if (CheckValues == "")
                {
                    CheckValues = ip.iqprId;
                }
                else
                {
                    CheckValues = ip.iqprId + "," + CheckValues;
                }

                whereCondition += " AND PK_ID IN (" + CheckValues + ")";
            }
            else
            {
                if (ip.fromDate != "" && ip.toDate != "")
                {
                    whereCondition += " AND DEFECT_CREATED_DATE >= '" + fromDate + "' and DEFECT_CREATED_DATE <= '" + toDate + "' ORDER BY DEFECT_CREATED_DATE DESC";
                }
                else 
                {
                    whereCondition += " ORDER BY DEFECT_CREATED_DATE DESC";
                }
            }

            List<TB_M_IQPR_GENERATION> tmpIqpr = new List<TB_M_IQPR_GENERATION>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqpr);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.suffix[0] != "ALL")
            {
                List<string> tmpValues = ip.suffix;
                tmpIqpr = tmpIqpr.Where(t => tmpValues.Contains(t.SUFFIX)).ToList();
            }

            string inputValues = string.Join(",", tmpIqpr.Select(x => x.PK_ID));

            if (inputValues == "")
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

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

            if (ip.iqprStatus != "ALL")
            {
                if (ip.iqprStatus == "2")
                {
                    tmpStatus = tmpStatus.Where(x => x.IS_IQPR_GENERATED == false).ToList();
                }
                else if (ip.iqprStatus == "1" || ip.iqprStatus == "3")
                {
                    tmpStatus = tmpStatus.Where(x => x.IS_IQPR_GENERATED == true && x.IS_IQPR_REPLY == false).ToList();
                }
                else if (ip.iqprStatus == "4")
                {
                    tmpStatus = tmpStatus.Where(x => x.IS_IQPR_REPLY == true && x.IS_IQPR_AUDIT == false).ToList();
                }
                else if (ip.iqprStatus == "5")
                {
                    tmpStatus = tmpStatus.Where(x => x.IS_IQPR_AUDIT == true && x.IS_IQPR_CLOSED == false).ToList();
                }
                else
                {
                    tmpStatus = tmpStatus.Where(x => x.IS_IQPR_CLOSED == true).ToList();
                }

                List<decimal> pkids = tmpStatus.Select(x => x.PK_ID_IQPR_GEN).ToList();

                tmpIqpr = tmpIqpr.Where(t => pkids.Contains(t.PK_ID)).ToList();
            }

            op.iqprStatus = tmpStatus;

            if (tmpIqpr.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string inputValuesForMap = string.Join(",", tmpIqpr.Select(x => x.PK_ID));
            List<TB_M_IQPR_MAPPING> tmpMapping = new List<TB_M_IQPR_MAPPING>();
            whereCondition = "WHERE PK_ID_IQPR_GEN in (" + inputValuesForMap + ") and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMapping);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> queryIds = tmpIqpr.Select(x => x.PK_ID_DEFECT_H).ToList();
            string inputValues2 = string.Join(",", queryIds.Select(x => x).Distinct());

            List<CHECKITEM> defectHValues = new List<CHECKITEM>();

            if (inputValues2 != "")
            {
                DataTable tmpDefects = new DataTable();
                string SqlQuery = @"SELECT VW.PK_ID,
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
                list.DEFECT_IMAGE = item.DEFECT_IMAGE;
                list.REPLY_DUE_DATE = item.REPLY_DUE_DATE;
                list.BODY_NO = item.BODY_NO;
                list.LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE.ToUpper() == item.DEFECT_IDENTIFIED_LINE.ToUpper()).LINE_NAME;
                list.ABNORMAL_CONDITION = item.SPEC_CONDITION+"("+item.ABNORMAL_CONDITION+")";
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

            if (ip.lineCode != "ALL")
            {
                var lineValue = ip.lineCode;
                op.IQPRList = op.IQPRList.Where(x => x.LINE == lineValue).ToList();
            }

            if (ip.iqprStatus == "1")
            {
                DateTime today = DateTime.Today;
                op.IQPRList = op.IQPRList.Where(x => x.REPLY_DUE_DATE >= today).ToList();
            }

            if (ip.iqprStatus == "3")
            {
                DateTime today = DateTime.Today;
                op.IQPRList = op.IQPRList.Where(x => x.REPLY_DUE_DATE < today).ToList();
            }

            if (ip.priority != "ALL")
            {
                var prId = Convert.ToInt32(ip.priority);
                op.IQPRList = op.IQPRList.Where(x => x.priorityId == prId).ToList();
            }

            if (op.IQPRList.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            else
            {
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
            }

            string replyIds = string.Join(",", op.IQPRList.Select(x => x.PK_ID_DEFECT_H));
            List<TB_M_IQPR_REPLY> tmpReply = new List<TB_M_IQPR_REPLY>();
            whereCondition = "WHERE PK_ID_IQPR_GEN in (" + replyIds + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReply);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.iqprReply = tmpReply;

            foreach (var item in op.IQPRList)
            {
                string folderPath = Path.Combine(ip.applicationPath, item.IQPR_NO);
                if (Directory.Exists(folderPath))
                {
                    item.isFilePresent = Directory.GetFiles(folderPath).Count() > 0 ? false : true;
                }
            }

            return rc;
        }

        public int GetIQPRCummulativeList(ref GetIQPRListIP ip, ref GetIQPRListOP op)
        {
            Initialize(ip);
            string fromDate = DateTime.ParseExact(ip.fromDate + " "+ _startTime,
                               "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)
                               .ToString("yyyy-MM-dd HH:mm:ss");

            string toDate = DateTime.ParseExact(ip.toDate + " "+ _endTime,
                             "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1)
                             .ToString("yyyy-MM-dd HH:mm:ss");

            List<decimal> genids = new List<decimal>();

            List<TB_M_DEFECT_RESP_MASTER> shopMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "Where PK_ID > 0 AND IS_ACTIVE = 1 ORDER BY DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref shopMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_IQPR_GENERATION> tmpIqprGen = new List<TB_M_IQPR_GENERATION>();
            whereCondition = "Where CREATED_DATE >= '" + fromDate + "' and CREATED_DATE <= '" + toDate + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprGen);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpIqprGen.Count == 0)
            {
                rc = -1;
                op.returnMessage = " No Data Found ";
                op.returnValue = rc;
                return rc;
            }
            genids.AddRange(tmpIqprGen.Select(x => x.PK_ID).ToList());
            string inputCOn = string.Join(",", genids.Select(x => x).Distinct());

            List<TB_M_IQPR_STATUS> tmpStatus = new List<TB_M_IQPR_STATUS>();
            whereCondition = "Where PK_ID_IQPR_GEN IN (" + inputCOn + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpStatus);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> filterList = new List<decimal>();
            foreach (var item in tmpIqprGen)
            {
                if (tmpStatus.Any(x => x.PK_ID_IQPR_GEN == item.PK_ID && x.IS_IQPR_GENERATED == true))
                {
                    filterList.Add(item.PK_ID);
                }
            }

            tmpIqprGen = tmpIqprGen.Where(x => filterList.Contains(x.PK_ID)).ToList();
            string InputConVal = string.Join(",", tmpIqprGen.Select(x => x.PK_ID).Distinct());

            List<TB_M_IQPR_TRANSACTION> tmpTransaction = new List<TB_M_IQPR_TRANSACTION>();
            whereCondition = "WHERE PK_ID_IQPR_GEN in (" + InputConVal + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransaction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_IQPR_REPLY> tmpIqprReply = new List<TB_M_IQPR_REPLY>();
            whereCondition = "Where PK_ID_IQPR_GEN IN (" + InputConVal + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprReply);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_IQPR_AUDIT> tmpIqprAudit = new List<TB_M_IQPR_AUDIT>();
            whereCondition = "Where PK_ID_IQPR_GEN IN (" + InputConVal + ") AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprAudit);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_IQPR_COUNTERMEASURE> tmpIqprCounter = new List<TB_M_IQPR_COUNTERMEASURE>();
            whereCondition = "Where PK_ID_IQPR_GEN IN (" + InputConVal + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpIqprCounter);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            ///Generation
            if (tmpIqprGen.Count > 0)
            {
                foreach (var shop in shopMaster)
                {
                    CummulativeData data = new CummulativeData();
                    data.shopName = shop.DEFECT_RESP_SHOP_NAME;
                    data.iqprValues.Add(tmpIqprGen.Where(x => x.DEFECT_RESP == shop.DEFECT_RESP_SHOP_NAME).Count().ToString());
                    op.Cummulative.Add(data);
                }
            }
            else
            {
                foreach (var shop in shopMaster)
                {
                    CummulativeData data = new CummulativeData();
                    data.shopName = shop.DEFECT_RESP_SHOP_NAME;
                    data.iqprValues.Add(0.ToString());
                    data.iqprValues.Add(0.ToString());
                    data.iqprValues.Add(0.ToString());
                    data.iqprValues.Add(0.ToString());
                    data.iqprValues.Add(0.ToString());
                    data.iqprValues.Add(0.ToString());
                    op.Cummulative.Add(data);
                }

                return rc;
            }

            ///Reply
            if (tmpIqprReply.Count > 0)
            {
                List<Tuple<decimal, string, bool?, bool>> tupValues = new List<Tuple<decimal, string, bool?, bool>>();
                DateTime dateTimeValue;
                DateTime today = DateTime.Today;
                DateTime subDate = DateTime.Now;

                foreach (var item in tmpIqprReply)
                {
                    int delay = 0;
                    bool tupleResult = false;
                    var result = tmpStatus.SingleOrDefault(x => x.PK_ID_IQPR_GEN == item.PK_ID_IQPR_GEN).IS_IQPR_REPLY;
                    string dateString = tmpIqprGen.Find(x => x.PK_ID == item.PK_ID_IQPR_GEN).REPLY_DUE_DATE?.ToString("dd-MM-yyyy");
                    var tranResult = tmpTransaction.Where(x => x.PK_ID_IQPR_GEN == item.PK_ID_IQPR_GEN && x.IQPR_SECTION == "Reply Countermeasure" && x.IQPR_ACTION == "Submit").ToList();

                    if (tranResult.Count > 1)
                    {
                        subDate = tranResult[tranResult.Count - 1].CREATED_DATE;
                    }
                    else if (tranResult.Count == 1)
                    {
                        subDate = tranResult[0].CREATED_DATE;
                    }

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

                    if (delay > 0)
                    {
                        tupleResult = true;
                    }

                    tupValues.Add(Tuple.Create(item.PK_ID, tmpIqprGen.Find(x => x.PK_ID == item.PK_ID_IQPR_GEN).DEFECT_RESP, tmpStatus.Find(x => x.PK_ID_IQPR_GEN == item.PK_ID_IQPR_GEN).IS_IQPR_REPLY, tupleResult));
                }

                foreach (var shop in shopMaster)
                {
                    int index = op.Cummulative.FindIndex(x => x.shopName == shop.DEFECT_RESP_SHOP_NAME);
                    op.Cummulative[index].iqprValues.Add(tupValues.Where(x => x.Item2 == shop.DEFECT_RESP_SHOP_NAME && x.Item3 == true && x.Item4 == true).Count().ToString());
                    op.Cummulative[index].iqprValues.Add(tupValues.Where(x => x.Item2 == shop.DEFECT_RESP_SHOP_NAME && x.Item3 == true && x.Item4 == false).Count().ToString());
                }
            }
            else
            {
                foreach (var item in op.Cummulative)
                {
                    item.iqprValues.Add(0.ToString());
                    item.iqprValues.Add(0.ToString());
                }
            }

            ///Audit
            if (tmpIqprAudit.Count > 0)
            {
                List<Tuple<decimal, string>> tupValues = new List<Tuple<decimal, string>>();

                foreach (var item in tmpIqprAudit)
                {
                    tupValues.Add(Tuple.Create(item.PK_ID, tmpIqprGen.Find(x => x.PK_ID == item.PK_ID_IQPR_GEN).DEFECT_RESP));
                }

                foreach (var shop in shopMaster)
                {
                    int index = op.Cummulative.FindIndex(x => x.shopName == shop.DEFECT_RESP_SHOP_NAME);
                    op.Cummulative[index].iqprValues.Add(tupValues.Where(x => x.Item2 == shop.DEFECT_RESP_SHOP_NAME).Count().ToString());
                }
            }
            else
            {
                foreach (var item in op.Cummulative)
                {
                    item.iqprValues.Add(0.ToString());
                }
            }

            ///CounterMeasure
            if (tmpIqprCounter.Count > 0)
            {
                tmpIqprCounter = tmpIqprCounter.DistinctBy(x => x.PK_ID_IQPR_GEN).ToList();
                List<Tuple<decimal, string, bool?>> tupValues = new List<Tuple<decimal, string, bool?>>();
                foreach (var item in tmpIqprCounter)
                {
                    tupValues.Add(Tuple.Create(item.PK_ID, tmpIqprGen.Find(x => x.PK_ID == item.PK_ID_IQPR_GEN).DEFECT_RESP, tmpStatus.Find(x => x.PK_ID_IQPR_GEN == item.PK_ID_IQPR_GEN).IS_IQPR_CLOSED));
                }

                foreach (var shop in shopMaster)
                {
                    int index = op.Cummulative.FindIndex(x => x.shopName == shop.DEFECT_RESP_SHOP_NAME);
                    op.Cummulative[index].iqprValues.Add(tupValues.Where(x => x.Item2 == shop.DEFECT_RESP_SHOP_NAME).Count().ToString());
                    op.Cummulative[index].iqprValues.Add(tupValues.Where(x => x.Item2 == shop.DEFECT_RESP_SHOP_NAME && x.Item3 == true).Count().ToString());
                }
            }
            else
            {
                foreach (var item in op.Cummulative)
                {
                    item.iqprValues.Add(0.ToString());
                    item.iqprValues.Add(0.ToString());
                }
            }

            return rc;
        }
    }
}
