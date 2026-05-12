using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleDefectAnalysisList;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Bibliography;
using System.Windows.Forms.VisualStyles;

namespace VDEM.Lib.BusinessLogic.VehicleDefectAnalysisList
{
    public class VehicleDefectAnalysisListBL : BusinessLogicBC
    {

        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _CSInspection;
        private string _startTime;
        private string _endTime;

        public VehicleDefectAnalysisListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetVehicleDefectAnalysisListIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _CSInspection = ip.CSInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        /// <summary>
        /// Business logic to fetch VehicleDefectList data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectList data</returns>

        public int GetDateWiseRangeReport(ref GetVehicleDefectAnalysisListIP ip, ref GetVehicleDefectAnalysisListOP op)
        {
            Initialize(ip);
            //DateTime F_DATE = DateTime.ParseExact(ip.Date + " 05:45:00", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //DateTime T_DATE = DateTime.ParseExact(ip.toDate + " 05:44:59", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);
            DateTime F_DATE = DateTime.ParseExact(ip.Date + " " + _startTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            DateTime T_DATE = DateTime.ParseExact(ip.toDate + " " + _endTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);
            string FROM_DATE = string.Empty;
            string TO_DATE = string.Empty;

            if (ip.qtrId != "5")
            {
                List<DateTime> Dates = getDates(ip.Date, ip.shift, ip.qtrId);

                if (Dates.Count > 0)
                {
                    if (Dates[0] != DateTime.MinValue)
                    {
                        FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    if (Dates[1] != DateTime.MinValue)
                    {
                        TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss") + ".999";
                    }
                }
            }
            else
            {
                FROM_DATE = F_DATE.ToString("yyyy-MM-dd HH:mm:ss");
                TO_DATE = T_DATE.ToString("yyyy-MM-dd HH:mm:ss");
            }

            string year = ip.Date.Substring(ip.Date.Length - 4);
            int shiftcount = 0;
            string countQuery = "SELECT COUNT(DISTINCT PK_ID) FROM TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = " + year + @"";
            DataTable countDataTable = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, countQuery, ref countDataTable);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (countDataTable.Rows.Count > 0)
            {
                shiftcount = Convert.ToInt32(countDataTable.Rows[0][0]);
            }
            string query = GetRangeWiseQuery(ip, FROM_DATE, TO_DATE);
            int tr = getBewteenDates(ip.ipDates, ref op);

            DataTable tmpRangeData = new DataTable();
            string SqlQuery = query;
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpRangeData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpRangeData.Rows != null && tmpRangeData.Rows.Count > 0)
            {
                foreach (DataRow row in tmpRangeData.Rows)
                {
                    DefectsList defect = new DefectsList();
                    defect.INSP_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    defect.DEFECT_REG_LINE = ip.lineMaster
                     .SingleOrDefault(x => x.LINE_CODE == row["DEFECT_NO"].ToString().ToUpper().Substring(0, 2))
                     ?.LINE_NAME;

                    int declarationType;
                    bool isParsed = int.TryParse(row["DECLARATION_TYPE"].ToString(), out declarationType);

                    defect.ISSUE_REG_TYPE = (isParsed && (declarationType == 1 || declarationType == 2 || declarationType == 3))
                        ? "Inspection Dpv"
                        : "Declaration Dpv";
                    defect.ABNORMAL_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                    defect.DEFECT_CATEGORY = row["DEFECT_CATAGORY"].ToString();
                    defect.RANK = row["DEFECT_RANK_NAME"].ToString();
                    defect.Zone = row["VEHICLE_ZONE"].ToString();
                    defect.SHOP = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    defect.BRAND = row["BRAND_NAME"].ToString();
                    defect.DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                    defect.OFFLINE = row["DECISION"].ToString() == "OFFLINE" ? "1" : string.Empty;
                    defect.ONLINE = row["DECISION"].ToString() == "ONLINE" ? "1" : string.Empty;
                    defect.SUFFIX = row["SUFFIX_CD"].ToString();
                    op.defectSummary.Add(defect);
                }

                if ((ip.brand != "ALL" || ip.Engine != "ALL" ||
                    ip.Transmission != "ALL" || ip.Drive != "ALL" ||
                    ip.Fuel != "ALL" || ip.Handle != "ALL" ||
                    ip.Grade != "ALL" || ip.Destination != "ALL" ||
                    ip.Emission != "ALL") && ip.suffix == "ALL" && ip.color == "ALL")
                {
                    var sfxcds = ip.SuffixIDS;
                    op.defectSummary = op.defectSummary.Where(t => sfxcds.Contains(t.SUFFIX)).ToList();
                }
                if (ip.modelID != "ALL")
                {

                    var modelId = Convert.ToInt32(ip.modelID);
                    var modelSuffixCodes = ip.suffixMaster
                             .Where(x => x.PK_ID_MODEL == modelId)
                             .Select(x => x.VEHICLE_SUFFIX_CODE)
                             .Distinct()
                             .ToList();
                    op.defectSummary = op.defectSummary.Where(tv => modelSuffixCodes.Contains(tv.SUFFIX)).ToList();
                }
            }
            string shift = ip.Shift;
            var rangeDates = op.rangeDates;

            if (shift != "ALL")
            {
                op.defectSummary = op.defectSummary.Where(x => rangeDates.Any(date => date.shift == shift && x.DATE >= date.timeOne && x.DATE <= date.timeTwo)).ToList();
            }
            var res = op.defectSummary.GroupBy(x => new { x.INSP_CHECK_ITEM, x.ABNORMAL_CONDITION, x.DEFECT_CATEGORY, x.RANK, x.Zone, x.SHOP, x.BRAND }).ToList();
            List<InputDates> calShift = new List<InputDates>();
            calShift = op.rangeDates;

            foreach (var item in res)
            {
                RangeWiseList listItem = new RangeWiseList();
                listItem.INSP_CHECK_ITEM = item.Key.INSP_CHECK_ITEM;
                listItem.DEFECT_REG_LINE = item.Select(x => x.DEFECT_REG_LINE).FirstOrDefault();
                listItem.ISSUE_REG_TYPE = item.Select(x => x.ISSUE_REG_TYPE).FirstOrDefault();
                listItem.ABNORMAL_CONDITION = item.Key.ABNORMAL_CONDITION;
                listItem.DEFECT_CATEGORY = item.Key.DEFECT_CATEGORY;
                listItem.RANK = item.Key.RANK;
                listItem.ZONE = item.Key.Zone;
                listItem.SHOP = item.Key.SHOP;
                listItem.BRAND = item.Key.BRAND;
                foreach (var date in op.rangeDates)
                {
                    if (date.shift == ip.Shift)
                    {
                        var resultShift = item.Where(x => x.DATE >= date.timeOne && x.DATE <= date.timeTwo).ToList();
                        listItem.defCount.Add(resultShift.Count());
                    }
                    else if (ip.Shift == "ALL")
                    {

                        var resultShift = item.Where(x => x.DATE >= date.timeOne && x.DATE <= date.timeTwo).ToList();
                        listItem.defCount.Add(resultShift.Count());
                    }
                    else
                    {
                        listItem.defCount.Add(0);
                    }
                }

                item.ToList().ForEach(z => z.DOK_Status = calShift.SingleOrDefault(x => x.timeOne <= z.DATE && x.timeTwo >= z.DATE)?.shift);

                if (shiftcount > 2)
                {
                    if (ip.DpvType != "ALL")
                    {
                        if (ip.DpvType == "Online")
                        {
                            switch (ip.Shift)
                            {
                                case "W":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    break;
                                case "Y":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    break;
                                case "O":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    break;
                                case "ALL":
                                default:
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.ONLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.ONLINE == "1").Count());
                                    break;
                            }
                        }
                        else
                        {
                            switch (ip.Shift)
                            {
                                case "W":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    break;
                                case "Y":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    break;
                                case "O":
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(0);
                                    break;
                                case "ALL":
                                default:
                                    listItem.defCount.Add(0);
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.OFFLINE == "1").Count());
                                    listItem.defCount.Add(item.Where(x => x.OFFLINE == "1").Count());
                                    break;
                            }
                        }
                    }
                    else
                    {
                        switch (ip.Shift)
                        {
                            case "W":
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                break;
                            case "Y":
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                break;
                            case "O":
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(0);

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O").Count());
                                listItem.defCount.Add(0);

                                break;
                            case "ALL":
                            default:
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.ONLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.ONLINE == "1").Count());

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O" && x.OFFLINE == "1").Count());
                                listItem.defCount.Add(item.Where(x => x.OFFLINE == "1").Count());

                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "W").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y").Count());
                                listItem.defCount.Add(item.Where(x => x.DOK_Status == "O").Count());
                                listItem.defCount.Add(item.Count());
                                break;
                        }
                    }
                }
                else
                {
                    if (ip.DpvType != "ALL")
                    {
                        if (ip.DpvType == "Online")
                        {
                            listItem.defCount.Add(0);
                            listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                            listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                            listItem.defCount.Add(item.Where(x => x.ONLINE == "1").Count());
                        }
                        else
                        {
                            listItem.defCount.Add(0);
                            listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                            listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                            listItem.defCount.Add(item.Where(x => x.OFFLINE == "1").Count());
                        }
                    }
                    else
                    {
                        listItem.defCount.Add(0);
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.ONLINE == "1").Count());
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.ONLINE == "1").Count());
                        listItem.defCount.Add(item.Where(x => x.ONLINE == "1").Count());

                        listItem.defCount.Add(0);
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "W" && x.OFFLINE == "1").Count());
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y" && x.OFFLINE == "1").Count());
                        listItem.defCount.Add(item.Where(x => x.OFFLINE == "1").Count());

                        listItem.defCount.Add(0);
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "W").Count());
                        listItem.defCount.Add(item.Where(x => x.DOK_Status == "Y").Count());
                        listItem.defCount.Add(item.Count());
                    }

                }
                op.rangeOutput.Add(listItem);
            }

            res.Clear();

            op.rangeOutput = op.rangeOutput.OrderByDescending(x => x.defCount[x.defCount.Count - 1]).ToList();

            RangeWiseList list = new RangeWiseList();
            list.BRAND = "Total";

            if (op.rangeOutput.Count > 0)
            {
                for (int i = 0; i < op.rangeOutput[0].defCount.Count; i++)
                {
                    decimal count = 0;

                    for (int j = 0; j < op.rangeOutput.Count; j++)
                    {
                        count += op.rangeOutput[j].defCount[i];
                    }

                    list.defCount.Add(count);
                }
            }

            if (list.defCount.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
            }
            op.rangeOutput.Add(list);

            return rc;
        }

        ///Private
        private List<DateTime> getDates(string date, string shift, string qtr)
        {
            DataTable oData = new DataTable();
            string strQuery = @"DECLARE @FROM_DATE DATETIME 
            DECLARE @TO_DATE DATETIME
            EXEC GETQTR_TIMING '" + date + @"'," + shift + @"," + qtr + @", @FROM_DATE OUTPUT, @TO_DATE OUTPUT
            select @FROM_DATE FROM_DATE, @TO_DATE TO_DATE";
            List<DateTime> dates = new List<DateTime>();

            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
            }

            DateTime fromdate = DateTime.MinValue;
            DateTime todate = DateTime.MinValue;
            if (oData.Rows != null && oData.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(oData.Rows[0]["FROM_DATE"].ToString()))
                {
                    fromdate = Convert.ToDateTime(oData.Rows[0]["FROM_DATE"]);
                }
                if (!string.IsNullOrEmpty(oData.Rows[0]["TO_DATE"].ToString()))
                {
                    todate = Convert.ToDateTime(oData.Rows[0]["TO_DATE"]);
                }

            }

            dates.Add(fromdate);
            dates.Add(todate);

            return dates;
        }

        private int getBewteenDates(List<string> frontDates, ref GetVehicleDefectAnalysisListOP op)
        {
            DataTable tmpCalenderMaster = new DataTable();
            string SqlQueryForCalender = @"select CM.FROM_DATE,CM.TO_DATE,CM.PK_ID_SHIFT_TIMING,CM.PK_ID_SHIFT,
							   SM.SHIFT_NAME from TB_M_CALENDER_MASTER CM
							   left join TB_M_SHIFT_MASTER SM on SM.PK_ID = CM.PK_ID_SHIFT";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForCalender, ref tmpCalenderMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<calender> tmpCalenderList = new List<calender>();
            if (tmpCalenderMaster.Rows != null && tmpCalenderMaster.Rows.Count > 0)
            {
                foreach (DataRow row in tmpCalenderMaster.Rows)
                {
                    calender tmp = new calender();
                    tmp.FROM_DATE = Convert.ToDateTime(row["FROM_DATE"]);
                    tmp.TO_DATE = Convert.ToDateTime(row["TO_DATE"]);
                    tmp.PK_ID_SHIFT_TIMING = row["PK_ID_SHIFT_TIMING"].ToString();
                    tmp.PK_ID_SHIFT = row["PK_ID_SHIFT"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();
                    tmpCalenderList.Add(tmp);
                }
            }

            List<TB_M_SHIFT_TIMING_MASTER> tmpShift = new List<TB_M_SHIFT_TIMING_MASTER>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in frontDates)
            {
                var year = Convert.ToDecimal(item.Substring(6));
                string format = item.Substring(2, 1);
                var tempval = DateTime.MinValue;
                if (format == "-")
                {
                    tempval = DateTime.ParseExact(item, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                if (format == "/")
                {
                    tempval = DateTime.ParseExact(item, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }

                var result = tmpCalenderList.Where(x => x.FROM_DATE <= tempval && x.TO_DATE >= tempval).ToList();

                List<InputDates> dShift = new List<InputDates>();
                foreach (var res in result)
                {
                    InputDates newItem = new InputDates();
                    if (res.PK_ID_SHIFT_TIMING == "1")
                    {
                        var tempTimingone = tmpShift.SingleOrDefault(x => x.PK_ID == 1 && x.SHIFT_YEAR == year);
                        if (format == "-")
                        {
                            newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        }
                        if (format == "/")
                        {
                            newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        }
                    }
                    if (result.Count > 2)
                    {
                        if (res.PK_ID_SHIFT_TIMING == "2")
                        {
                            var tempTimingtwo = tmpShift.Where(x => x.PK_ID == 2 && x.SHIFT_YEAR == year).ToList();
                            if (format == "-")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[0].TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                            }
                            if (format == "/")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[0].TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                            }
                        }
                        if (res.PK_ID_SHIFT_TIMING == "3")
                        {
                            var tempTimingtwo = tmpShift.Where(x => x.PK_ID == 3 && x.SHIFT_YEAR == year).ToList();
                            //if (tempTimingtwo.Count > 1)
                            //{
                            if (format == "-")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture).AddDays(1);
                            }
                            if (format == "/")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture).AddDays(1);
                            }
                            //}
                        }
                    }
                    else
                    {
                        if (res.PK_ID_SHIFT_TIMING == "2")
                        {
                            var tempTimingtwo = tmpShift.Where(x => x.PK_ID == 2 && x.SHIFT_YEAR == year).ToList();
                            if (format == "-")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture).AddDays(1);
                            }
                            if (format == "/")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture).AddDays(1);
                            }
                        }


                    }
                    newItem.shift = res.SHIFT_NAME;
                    dShift.Add(newItem);
                }
                if (result.Count > 2)
                {
                    var Yshift = dShift.SingleOrDefault(x => x.shift == "Y");
                    var Wshift = dShift.SingleOrDefault(x => x.shift == "W");
                    var Oshift = dShift.SingleOrDefault(x => x.shift == "O");
                    op.rangeDates.Add(Wshift);
                    op.rangeDates.Add(Yshift);
                    op.rangeDates.Add(Oshift);
                }
                else
                {
                    var Yshift = dShift.SingleOrDefault(x => x.shift == "Y");
                    var Wshift = dShift.SingleOrDefault(x => x.shift == "W");
                    op.rangeDates.Add(Wshift);
                    op.rangeDates.Add(Yshift);
                }

            }

            return rc;
        }

        private string GetRangeWiseQuery(GetVehicleDefectAnalysisListIP ip, string FROM_DATE, string TO_DATE)
        {
            Initialize(ip);
            int finalLine = (ip.PlantCode == "PLANT 2")
            ? (ip.lineId == "EX" ? _ppoInspectionValue : _finalInspectionValue)
            : (ip.lineId == "PP" ? _ppoInspectionValue : _finalInspectionValue);
            string decisionType = ip.decisionType == "ALL" ? "ALL" : "(" + ip.decisionType + ")";
            string description = ip.Description == "" ? "" : "%" + ip.Description + "%";
            string dpvType = ip.DpvType == "ALL" ? "ALL" : ip.DpvType.ToUpper();
            string defectLine = ip.PlantCode == "PLANT 2" ? "EX" : "PP";
            int defectDiv = ip.divisionId == "ALL" ? 0 : int.Parse(ip.divisionId);
            string isMultiCombValue = ip.isMultiComb ? "1" : "0";

            string defectCodeWildcard = ip.PlantCode == "PLANT 2" ? "%EX%" : "%PP%";
            string SqlQuery = @"
                                --DECLARE @RepairOfflineId INT = 12
                                DECLARE @RepairOfflineId INT =  " + _repairOfflineId + @"
                                DECLARE @FinalLineId INT= " + finalLine + @"
                                --DECLARE @KakuLineId INT= 10
                                DECLARE @KakuLineId INT=  " + _kakuInspectionValue + @"
                                DECLARE @modelID VARCHAR(50)='" + ip.modelID + @"'
                                DECLARE @Defect_VehFun VARCHAR(MAX) = '" + ip.Function + @"'
                                DECLARE @Defect_VehSys VARCHAR(MAX) = '" + ip.system + @"'
                                DECLARE @Defect_Brand VARCHAR(MAX) = '" + ip.brand + @"'
                                DECLARE @Defect_Rank VARCHAR(MAX) = '" + ip.rankName + @"'
                                DECLARE @Defect_Resp VARCHAR(MAX) = '" + ip.resp + @"'
                                DECLARE @isCombinational BIT = " + isMultiCombValue + @"
                                DECLARE @Defect_Division  VARCHAR(MAX) = '" + ip.divisionId + @"'
                                DECLARE @Defect_Category VARCHAR(MAX) = '" + ip.categoryName + @"'
                                DECLARE @Declaration_Type VARCHAR(MAX) = '" + decisionType + @"'
                                DECLARE @Vehicle_zone VARCHAR(MAX) = '" + ip.zone + @"'
                                DECLARE @Description VARCHAR(MAX) = '" + description + @"'
                                DECLARE @DefectCode VARCHAR(10) = '" + ip.lineId + @"'
                                DECLARE @Vehicle_Area VARCHAR(MAX) = '" + ip.area + @"'
                                DECLARE @Decision VARCHAR(20) = '" + dpvType + @"'
                                DECLARE @Suffix VARCHAR(MAX) = '" + ip.suffix + @"'
                                DECLARE @Colour VARCHAR(MAX) = '" + ip.color + @"'
                                DECLARE @defectline VARCHAR(5)='" + defectLine + @"'
                                DECLARE @defectcodeWildcard VARCHAR(10)='" + defectCodeWildcard + @"'
                                DECLARE @WHERE_CONDITION VARCHAR(MAX)
                                DECLARE @SQL VARCHAR(MAX)
                                DECLARE @DivisionId INT= '" + defectDiv + @"'
                                DECLARE @FROM_DATE DATETIME = '" + FROM_DATE + @"'
                                DECLARE @TO_DATE DATETIME = '" + TO_DATE + @"'
							
							IF @isCombinational = 1
BEGIN
    IF @Defect_Rank <> 'ALL' OR @Suffix <> 'ALL' OR @Defect_VehFun <> 'ALL' OR @Defect_VehSys <> 'ALL' OR
       @modelID <> 'ALL' OR @Defect_Resp <> 'ALL' OR @Defect_Category <> 'ALL' OR @Vehicle_zone <> 'ALL' OR 
    @Description <> ''OR @Vehicle_Area <> 'ALL' 
      OR @Colour <> 'ALL' OR @Defect_Brand <> 'ALL'
    BEGIN
        SET @WHERE_CONDITION = '('

        IF @Defect_Rank <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' DEFECT_RANK_NAME IN (''', REPLACE(@Defect_Rank, ',', ''','''), ''')')

         IF @Suffix <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' CONCAT(SUFFIX_CD, MANUAL_CD)  IN (''', REPLACE(@Suffix, ',', ''','''), ''')')

        IF @Defect_VehFun <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' VEHICLE_FUNCTION_NAME IN (''', REPLACE(@Defect_VehFun, ',', ''','''), ''')')

        IF @Defect_VehSys <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' VEHICLE_SYSTEM_NAME IN (''', REPLACE(@Defect_VehSys, ',', ''','''), ''')')

        IF @Vehicle_zone <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' VEHICLE_ZONE IN (''', REPLACE(@Vehicle_zone, ',', ''','''), ''')')

        IF @Defect_Brand <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' BRAND_NAME IN (''', REPLACE(@Defect_Brand, ',', ''','''), ''')')

        IF @modelID <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, 
                                          CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' PK_ID_MODEL = ''', @modelID, '''')

        IF @Defect_Resp <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' DEFECT_RESP_SHOP_NAME IN (''', REPLACE(@Defect_Resp, ',', ''','''), ''')')

        IF @Defect_Category <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' DEFECT_CATAGORY IN (''', REPLACE(@Defect_Category, ',', ''','''), ''')')

       

        IF @Description <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, 
                                          CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' INSPECTION_CHECK_ITEM LIKE ''', @Description, '''')

        

        IF @Vehicle_Area <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' VEHICLE_AREA IN (''', REPLACE(@Vehicle_Area, ',', ''','''), ''')')


        IF @Colour <> 'ALL'
            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, CASE WHEN @WHERE_CONDITION <> '(' THEN ' OR ' ELSE '' END, 
                                          ' COLOR_CD IN (''', REPLACE(@Colour, ',', ''','''), ''')')

        SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ')')
    END
END
ELSE
BEGIN
    IF @Defect_Brand <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' BRAND_NAME IN (''', REPLACE(@Defect_Brand, ',', ''','''), ''')')
                                END
                                IF @Defect_Rank <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' DEFECT_RANK_NAME IN (''', REPLACE(@Defect_Rank, ',', ''','''), ''')')
                                END
                                IF @Defect_VehFun <> 'ALL'
								BEGIN
											IF ISNULL(@WHERE_CONDITION,'') <> ''
											BEGIN
												SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
											END
																				SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' VEHICLE_FUNCTION_NAME IN (''', REPLACE(@Defect_VehFun, ',', ''','''), ''')')
								END
								IF @Defect_VehSys <> 'ALL'
								BEGIN
											IF ISNULL(@WHERE_CONDITION,'') <> ''
											BEGIN
												SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
											END
																				SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' VEHICLE_SYSTEM_NAME IN (''', REPLACE(@Defect_VehSys, ',', ''','''), ''')')
								END
                                IF @modelID <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' PK_ID_MODEL = ''',@modelID,'''')
                                END
                                IF @Defect_Resp <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' DEFECT_RESP_SHOP_NAME IN (''', REPLACE(@Defect_Resp, ',', ''','''), ''')')
                                END
                                IF @Defect_Category <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' DEFECT_CATAGORY IN (''', REPLACE(@Defect_Category, ',', ''','''), ''')')
                                END
                                IF @Vehicle_zone <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                               SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' VEHICLE_ZONE IN (''', REPLACE(@Vehicle_zone, ',', ''','''), ''')')
                                END
                               
                                IF @Description <> ''
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' INSPECTION_CHECK_ITEM like ''',@Description,'''')
                                END
                                IF @Vehicle_Area <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
                                            SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' VEHICLE_AREA IN (''', REPLACE(@Vehicle_Area, ',', ''','''), ''')')
                                END

                                IF @Suffix <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' CONCAT(SUFFIX_CD, MANUAL_CD)  IN (''', REPLACE(@Suffix, ',', ''','''), ''')')
                                END
                                IF @Colour <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
											SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION, ' COLOR_CD IN (''', REPLACE(@Colour, ',', ''','''), ''')')
                                END
                                
                               
                                                                   
END
                                 IF @Declaration_Type <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DECLARATION_TYPE IN ',@Declaration_Type)
                                END
                                IF @Decision <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DECISION = ''',@Decision,'''')
                                END
                                 IF @DefectCode <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_NO like ''%',@DefectCode,'%''')
                                END
                                IF @Defect_Division <> 'ALL'
                                BEGIN
                                    IF ISNULL(@WHERE_CONDITION,'') <> ''
                                    BEGIN
                                        SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
                                    END
                                    SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DIVISION = ''',@Defect_Division,'''')
                                END
                                  
                                IF ISNULL(@WHERE_CONDITION,'') = ''
                                BEGIN
                                SET @WHERE_CONDITION = ' DECLARATION_TYPE NOT IN(5,6) '
                                END
                                
                             
                              /* SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(
                                SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH
                                WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE
                                )*/

                                SELECT DISTINCT SH.PK_ID_VEHICLE INTO #SCANNED_VEH FROM VW_R_VEH_PR_SCAN_HIST SH
								WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE

                                SELECT SH.* INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST SH
								LEFT JOIN TB_R_VEHICLE RV ON RV.PK_ID = SH.PK_ID_VEHICLE
								LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD
								WHERE SH.PK_ID_VEHICLE IN(

								SELECT DISTINCT SH.PK_ID_VEHICLE FROM VW_R_VEH_PR_SCAN_HIST SH

								WHERE SCANNED_DATE >= @FROM_DATE AND SCANNED_DATE <= @TO_DATE

								) AND SH.PK_ID_DIVISION =  @DivisionId
								DROP TABLE #SCANNED_VEH 

                                SELECT RV.PK_ID,RV.KAKU_STATUS,RV.UPDATE_ON,RV.SUFFIX_CD,RV.MANUAL_CD,RV.COLOR_CD,RV.MODEL_CD,
                                FINAL_LINE_SCAN_DTLS.SCANNED_DATE FINAL_LINE_SCAN_DTLS_SCANNED_DATE,
                                NEXT_SCAN_AFTER_FINAL.PK_ID_LINE NEXT_SCAN_AFTER_FINAL_PK_ID_LINE,NEXT_SCAN_AFTER_FINAL.SCANNED_DATE NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,
                                KAKU_LINE_SCAN_DTLS.SCANNED_DATE KAKU_LINE_SCAN_DTLS_SCANNED_DATE,
                                NEXT_SCAN_AFTER_KAKU.PK_ID_LINE NEXT_SCAN_AFTER_KAKU_PK_ID_LINE,NEXT_SCAN_AFTER_KAKU.SCANNED_DATE NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,BM.BRAND_NAME,SM.PK_ID_MODEL
                                INTO #TMP_R_VEHICLE FROM VW_R_VEHICLE RV
                                --LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD 
                                --LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID =SM.PK_ID_BRAND_NAME
                                LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(RV.MODEL_CD, '-', '')
                                LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = RV.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                LEFT JOIN TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SM.PK_ID_KATASHIKI 
                                LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND PK_ID_PROCESS = 0 AND PK_ID_LINE = @FinalLineId ORDER BY PK_ID ASC
                                )
                                FINAL_LINE_SCAN_DTLS
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> @FinalLineId ORDER BY PK_ID ASC
                                )
                                NEXT_SCAN_AFTER_FINAL
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID 
                                AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE = @KakuLineId ORDER BY PK_ID ASC
                                )
                                KAKU_LINE_SCAN_DTLS
                                OUTER APPLY(
                                SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = RV.PK_ID AND 
                                SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> @KakuLineId ORDER BY PK_ID ASC
                                )               
                                NEXT_SCAN_AFTER_KAKU
                                WHERE RV.PK_ID IN(
                               SELECT PK_ID_VEHICLE FROM #TMP_R_VEH_PR_SCAN_HIST
                                )                                              

                                IF @DefectCode = 'CS' 
                                BEGIN
			                                SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,
			                                DEFECT_CATAGORY,VEHICLE_ZONE ,PK_ID_DIVISION,
			                              CASE DECLARATION_TYPE 
                                             WHEN 2 THEN CASE WHEN SPEC_DETAILS.PART_SCAN_FLAG=0 
                                             THEN
                                              CASE ISNULL(SPEC_DETAILS.AB_CONDITION , '') 
                                              WHEN '' THEN ABNORMILITY_CONDITION 
                                              ELSE CONCAT(VDH.ABNORMILITY_CONDITION,' (' , SPEC_DETAILS.AB_CONDITION ,')') END
                                             ELSE CASE  WHEN ISNULL(SPEC_DETAILS.AB_CONDITION, '') = '' THEN ABNORMILITY_CONDITION 
											 ELSE CASE	WHEN VDH.DEFECT_DESCRIPTION NOT LIKE '%Group Validation%' THEN 
												CONCAT(SUBSTRING(VDH.DEFECT_DESCRIPTION, CHARINDEX(':', VDH.DEFECT_DESCRIPTION) + 1, LEN(VDH.DEFECT_DESCRIPTION)), ' (',SPEC_DETAILS.AB_CONDITION,')')
												ELSE CONCAT(LEFT(VDH.DEFECT_DESCRIPTION, CHARINDEX(',', VDH.DEFECT_DESCRIPTION + ',') - 1),'(GRP. VAL Mismatch)')
												END 
										    END END
                                            ELSE ABNORMILITY_CONDITION END AS ABNORMILITY_CONDITION,
			                                    CASE DECLARATION_TYPE
			                                    WHEN 1 THEN  AREA_DETAILS.AREA_MAIN_NAME
			                                    ELSE VEHICLE_AREA END AS VEHICLE_AREA,
			                                CASE DECLARATION_TYPE 
			                                    WHEN 3 THEN DEFECT_DESCRIPTION  
			                                    WHEN 4 THEN DEFECT_DESCRIPTION
			                                    ELSE INSPECTION_CHECK_ITEM END AS INSPECTION_CHECK_ITEM,
			                                CASE 
			                                    WHEN DEFECT_STATUS.PK_ID_RANK IS NULL THEN PK_ID_DEFECT_RANK 
			                                    ELSE DEFECT_STATUS.PK_ID_RANK END AS DEFECT_RANK,
			                                VEH_FUNCTION_DETAILS.VEHICLE_FUNCTION_NAME,
											VEH_SYSTEM_DETAILS.VEHICLE_SYSTEM_NAME,
											IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
			                                DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP 
			                                INTO #TMP_R_VEH_DEFECT_HCS 
			                                FROM VW_R_VEH_DEFECT_H VDH
			                                OUTER APPLY(
					                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
			                                )DEFECT_STATUS
			                                OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG ,SCM.PK_ID_VEHICLE_FUNCTION,SCM.PK_ID_VEHICLE_SYSTEM FROM TB_M_SPEC_CONDITION SC
                                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                                    WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2	--AND SC.PK_ID_DIVISION=@DivisionId		                                
                                            )SPEC_DETAILS
											 OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SCM.PK_ID_VEHICLE_FUNCTION ,PK_ID_VEHICLE_SYSTEM
                                                    FROM TB_M_INSP_CHECKITEM SCM WHERE SCM.VEHICLE_INSPECTION_CHECK_ITEM = VDH.INSPECTION_CHECK_ITEM
                                            )CHECK_DETAILS
											OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_FUNCTION
												) FUNC_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_FUNCTION_NAME
													FROM TB_M_VEH_FUNCTION_MASTER VM
													WHERE VM.PK_ID = FUNC_PICK.PK_ID_VEHICLE_FUNCTION
												) AS VEH_FUNCTION_DETAILS
												OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_SYSTEM
												) SYS_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_SYSTEM_NAME 
												FROM TB_M_SYSTEM_MASTER SM 
													WHERE SM.PK_ID = SYS_PICK.PK_ID_VEHICLE_SYSTEM
												) AS VEH_SYSTEM_DETAILS

			                                OUTER APPLY 
			                                (
			                                SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId) 
			                                )AREA_DETAILS
			                                WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO LIKE '%CS%' AND DECLARATION_TYPE IN (1,2,3,4,7,9)  AND VDH.PK_ID_DIVISION=@DivisionId 

			                                ------------------------------------------
			                                SELECT DISTINCT VDH.PK_ID INTO #TEMPTOTALCS FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HCS VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND 
			                                ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
			                                    VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL

			                                ------------------------------------------
			                                SELECT DISTINCT PK_ID  INTO #TEMPONLINECS FROM (
			                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HCS VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND  
		                                    ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
			                                VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,GETDATE()) AND 
			                                VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL
			                                UNION
			                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HCS VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND VDH.IS_REOCCURED = 0 AND 
			                                (NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = @KakuLineId OR NEXT_SCAN_AFTER_FINAL_PK_ID_LINE IS NULL) AND 
			                                    VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
			                                VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,GETDATE()) AND 
			                                VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL
			                                )TMP_ONLINE_CONFIRMED

			                                ------------------------------------------
			                                SELECT  DECISION ,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME,INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
			                                ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME,DM.PK_ID AS DIVISION ,TDH.CREATED_DATE ,VEHICLE_AREA
			                                ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL,RV.MODEL_CD  INTO #TMPDEFEHCS FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINECS
			                                UNION
			                                SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTALCS WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINECS)) AS TAD
			                                LEFT JOIN #TMP_R_VEH_DEFECT_HCS TDH ON TDH.PK_ID = TAD.PK_ID 
			                                LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
			                                LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
			                                LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 
				LEFT JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = TDH.PK_ID_DIVISION
			                                SET @SQL = CONCAT('SELECT DECISION,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_NO,
			                                               DEFECT_CATAGORY, DEFECT_RANK_NAME ,DIVISION, VEHICLE_ZONE,DECLARATION_TYPE,
						                                   DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD,COLOR_CD,MANUAL_CD,BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEHCS WHERE ',@WHERE_CONDITION)
			                                EXEC (@SQL)

			                                ------------------------------------------
			                                DROP TABLE #TMP_R_VEH_DEFECT_HCS
			                                DROP TABLE #TEMPTOTALCS
			                                DROP TABLE #TEMPONLINECS
			                                DROP TABLE #TMPDEFEHCS
                                END
                                ELSE IF @DefectCode = @defectline
                                BEGIN
		                                    SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,
			                                DEFECT_CATAGORY,VEHICLE_ZONE ,PK_ID_DIVISION,
			                                CASE DECLARATION_TYPE 
                                             WHEN 2 THEN CASE WHEN SPEC_DETAILS.PART_SCAN_FLAG=0 
                                             THEN
                                              CASE ISNULL(SPEC_DETAILS.AB_CONDITION , '') 
                                              WHEN '' THEN ABNORMILITY_CONDITION 
                                              ELSE CONCAT(VDH.ABNORMILITY_CONDITION,' (' , SPEC_DETAILS.AB_CONDITION ,')') END
                                             ELSE CASE  WHEN ISNULL(SPEC_DETAILS.AB_CONDITION, '') = '' THEN ABNORMILITY_CONDITION 
											 ELSE CASE	WHEN VDH.DEFECT_DESCRIPTION NOT LIKE '%Group Validation%' THEN 
												CONCAT(SUBSTRING(VDH.DEFECT_DESCRIPTION, CHARINDEX(':', VDH.DEFECT_DESCRIPTION) + 1, LEN(VDH.DEFECT_DESCRIPTION)), ' (',SPEC_DETAILS.AB_CONDITION,')')
												ELSE CONCAT(LEFT(VDH.DEFECT_DESCRIPTION, CHARINDEX(',', VDH.DEFECT_DESCRIPTION + ',') - 1),'(GRP. VAL Mismatch)')
												END 
										    END END
                                            ELSE ABNORMILITY_CONDITION END AS ABNORMILITY_CONDITION,
			                                CASE DECLARATION_TYPE
			                                    WHEN 1 THEN  AREA_DETAILS.AREA_MAIN_NAME
			                                    ELSE VEHICLE_AREA END AS VEHICLE_AREA,
			                                CASE DECLARATION_TYPE 
			                                    WHEN 3 THEN DEFECT_DESCRIPTION  
			                                    WHEN 4 THEN DEFECT_DESCRIPTION
			                                    ELSE INSPECTION_CHECK_ITEM END AS INSPECTION_CHECK_ITEM,
			                                CASE 
			                                    WHEN DEFECT_STATUS.PK_ID_RANK IS NULL THEN PK_ID_DEFECT_RANK 
			                                    ELSE DEFECT_STATUS.PK_ID_RANK END AS DEFECT_RANK,
			                                VEH_FUNCTION_DETAILS.VEHICLE_FUNCTION_NAME,
											VEH_SYSTEM_DETAILS.VEHICLE_SYSTEM_NAME,
											IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
			                                DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP 
			                                INTO #TMP_R_VEH_DEFECT_HEX 
			                                FROM VW_R_VEH_DEFECT_H VDH
			                                OUTER APPLY(
					                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
			                                )DEFECT_STATUS
			                              OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG ,SCM.PK_ID_VEHICLE_FUNCTION,SCM.PK_ID_VEHICLE_SYSTEM FROM TB_M_SPEC_CONDITION SC
                                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                                    WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2	--AND SC.PK_ID_DIVISION=@DivisionId		                                
                                            )SPEC_DETAILS
											 OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SCM.PK_ID_VEHICLE_FUNCTION ,PK_ID_VEHICLE_SYSTEM
                                                    FROM TB_M_INSP_CHECKITEM SCM WHERE SCM.VEHICLE_INSPECTION_CHECK_ITEM = VDH.INSPECTION_CHECK_ITEM
                                            )CHECK_DETAILS
											OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_FUNCTION
												) FUNC_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_FUNCTION_NAME
													FROM TB_M_VEH_FUNCTION_MASTER VM
													WHERE VM.PK_ID = FUNC_PICK.PK_ID_VEHICLE_FUNCTION
												) AS VEH_FUNCTION_DETAILS
												OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_SYSTEM
												) SYS_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_SYSTEM_NAME 
												FROM TB_M_SYSTEM_MASTER SM 
													WHERE SM.PK_ID = SYS_PICK.PK_ID_VEHICLE_SYSTEM
												) AS VEH_SYSTEM_DETAILS

			                                OUTER APPLY 
			                                (
			                                SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId ) 
			                                )AREA_DETAILS
			                                WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO LIKE @defectcodeWildcard AND DECLARATION_TYPE IN (1,2,3,4,7,9)  AND VDH.PK_ID_DIVISION=@DivisionId

			                                ---------------------------------------
	                                        SELECT DISTINCT VDH.PK_ID INTO #TEMPTOTALEX FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HEX VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND 
			                                ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
			                                    VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL

			                                ---------------------------------------
			                                SELECT DISTINCT PK_ID  INTO #TEMPONLINEEX FROM (
			                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HEX VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND  
			                                    ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
			                                VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,GETDATE()) AND 
			                                VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL
			                                UNION
			                                SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
			                                JOIN #TMP_R_VEH_DEFECT_HEX VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
			                                JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
			                                LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
			                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			                                OUTER APPLY(
			                                SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
			                                )LINE_ENDSCAN_STATUS
			                                WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND VDH.IS_REOCCURED = 0 AND 
			                                (NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = @KakuLineId OR NEXT_SCAN_AFTER_FINAL_PK_ID_LINE IS NULL) AND 
			                                VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
			                                VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,GETDATE()) AND 
			                                VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL  
			                                )TMP_ONLINE_CONFIRMED

			                                ---------------------------------------
			                                SELECT  DECISION ,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME, INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
			                                ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME,DM.PK_ID AS DIVISION ,TDH.CREATED_DATE ,VEHICLE_AREA
			                                ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL,RV.MODEL_CD  INTO #TMPDEFEHEX FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINEEX
			                                UNION
			                                SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTALEX WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINEEX)) AS TAD
			                                LEFT JOIN #TMP_R_VEH_DEFECT_HEX TDH ON TDH.PK_ID = TAD.PK_ID 
			                                LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
			                                LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
			                                LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 
				LEFT JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = TDH.PK_ID_DIVISION
			                                SET @SQL = CONCAT('SELECT DECISION,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_NO,
			                                               DEFECT_CATAGORY, DEFECT_RANK_NAME ,DIVISION, VEHICLE_ZONE,
						                                   DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD,COLOR_CD,MANUAL_CD,BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEHEX WHERE ',@WHERE_CONDITION)
			                                EXEC (@SQL)
			                                ----------------------------------------
			                                DROP TABLE #TMP_R_VEH_DEFECT_HEX
			                                DROP TABLE #TEMPTOTALEX
			                                DROP TABLE #TEMPONLINEEX
			                                DROP TABLE #TMPDEFEHEX
                                END
                                ELSE 
                                BEGIN
                                            SELECT PK_ID,PK_ID_PROCESS,PK_ID_VEHICLE,IS_CLOSED,DEFECT_NO,DECLARATION_TYPE,
		                                    DEFECT_CATAGORY,VEHICLE_ZONE , PK_ID_DIVISION,
		                                   CASE DECLARATION_TYPE 
                                             WHEN 2 THEN CASE WHEN SPEC_DETAILS.PART_SCAN_FLAG=0 
                                             THEN
                                              CASE ISNULL(SPEC_DETAILS.AB_CONDITION , '') 
                                              WHEN '' THEN ABNORMILITY_CONDITION 
                                              ELSE CONCAT(VDH.ABNORMILITY_CONDITION,' (' , SPEC_DETAILS.AB_CONDITION ,')') END
                                             ELSE CASE  WHEN ISNULL(SPEC_DETAILS.AB_CONDITION, '') = '' THEN ABNORMILITY_CONDITION 
											 ELSE CASE	WHEN VDH.DEFECT_DESCRIPTION NOT LIKE '%Group Validation%' THEN 
												CONCAT(SUBSTRING(VDH.DEFECT_DESCRIPTION, CHARINDEX(':', VDH.DEFECT_DESCRIPTION) + 1, LEN(VDH.DEFECT_DESCRIPTION)), ' (',SPEC_DETAILS.AB_CONDITION,')')
												ELSE CONCAT(LEFT(VDH.DEFECT_DESCRIPTION, CHARINDEX(',', VDH.DEFECT_DESCRIPTION + ',') - 1),'(GRP. VAL Mismatch)')
												END 
										    END END
                                            ELSE ABNORMILITY_CONDITION END AS ABNORMILITY_CONDITION,
		                                    CASE DECLARATION_TYPE
		                                    WHEN 1 THEN  AREA_DETAILS.AREA_MAIN_NAME 
		                                    ELSE VEHICLE_AREA END AS VEHICLE_AREA,
		                                    CASE DECLARATION_TYPE 
		                                    WHEN 3 THEN DEFECT_DESCRIPTION  
		                                    WHEN 4 THEN DEFECT_DESCRIPTION
                                            WHEN 7 THEN DEFECT_DESCRIPTION
		                                    ELSE INSPECTION_CHECK_ITEM END AS INSPECTION_CHECK_ITEM,
		                                    CASE 
		                                    WHEN DEFECT_STATUS.PK_ID_RANK IS NULL THEN PK_ID_DEFECT_RANK 
		                                    ELSE DEFECT_STATUS.PK_ID_RANK END AS DEFECT_RANK,
		                                    VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME,
											IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
		                                    DEFECT_STATUS.REINSPECTION_DECISION,
                                            CASE 
                                                WHEN DEFECT_STATUS.PK_ID_RESP_SHOP IS NULL THEN VDH.PK_ID_DEFECT_RESP_SHOP 
                                                ELSE DEFECT_STATUS.PK_ID_RESP_SHOP 
                                            END AS PK_ID_RESP_SHOP
		                                    INTO #TMP_R_VEH_DEFECT_H 
		                                    FROM VW_R_VEH_DEFECT_H VDH
		                                    OUTER APPLY(
				                                    SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
		                                    )DEFECT_STATUS
		                                    OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG ,SCM.PK_ID_VEHICLE_FUNCTION,SCM.PK_ID_VEHICLE_SYSTEM FROM TB_M_SPEC_CONDITION SC
                                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                                    WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2	--AND SC.PK_ID_DIVISION=@DivisionId		                                
                                            )SPEC_DETAILS
											 OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SCM.PK_ID_VEHICLE_FUNCTION ,PK_ID_VEHICLE_SYSTEM
                                                    FROM TB_M_INSP_CHECKITEM SCM WHERE SCM.VEHICLE_INSPECTION_CHECK_ITEM = VDH.INSPECTION_CHECK_ITEM
                                            )CHECK_DETAILS
											OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_FUNCTION
												) FUNC_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_FUNCTION_NAME
													FROM TB_M_VEH_FUNCTION_MASTER VM
													WHERE VM.PK_ID = FUNC_PICK.PK_ID_VEHICLE_FUNCTION
												) AS VEH_FUNCTION_DETAILS
												OUTER APPLY 
												(
													SELECT 
														CASE 
															WHEN DECLARATION_TYPE = 2 THEN SPEC_DETAILS.PK_ID_VEHICLE_FUNCTION
															WHEN DECLARATION_TYPE = 1 THEN CHECK_DETAILS.PK_ID_VEHICLE_FUNCTION
														END AS PK_ID_VEHICLE_SYSTEM
												) SYS_PICK

												OUTER APPLY 
												(
													SELECT VEHICLE_SYSTEM_NAME 
												FROM TB_M_SYSTEM_MASTER SM 
													WHERE SM.PK_ID = SYS_PICK.PK_ID_VEHICLE_SYSTEM
												) AS VEH_SYSTEM_DETAILS

		                                    OUTER APPLY 
		                                    (
		                                    SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId) 
		                                    )AREA_DETAILS
		                                    WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO NOT LIKE @defectcodeWildcard AND DEFECT_NO NOT LIKE '%CS%' AND DECLARATION_TYPE IN (1,2,3,4,7,9)  AND VDH.PK_ID_DIVISION=@DivisionId
		
		                                    ----------------------------------------------
		                                    SELECT DISTINCT VDH.PK_ID INTO #TEMPTOTAL FROM #TMP_R_VEH_PR_SCAN_HIST SH
		                                    JOIN #TMP_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
		                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
		                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
		                                    OUTER APPLY(
		                                    SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
		                                    )LINE_ENDSCAN_STATUS
		                                    WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND 
		                                    ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND
		                                        VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL

		                                    ----------------------------------------------
		
		                                     /*SELECT * INTO #TMP_OFFLINE_SCAN FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT PK_ID FROM #TMP_R_VEHICLE) AND PK_ID_LINE = 12*/
                                             SELECT * INTO #TMP_OFFLINE_SCAN FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT PK_ID FROM #TMP_R_VEHICLE) AND PK_ID_LINE = 12

		                                    ----------------------------------------------
		                                    SELECT DISTINCT PK_ID  INTO #TEMPONLINE FROM (
		                                    SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
		                                    JOIN #TMP_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
		                                    JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
		                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
		                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
		                                    OUTER APPLY(
		                                    SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
		                                    )LINE_ENDSCAN_STATUS
		                                    OUTER APPLY(
		                                    SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
		                                    ORDER BY PK_ID ASC
		                                    )OFFLINE_LENDSCAN_STATUS
		                                    WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND  
		                                        ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
		                                    VDH.IS_CLOSED = 1 AND VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_FINAL_SCANNED_DATE,GETDATE()) AND 
		                                    VDH.IS_REOCCURED = 0 AND VDH.REINSPECTION_DECISION <> 'Not a Defect' AND  VDH.REINSPECTION_DECISION IS NOT NULL AND DEFECT_NO NOT LIKE '%of%'
		                                    AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL

		                                    UNION

		                                    SELECT DISTINCT VDH.PK_ID FROM #TMP_R_VEH_PR_SCAN_HIST SH
		                                    JOIN #TMP_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = SH.PK_ID_VEHICLE
		                                    JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
		                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
		                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
		                                    OUTER APPLY(
		                                    SELECT TOP 1 PK_ID_PROCESS FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND SCANNED_DATE > VDH.CREATED_DATE ORDER BY PK_ID ASC
		                                    )LINE_ENDSCAN_STATUS
		                                    OUTER APPLY(
		                                    SELECT TOP 1 SCANNED_DATE FROM #TMP_OFFLINE_SCAN WHERE PK_ID_VEHICLE = SH.PK_ID_VEHICLE AND SCANNED_DATE > VDH.CREATED_DATE AND SCANNED_DATE < VDH.UPDATE_DATE 
		                                    ORDER BY PK_ID ASC
		                                    )OFFLINE_LENDSCAN_STATUS
		                                    WHERE VDH.CREATED_DATE >= @FROM_DATE AND VDH.CREATED_DATE <= @TO_DATE AND VDH.IS_REOCCURED = 0 AND 
		                                    (NEXT_SCAN_AFTER_FINAL_PK_ID_LINE = @KakuLineId OR NEXT_SCAN_AFTER_FINAL_PK_ID_LINE IS NULL) AND 
		                                        VDH.IS_CLOSED = 1 AND ((SH.PK_ID_PROCESS = 0 AND PM.PK_ID_LINE = SH.PK_ID_LINE)  OR (LM.IS_MANDATORY = 0 AND LINE_ENDSCAN_STATUS.PK_ID_PROCESS = 0)) AND 
		                                    VDH.UPDATE_DATE <= ISNULL(NEXT_SCAN_AFTER_KAKU_SCANNED_DATE,GETDATE()) AND 
		                                    VDH.REINSPECTION_DECISION <> 'Not a Defect' AND VDH.REINSPECTION_DECISION IS NOT NULL AND DEFECT_NO NOT LIKE '%of%'
		                                    AND OFFLINE_LENDSCAN_STATUS.SCANNED_DATE IS NULL
		                                    )TMP_ONLINE_CONFIRMED

		                                    ----------------------------------------------
		                                    SELECT DECISION ,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME, INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
		                                    ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME ,DM.PK_ID AS DIVISION,TDH.CREATED_DATE ,VEHICLE_AREA
		                                    ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL,RV.MODEL_CD INTO #TMPDEFEH FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINE
		                                    UNION
		                                    SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTAL WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINE)) AS TAD
		                                    LEFT JOIN #TMP_R_VEH_DEFECT_H TDH ON TDH.PK_ID = TAD.PK_ID 
		                                    LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
		                                    LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
		                                    LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 
												LEFT JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = TDH.PK_ID_DIVISION
		                                    SET @SQL = CONCAT('SELECT DECISION,VEHICLE_SYSTEM_NAME,VEHICLE_FUNCTION_NAME,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,DEFECT_NO,
			                                                    DEFECT_CATAGORY, DEFECT_RANK_NAME ,DIVISION, VEHICLE_ZONE,DECLARATION_TYPE,
						                                        DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD,COLOR_CD,MANUAL_CD, BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEH WHERE ',@WHERE_CONDITION)
		                                    EXEC (@SQL)
		                                    ----------------------------------------------
		                                    DROP TABLE #TMP_R_VEH_DEFECT_H
		                                    DROP TABLE #TMP_OFFLINE_SCAN
		                                    DROP TABLE #TEMPTOTAL
		                                    DROP TABLE #TEMPONLINE
		                                    DROP TABLE #TMPDEFEH
                                    END

                                DROP TABLE #TMP_R_VEHICLE
                                DROP TABLE #TMP_R_VEH_PR_SCAN_HIST";

            return SqlQuery;
        }

    }
}