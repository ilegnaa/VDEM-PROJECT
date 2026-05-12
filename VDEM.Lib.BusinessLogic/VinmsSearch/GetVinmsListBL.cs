using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VinmsSearch;
using VDEM.Lib.Interface.TransactionDataDump;
using System.Collections.Generic;
using System.Data;
using System;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.VinmsSearch
{
    public class GetVinmsListBL : BusinessLogicBC
    {
        private readonly IConfiguration _configuration;

        public GetVinmsListBL(IConfiguration configuration, ref DBConnection dbco)
        {
            _configuration = configuration;
            this.dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch vehicle master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetVinmsList(ref GetVinmsListIP ip, ref GetVinmsListOP op)
        {
            DataTable tmpShiftTimingMaster = new DataTable();
            string SqlQueryForShiftTimingMaster = @"select * from TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = YEAR(GETDATE())";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTimingMaster, ref tmpShiftTimingMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<shiftTiming> tmpShiftTimingMasterList = new List<shiftTiming>();
            if (tmpShiftTimingMaster.Rows != null && tmpShiftTimingMaster.Rows.Count > 0)
            {
                foreach (DataRow row in tmpShiftTimingMaster.Rows)
                {
                    shiftTiming tmp = new shiftTiming();

                    tmp.PK_ID = row["PK_ID"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    string[] startTime = row["FROM_TIME"].ToString().Split(":");
                    string[] endTime = row["TO_TIME"].ToString().Split(":");

                    tmp.FROM_TIME = new TimeSpan(Convert.ToInt32(startTime[0]), Convert.ToInt32(startTime[1]), Convert.ToInt32(startTime[2]));
                    tmp.TO_TIME = new TimeSpan(Convert.ToInt32(endTime[0]), Convert.ToInt32(endTime[1]), Convert.ToInt32(endTime[2]));
                    tmpShiftTimingMasterList.Add(tmp);
                }
            }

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

                    if (!string.IsNullOrEmpty(row["FROM_DATE"].ToString()))
                    {
                        tmp.FROM_DATE = Convert.ToDateTime(row["FROM_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["TO_DATE"].ToString()))
                    {
                        tmp.TO_DATE = Convert.ToDateTime(row["TO_DATE"]);
                    }
                    tmp.PK_ID_SHIFT_TIMING = row["PK_ID_SHIFT_TIMING"].ToString();
                    tmp.PK_ID_SHIFT = row["PK_ID_SHIFT"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    tmpCalenderList.Add(tmp);
                }
            }

            string ModelName = ip.modelID;
            string brandName=ip.brand;
            string suffixName = ip.suffix;
            string fromDate = ip.FromDate;
            string todate = ip.ToDate;
            string fromTime = string.Empty;
            string toTime = string.Empty;
            DataTable tmpCalender = new DataTable();
            string SqlQuery1 = string.Empty;

            DateTime DateFFromDate = new DateTime();
            DateTime.TryParse(fromDate, out DateFFromDate);
            int yearOfFromDate = DateFFromDate.Year;

            if (ip.Shift != "ALL")
            {
                SqlQuery1 = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + fromDate +
                        " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                        todate +
                        " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and STM.SHIFT_YEAR = " + yearOfFromDate + " AND CM.PK_ID_SHIFT in (select PK_ID from TB_M_SHIFT_MASTER where SHIFT_NAME = '" + ip.Shift + "')";
            }
            else
            {
                SqlQuery1 = @"select CM.PK_ID_SHIFT_TIMING,STM.FROM_TIME,STM.TO_TIME from TB_M_CALENDER_MASTER CM 
                        left join TB_M_SHIFT_TIMING_MASTER STM on STM.PK_ID = CM.PK_ID_SHIFT_TIMING
                        where '" + fromDate +
                       " 00:00:00.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE and '" +
                       todate +
                       " 23:59:59.000' BETWEEN CM.FROM_DATE AND CM.TO_DATE AND STM.SHIFT_YEAR = " + yearOfFromDate;
            }
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery1, ref tmpCalender);
            if (rc < 0)
            {

                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpCalender.Rows != null && tmpCalender.Rows.Count == 1)
            {
                fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
                toTime = tmpCalender.Rows[0]["TO_TIME"].ToString();
            }
            if (tmpCalender.Rows != null && tmpCalender.Rows.Count > 1)
            {
                int rowCount = tmpCalender.Rows.Count;
                fromTime = tmpCalender.Rows[0]["FROM_TIME"].ToString();
                toTime = tmpCalender.Rows[rowCount - 1]["TO_TIME"].ToString();
                DateTime dt = DateTime.Parse(ip.ToDate);
                DateTime tmrsDate = dt.AddDays(1);
                todate = tmrsDate.ToString("yyyy-MM-dd");
            }




            string SqlQuery2 = string.Empty;
            DataTable tmpVehList = new DataTable();
            if (string.IsNullOrEmpty(ip.vinNumber))
            {
                if (tmpCalender.Rows.Count > 0)
                {

                    SqlQuery2 = @"select GALC_RO_DATE, VIN, CASE
                                 WHEN MANUAL_CD='#' Then SUFFIX_CD
                                 ELSE CONCAT(SUFFIX_CD,MANUAL_CD)
                                 END as SUFFIX_CD,MANUAL_CD,MANUAL_CD, COLOR_CD, KAKU_STATUS, BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME
                                 from VW_R_VEHICLE VW
								  left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                  left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                    Left join TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                                    left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                  where GALC_RO_DATE >= '" + fromDate + " " + fromTime + "' and GALC_RO_DATE <= '" +
                                  todate + " " + toTime + "' and GALC_RO_DATE is not null";
                }
                else
                {

                    SqlQuery2 = @"select GALC_RO_DATE, VIN, CASE
                                  WHEN MANUAL_CD='#' Then SUFFIX_CD
                                  ELSE CONCAT(SUFFIX_CD,MANUAL_CD)
                                  END as SUFFIX_CD,MANUAL_CD, COLOR_CD, KAKU_STATUS, BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME
                                  from VW_R_VEHICLE VW
								  left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                  left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                   Left join TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                                    left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                  where GALC_RO_DATE >= '" + fromDate + " " + fromTime + @"'and GALC_RO_DATE <= '" +
                                  todate + " " + toTime + @"'and GALC_RO_DATE is not null";
                }
            }
            else
            {
                SqlQuery2 = @"select VEH.GALC_RO_DATE,VEH.VIN,CASE
                               WHEN VEH.MANUAL_CD='#' Then VEH.SUFFIX_CD
                               ELSE CONCAT(VEH.SUFFIX_CD,VEH.MANUAL_CD)
                               END as SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,VEH.KAKU_STATUS,VEH.BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME from VW_R_VEHICLE VEH
                               LEFT JOIN VW_R_VEH_DEFECT_H VDH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                               LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                               LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                               LEFT JOIN TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                               LEFT JOIN TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                               where VEH.VIN = '" + ip.vinNumber + "' and VEH.GALC_RO_DATE is not null";
            }


            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery2, ref tmpVehList);
            if (rc < 0)
            {

                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }


            List<vehDetail> vehList = new List<vehDetail>();
            if (tmpVehList.Rows != null && tmpVehList.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehList.Rows)
                {
                    vehDetail tmp = new vehDetail();
                    if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                    {
                        tmp.R0ScanDate = Convert.ToDateTime(row["GALC_RO_DATE"]);
                    }
                    tmp.VinNumber = row["VIN"].ToString();
                    tmp.SuffixCode = row["SUFFIX_CD"].ToString();
                    tmp.ColorCode = row["COLOR_CD"].ToString();
                    tmp.KakuStatus = row["KAKU_STATUS"].ToString();
                    tmp.BodyNo = row["BODY_NO"].ToString();
                    tmp.ModelName = row["MODEL_NAME"].ToString();
                    tmp.BrandName = row["BRAND_NAME"].ToString();
                    vehList.Add(tmp);
                }

            }

            if (ip.PlantCode == "PLANT 1")
            {
                string SqlQuery3 = string.Empty;
                DataTable tmpVehList1 = new DataTable();
                if (string.IsNullOrEmpty(ip.vinNumber))
                {
                    if (tmpCalender.Rows.Count > 0)
                    {

                        SqlQuery3 = @"select GALC_RO_DATE, VIN, CONCAT(SUFFIX_CD,MANUAL_CD) as SUFFIX_CD,MANUAL_CD, COLOR_CD, KAKU_STATUS, BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME
                                        from TB_R_VEHICLE_CHECKSHEET_P1 VW
                                        left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                        left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                        Left join TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                                        left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                        where GALC_RO_DATE >= '" + fromDate + " " + fromTime + "' and GALC_RO_DATE <= '" +
                                            todate + " " + toTime + "' and GALC_RO_DATE is not null";
                    }
                    else
                    {

                        SqlQuery3 = @"select GALC_RO_DATE, VIN, CONCAT(SUFFIX_CD,MANUAL_CD) as SUFFIX_CD,MANUAL_CD, COLOR_CD, KAKU_STATUS, BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME
                                from TB_R_VEHICLE_CHECKSHEET_P1  VW
                                        left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                        left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                        Left join TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                                        left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                                where GALC_RO_DATE >= '" + fromDate + " 00:00:00.000' and GALC_RO_DATE <= '" +
                                    todate + " 23:59:59.999' and GALC_RO_DATE is not null";
                    }
                }
                else
                {
                    SqlQuery3 = @"select GALC_RO_DATE, VIN, CONCAT(SUFFIX_CD,MANUAL_CD) as SUFFIX_CD,MANUAL_CD, COLOR_CD, KAKU_STATUS, BODY_NO,MM.MODEL_NAME,BM.BRAND_NAME
                                from TB_R_VEHICLE_CHECKSHEET_P1  VW
                                        left join TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
                                        left join TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                        Left join TB_M_MODEL_MASTER MM on MM.PK_ID=SM.PK_ID_MODEL
                                        left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME 
                                where VIN = '" + ip.vinNumber + "' and GALC_RO_DATE is not null";
                }
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery3, ref tmpVehList1);
                if (rc < 0)
                {

                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                if (tmpVehList1.Rows != null && tmpVehList1.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpVehList1.Rows)
                    {
                        vehDetail tmp = new vehDetail();
                        if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                        {
                            tmp.R0ScanDate = Convert.ToDateTime(row["GALC_RO_DATE"]);
                        }
                        tmp.VinNumber = row["VIN"].ToString();
                        tmp.SuffixCode = row["SUFFIX_CD"].ToString();
                        tmp.ColorCode = row["COLOR_CD"].ToString();
                        tmp.KakuStatus = row["KAKU_STATUS"].ToString();
                        tmp.BodyNo = row["BODY_NO"].ToString();
                        tmp.ModelName = row["MODEL_NAME"].ToString();
                        tmp.BrandName = row["BRAND_NAME"].ToString();
                        vehList.Add(tmp);
                    }

                }
            }

            List<vehDetail> vehList1 = new List<vehDetail>();
            vehList1 = vehList.GroupBy(x => x.VinNumber).Select(Y => Y.First()).Distinct().ToList();

            //DataTable tmpBrandDetails = new DataTable();
            //string SqlQueryForBrand = @"select SM.PK_ID as SM_PK_ID,SM.VEHICLE_SUFFIX_CODE,KM.PK_ID as KM_PK_ID,KM.KATASHIKI_CD,
            //                            BM.PK_ID as BM_PK_ID, BM.BRAND_NAME,MM.PK_ID AS MM_PK_ID,MM.MODEL_NAME from TB_M_SUFFIX_MASTER SM
            //                            left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SM.PK_ID_KATASHIKI
            //                            left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
            //                            left join TB_M_MODEL_MASTER MM on SM.PK_ID_MODEL=MM.PK_ID";

            //rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForBrand, ref tmpBrandDetails);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}


            //List<brandDetails> tmpBrand = new List<brandDetails>();
            //if (tmpBrandDetails.Rows != null && tmpBrandDetails.Rows.Count > 0)
            //{
            //    foreach (DataRow row in tmpBrandDetails.Rows)
            //    {
            //        brandDetails tmp = new brandDetails();

            //        tmp.PK_ID_SUFFIX = row["SM_PK_ID"].ToString();
            //        tmp.SUFFIX_CODE = row["VEHICLE_SUFFIX_CODE"].ToString();
            //        tmp.PK_ID_KATASHIKI = row["KM_PK_ID"].ToString();
            //        tmp.KATASHIKI_CD = row["KATASHIKI_CD"].ToString();
            //        tmp.PK_ID_BRAND = row["BM_PK_ID"].ToString();
            //        tmp.BRAND_NAME = row["BRAND_NAME"].ToString();
            //        tmp.PK_ID_MODEL= row["MM_PK_ID"].ToString();
            //        tmp.MODEL_NAME = row["MODEL_NAME"].ToString();

            //        tmpBrand.Add(tmp);
            //    }
            //}

            string reInspectionShiftName = string.Empty;
            for (int i = 0; i < vehList1.Count; i++)
            {
                string suffix = vehList1[i].SuffixCode.Substring(0, 2);
                //brandDetails brandDetail = new brandDetails();
                //brandDetail = tmpBrand.FirstOrDefault(x => x.SUFFIX_CODE == suffix);
                //if (brandDetail != null)
                //{
                //    //vehList1[i].BrandName = brandDetail.BRAND_NAME;
                //    //vehList1[i].ModelName = brandDetail.MODEL_NAME;
                //}
                if (vehList1[i].R0ScanDate != default(DateTime))
                {
                    TimeSpan r0Time = Convert.ToDateTime(vehList1[i].R0ScanDate).TimeOfDay;


                    List<shiftTiming> shiftTiming = new List<shiftTiming>();
                    shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < r0Time && x.TO_TIME > r0Time).ToList();

                    if (shiftTiming.Count > 0)
                    {
                        calender tmpCalenderList1 = new calender();
                        tmpCalenderList1 = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(vehList1[i].R0ScanDate)
                                            && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(vehList1[i].R0ScanDate)
                                            && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID);
                        if (tmpCalenderList1 != null)
                        {
                            vehList1[i].R0ScanShift = tmpCalenderList1.SHIFT_NAME;
                        }

                    }
                }
                if (vehList1[i].R0ScanDate != default(DateTime))
                {
                    vehList1[i].R0ScanTime = Convert.ToDateTime(vehList1[i].R0ScanDate).TimeOfDay;
                }

            }

            for (int i = 0; i < vehList1.Count; i++)
            {
                string fileToCopy = ip.PdfFromPath + vehList1[i].VinNumber + ".pdf";

                bool imagePresent = File.Exists(fileToCopy);
                if (imagePresent == true)
                {
                    vehList1[i].IsScanDocPresent = true;
                }
            }

            if (ip.Scannedstatus == "ScanPending")
            {
                vehList1.RemoveAll(x => x.IsScanDocPresent == true);
            }
            if (ip.Scannedstatus == "ScanComplete")
            {
                vehList1.RemoveAll(x => x.IsScanDocPresent == false);
            }

            if (ip.Shift != "ALL")
            {
                string shift = ip.Shift;
                vehList1.RemoveAll(x => x.R0ScanShift != shift);
            }

            var filteredVehicles = vehList1
                .Where(v => (ModelName == "ALL" || v.ModelName == ModelName) &&
                            (suffixName == "ALL" || v.SuffixCode == suffixName) &&
                            (brandName == "ALL" || v.BrandName == brandName))
                .ToList();

            int KakuCount = filteredVehicles.Count();
            int ScanPdfCount = filteredVehicles.Where(p => p.IsScanDocPresent == true).Count();

            op.KakuCount = KakuCount.ToString();
            op.ScanPendingCount = ScanPdfCount.ToString();
            op.vehicleList = filteredVehicles;
            return rc;
        }


    }
}
