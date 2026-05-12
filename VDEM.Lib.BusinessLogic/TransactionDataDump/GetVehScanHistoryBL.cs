using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionDataDump;
using System.Data;
using System.Collections.Generic;
using VDEM.Lib.Interface.DefectDetails;
using System.IO;
using System;
using static VDEM.Lib.Interface.TransactionDataDump.vehDetails;
using System.Linq;
using System.Globalization;
using System.Collections;

namespace VDEM.Lib.BusinessLogic.TransactionDataDump
{
    public class GetVehScanHistoryBL : BusinessLogicBC
    {
        public GetVehScanHistoryBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Veh scan history.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Veh scan history data</returns>
        public int GetVehScanHistory(ref GetVehScanHistoryIP ip, ref GetVehScanHistoryOP op)
        {
            DataTable tmpVehDetails = new DataTable();
            string SqlQueryForVeh = @"select BODY_NO,SUFFIX_CD,COLOR_CD,VIN,BM.BRAND_NAME,GT.GRADE_NAME,ET.ENGINE_NAME,TT.TRANSMISSION_NAME,DT.DRIVE_NAME,
                                            HT.HANDLE_NAME,FT.FUEL_NAME,DST.DESTINATION_NAME,VEH.CREATED_DATE,VEH.GALC_RO_DATE,VEH.H0_CREATED_DATE
                                            from VW_R_VEHICLE VEH
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
											LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                            left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                            left join TB_M_GRADE_TYPE GT on GT.PK_ID = SM.PK_ID_GRADE_TYPE
                                            left join TB_M_ENGINE_TYPE ET on ET.PK_ID = SM.PK_ID_ENGINE_TYPE
                                            left join TB_M_TRANSMISSION_TYPE TT on TT.PK_ID = SM.PK_ID_TRANSMISSION_TYPE
                                            left join TB_M_DRIVE_TYPE DT on DT.PK_ID = SM.PK_ID_DRIVE_TYPE
                                            left join TB_M_HANDLE_TYPE HT on HT.PK_ID = SM.PK_ID_HANDLE_TYPE
                                            left join TB_M_FUEL_TYPE FT on FT.PK_ID = SM.PK_ID_FUEL_TYPE
                                            left join TB_M_DESTINATION DST on DST.PK_ID = SM.PK_ID_DESTINATION
                                            where VIN = '"+ ip.VinNo +"'";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForVeh, ref tmpVehDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            vehDetails VehDetails = new vehDetails();
            if (tmpVehDetails.Rows != null && tmpVehDetails.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehDetails.Rows)
                {
                    VehDetails.VehicleBodyNo = row["BODY_NO"].ToString();
                    VehDetails.VehicleSuffix = row["SUFFIX_CD"].ToString();
                    VehDetails.VehicleCOlor = row["COLOR_CD"].ToString();
                    VehDetails.VinNo = row["VIN"].ToString();
                    VehDetails.Brand = row["BRAND_NAME"].ToString();
                    VehDetails.Grade = row["GRADE_NAME"].ToString();
                    VehDetails.EngineType = row["ENGINE_NAME"].ToString();
                    VehDetails.Transmission = row["TRANSMISSION_NAME"].ToString();
                    VehDetails.Drive = row["DRIVE_NAME"].ToString();
                    VehDetails.Handle = row["HANDLE_NAME"].ToString();
                    VehDetails.Fuel = row["FUEL_NAME"].ToString();
                    VehDetails.Destination = row["DESTINATION_NAME"].ToString();

                    if(!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        VehDetails.VehN0Date = Convert.ToDateTime(row["CREATED_DATE"]);
                    }

                    if (!string.IsNullOrEmpty(row["GALC_RO_DATE"].ToString()))
                    {
                        VehDetails.VehR0Date = Convert.ToDateTime(row["GALC_RO_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["H0_CREATED_DATE"].ToString()))
                    {
                        VehDetails.VehH0Date = Convert.ToDateTime(row["H0_CREATED_DATE"]);
                    }

                }

            }
           

            DataTable tmpScanHistoryList = new DataTable();
            string sqlQueryForScanHistory = @"select  LM.LINE_NAME,DM.DIVISION_NAME, cast(VSH.SCANNED_DATE as date) as ScannedDate, 
                                            cast(VSH.SCANNED_DATE as time) as ScannedTime,VEHICLE_ENTRY,VSH.SCANNED_DATE,VSH.PK_ID_PROCESS,VSH.LINE_CODE,VSH.SCAN_TYPE,PM.PROCESS_NAME,VSH.SCANNED_BY
                                            from VW_R_VEH_PR_SCAN_HIST VSH
                                            left join VW_R_VEHICLE VEH on VEH.PK_ID = VSH.PK_ID_VEHICLE
                                            left join TB_M_LINE_MASTER LM on LM.PK_ID = VSH.PK_ID_LINE
                                            left join TB_M_DIVISION_MASTER DM on DM.PK_ID = VSH.PK_ID_DIVISION
                                            left join TB_M_PROCESS_MASTER PM on VSH.PK_ID_PROCESS = PM.PK_ID
                                            where VEH.VIN = '" + ip.VinNo + "' ORDER BY SCANNED_DATE";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryForScanHistory, ref tmpScanHistoryList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            

            List<scanDetails> ScanHistoryList  = new List<scanDetails>();
            scanDetails tmpN0 = new scanDetails();
            scanDetails tmpsR0 = new scanDetails();
            scanDetails tmpH0 = new scanDetails();
            if (VehDetails.VehN0Date != default(DateTime))
            {
                tmpN0.SCAN_POINTS = "N0";
                /* tmpN0.SCAN_DATE_TIME = VehDetails.VehN0Date;*/
                tmpN0.SCAN_DATE = VehDetails.VehN0Date.Date;
                tmpN0.SCAN_TIME = VehDetails.VehN0Date.TimeOfDay;
                /* tmpN0.SCAN_SHOP = row["DIVISION_NAME"].ToString();
                */
                tmpN0.SCAN_TYPE = "GALC";
                ScanHistoryList.Add(tmpN0);
            }
            if (VehDetails.VehR0Date != default(DateTime))
            {
                tmpsR0.SCAN_POINTS = "R0";
                /*tmpsR0.SCAN_DATE_TIME = VehDetails.VehR0Date;*/
                tmpsR0.SCAN_DATE = VehDetails.VehR0Date.Date;
                tmpsR0.SCAN_TIME = VehDetails.VehR0Date.TimeOfDay;
                /*  tmpsR0.SCAN_SHOP = row["DIVISION_NAME"].ToString();
                 */
                tmpsR0.SCAN_TYPE = "GALC";
                ScanHistoryList.Add(tmpsR0);
            }
            if (VehDetails.VehH0Date != default(DateTime))
            {
                tmpH0.SCAN_POINTS = "H0";
                tmpH0.SCAN_DATE = VehDetails.VehH0Date.Date;
                tmpH0.SCAN_TIME = VehDetails.VehH0Date.TimeOfDay;
                tmpH0.SCAN_TYPE = "GALC";
                ScanHistoryList.Add(tmpH0);
            }


            if (tmpScanHistoryList.Rows != null && tmpScanHistoryList.Rows.Count > 0)
            {
                foreach (DataRow row in tmpScanHistoryList.Rows)
                {
                    scanDetails tmp = new scanDetails();
                    tmp.SCAN_POINTS = row["LINE_NAME"].ToString();
                    tmp.SCAN_SHOP = row["DIVISION_NAME"].ToString();
                    //tmp.SCAN_TYPE = row["PK_ID_PROCESS"].ToString() != "0" ? "MOBILE" : "GALC";
                    tmp.SCAN_TYPE = row["SCAN_TYPE"].ToString();
                    tmp.PROCESS_NAME= row["PROCESS_NAME"].ToString();
                    tmp.SCANNED_BY = row["SCANNED_BY"].ToString();
                    if ( !string.IsNullOrEmpty(row["SCANNED_DATE"].ToString()))
                    {
                        /* tmp.SCAN_DATE_TIME = Convert.ToDateTime(row["SCANNED_DATE"]);*/
                        DateTime scannedDateTime = Convert.ToDateTime(row["SCANNED_DATE"]);
                        tmp.SCAN_DATE = scannedDateTime.Date;
                        tmp.SCAN_TIME = scannedDateTime.TimeOfDay;
                    }
                    tmp.VEHICLE_ENTRY = row["VEHICLE_ENTRY"].ToString();
                    tmp.LINE_CODE = row["LINE_CODE"].ToString();
                    ScanHistoryList.Add(tmp);
                }
            }
            

            List<String> lineNames = new List<string>();
            lineNames = ScanHistoryList.Select(X => X.SCAN_POINTS).Distinct().ToList();
            List<scanDetails> ScanHistoryList1 = new List<scanDetails>();
            List<scanDetails> ScanHistoryList2 = new List<scanDetails>();
            List<scanDetails> ScanHistoryList3 = new List<scanDetails>();
            
            for (int i=0; i<lineNames.Count;i++)
            {


                if (lineNames[i].ToUpper() == "FUNCTION INSPECTION")
                {
                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "FN1").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS= "Function Inspection 1";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);

                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "FN2").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "Function Inspection 2";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);

                    
                        ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() != "FN1"
                                           && x.LINE_CODE.ToUpper() != "FN2").ToList();
                        foreach (var item in ScanHistoryList1)
                        {
                            item.SCAN_POINTS = "Function Inspection";
                        }
                        ScanHistoryList3.AddRange(ScanHistoryList1);
                    
                }
                else if (lineNames[i].ToUpper() == "KAKU INSPECTION")
                {
                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "KK1").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "Kaku Inspection 1";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);

                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "KK2").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "Kaku Inspection 2";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);
                    
                   
                        ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() != "KK1"
                                           && x.LINE_CODE.ToUpper() != "KK2").ToList();
                        foreach (var item in ScanHistoryList1)
                        {
                            item.SCAN_POINTS = "Kaku Inspection";
                        }
                        ScanHistoryList3.AddRange(ScanHistoryList1);
                    
                }
                else if (lineNames[i].ToUpper() == "RCL")
                {
                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "RC1").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "RCL 1";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);

                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() == "RC2").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "RCL 2";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);

                    
                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i] && x.LINE_CODE.ToUpper() != "RC1"
                                        && x.LINE_CODE.ToUpper() != "RC2").ToList();
                    foreach (var item in ScanHistoryList1)
                    {
                        item.SCAN_POINTS = "RCL";
                    }
                    ScanHistoryList3.AddRange(ScanHistoryList1);
                }
                else
                {
                    ScanHistoryList1 = ScanHistoryList.Where(x => x.SCAN_POINTS == lineNames[i]).ToList();
                    ScanHistoryList3.AddRange(ScanHistoryList1);
                }
                
            }


            /* ScanHistoryList3 = ScanHistoryList3.OrderBy(x => x.SCAN_DATE_TIME).ToList();*/
            ScanHistoryList3 = ScanHistoryList3
             .OrderBy(x => x.SCAN_DATE.Add(x.SCAN_TIME))
             .ToList();


            //Shift Assiging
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

                    tmp.FROM_DATE = Convert.ToDateTime(row["FROM_DATE"]);
                    tmp.TO_DATE = Convert.ToDateTime(row["TO_DATE"]);
                    tmp.PK_ID_SHIFT_TIMING = row["PK_ID_SHIFT_TIMING"].ToString();
                    tmp.PK_ID_SHIFT = row["PK_ID_SHIFT"].ToString();
                    tmp.SHIFT_NAME = row["SHIFT_NAME"].ToString();

                    tmpCalenderList.Add(tmp);
                }
            }

            string inspectedShift = string.Empty;

            /* for (int i=0; i<ScanHistoryList3.Count;i++)
             {
                 if (ScanHistoryList3[i].SCAN_DATE_TIME != null)
                 {
                     TimeSpan reInspectedTime = ScanHistoryList3[i].SCAN_DATE_TIME.TimeOfDay;

                     List<shiftTiming> shiftTiming = new List<shiftTiming>();
                     shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                     if (shiftTiming.Count > 0)
                     {
                         inspectedShift = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < ScanHistoryList3[i].SCAN_DATE_TIME
                                             && x.TO_DATE > ScanHistoryList3[i].SCAN_DATE_TIME
                                             && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                         ScanHistoryList3[i].INSPECTED_SHIFT = inspectedShift;
                     }
                 }
             }*/

            for (int i = 0; i < ScanHistoryList3.Count; i++)
            {
              
                if (ScanHistoryList3[i].SCAN_DATE != default(DateTime) && ScanHistoryList3[i].SCAN_TIME != TimeSpan.Zero)
                {
                  
                    DateTime reInspectedDateTime = ScanHistoryList3[i].SCAN_DATE.Add(ScanHistoryList3[i].SCAN_TIME);
                    List<shiftTiming> shiftTiming = tmpShiftTimingMasterList
                        .Where(x => x.FROM_TIME < reInspectedDateTime.TimeOfDay && x.TO_TIME > reInspectedDateTime.TimeOfDay)
                        .ToList();

                    if (shiftTiming.Count > 0)
                    {
                        inspectedShift = tmpCalenderList.SingleOrDefault(x => x.FROM_DATE < reInspectedDateTime
                                             && x.TO_DATE > reInspectedDateTime
                                             && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                        ScanHistoryList3[i].INSPECTED_SHIFT = inspectedShift;
                    }
                }
            }




            op.vehDetails = VehDetails;
            op.scanDetailsList = ScanHistoryList3;

            return rc;
        }
    }
}
