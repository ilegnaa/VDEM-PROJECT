using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.BcpMaster;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Net.Mail;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Net;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using VDEM.Lib.BusinessLogic.Report;
using System.Diagnostics;
using VDEM.Lib.Interface.TransactionDataDump;
using VDEM.Lib.BusinessLogic.TransactionDataDump;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using System.Security.Policy;


namespace VDEM.Lib.BusinessLogic.BcpMaster
{
    public class PutBCPNewBL : BusinessLogicBC
    {

        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _csInspectionValue;
        private string _startTime;
        private string _endTime;
        public PutBCPNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(PutBCPNewIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _csInspectionValue=ip.CSInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }
        public void Initialize(PutBCPMultipleLineNewIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _csInspectionValue = ip.CSInspection;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }

        /// <summary>
        /// Business logic to create a BCP.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutBCPNew(ref PutBCPNewIP ip, ref PutBCPNewOP op)
        {
            Initialize(ip);
            string processIds = string.Empty;
            for(int i=0; i<ip.processID.Count; i++)
            {
                if (i == 0)
                {
                    processIds = ip.processID[i].ToString();
                }
                else
                {
                    processIds = processIds+","+ ip.processID[i].ToString();
                }
            }
            List<processDetails> processValues = new List<processDetails>();
            DataTable processDetailsTable = new DataTable();
            //string sqlQueryforProcess = @"select VDH.PK_ID, VDH.PK_ID_PROCESS, VDH.IS_CLOSED, VDD.REINSPECTION_DECISION from TB_R_VEH_DEFECT_H VDH
            //left join TB_R_VEH_DEFECT_D VDD on VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
            //WHERE VDH.IS_CLOSED = 1 and VDH.PK_ID_VEHICLE = " + ip.vehicleID + " and VDH.PK_ID_PROCESS in (" +processIds+ ")";
            string sqlQueryforProcess = @"select VDH.PK_ID, VDH.PK_ID_PROCESS, VDH.IS_CLOSED, VDD.REINSPECTION_DECISION from TB_R_VEH_DEFECT_H VDH
            left join TB_R_VEH_DEFECT_D VDD on VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
            WHERE VDH.IS_CLOSED = 1 and VDH.PK_ID_VEHICLE = " + ip.vehicleID + " and VDH.PK_ID_PROCESS in (" +processIds+ ") AND DEFECT_NO IS NULL AND DECLARATION_TYPE NOT IN (8,11)";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryforProcess, ref processDetailsTable);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (processDetailsTable.Rows != null && processDetailsTable.Rows.Count > 0)
            {
                foreach (DataRow row in processDetailsTable.Rows)
                {
                    processDetails tmp = new processDetails();
                    tmp.PK_ID = Convert.ToInt32(row["PK_ID"]);
                    tmp.PK_ID_PROCESS = Convert.ToInt32(row["PK_ID_PROCESS"]);
                    tmp.IS_CLOSED = Convert.ToInt32(row["IS_CLOSED"]);
                    tmp.REINSPECTION_DECISION = row["REINSPECTION_DECISION"].ToString();
                    processValues.Add(tmp);
                }
            }
            var deletingProcessIds = processValues.Select(x => x.PK_ID_PROCESS).ToList();
            ip.processID = ip.processID.Where(x => !deletingProcessIds.Contains(x)).ToList();

            //List<TB_R_VEH_PR_SCAN_HIST> processCompletionInMobile = new List<TB_R_VEH_PR_SCAN_HIST>();
            //whereCondition = "WHERE PK_ID_PROCESS in (" + processIds + ") and PK_ID_LINE = " + ip.lineID + " and PK_ID_VEHICLE = " + ip.vehicleID;
            //rc = dbc.Select(ref errorMessage, whereCondition, ref processCompletionInMobile);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            ////here what ever process we complete Inspection done in mobile from 
            //var incompleteProcessIds = processCompletionInMobile.Where(x => x.ACTION_INITIATED == 0).Select(x => x.PK_ID_PROCESS).ToList();
            //var nonDefProcessIds = processCompletionInMobile.Where(x => x.ACTION_INITIATED == 1).Select(x => x.PK_ID_PROCESS).ToList();

            //bool mobileInspectionDone = incompleteProcessIds.Count == 0;

            //nonDefProcessIds = nonDefProcessIds.Except(incompleteProcessIds).Where(x => !deletingProcessIds.Contains(x)).ToList();

            //ip.processID = ip.processID.Except(nonDefProcessIds).ToList();
            var processIDCount = ip.processID.Count;
            bool exists = ip.processID.Contains(0);
            if (!exists)
            {
                processIDCount += processIDCount;
            }
            if (processIDCount > 1)
            {

                //Table BCP code
                //BCP validation
                List<TB_M_APP_SETTINGS> bcpCode = new List<TB_M_APP_SETTINGS>();
                whereCondition = " WHERE BCP_CODE = '" + ip.BCP_CODE + "' AND PK_ID_DIVISION = " + ip.DivisionId;

                rc = dbc.Select(ref errorMessage, whereCondition, ref bcpCode);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var ipbcpcodeList = ip.BCP_CODE;
                var bcpEmail = "";
                if (bcpCode.Count > 0)
                {
                    bcpEmail = bcpCode[0].EMAIL;
                }

                bcpCode = bcpCode.Where(x => ipbcpcodeList.Contains(x.BCP_CODE)).ToList();

                if (bcpCode.Count == 0)
                {
                    rc = -3;
                }

                if (rc < 0)
                {
                    errorMessage = "ByPass Code is Incorrect";
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                TB_R_VEH_ENTRY_COUNT vehicleEntry = new TB_R_VEH_ENTRY_COUNT();
                whereCondition = " WHERE PK_ID_LINE = " + ip.lineID + " AND PK_ID_VEHICLE = " + ip.vehicleID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleEntry);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                ///Updating/Inserting a record in TB_R_VEH_ENTRY_COUNT
                if (vehicleEntry.PK_ID == 0)
                {
                    vehicleEntry.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                    vehicleEntry.PK_ID_LINE = Convert.ToDecimal(ip.lineID);
                    vehicleEntry.ENTRY_COUNT = 1;
                    vehicleEntry.IS_RE_ENTRY_CONFIRMED = 0;
                    rc = dbc.Save(ref errorMessage, ref vehicleEntry);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                else
                {
                    if (vehicleEntry.ENTRY_COUNT == 0)
                    {
                        vehicleEntry.ENTRY_COUNT = 1;
                        vehicleEntry.IS_RE_ENTRY_CONFIRMED = 0;
                        rc = dbc.Save(ref errorMessage, ref vehicleEntry);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                }

                List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = "WHERE DECLARATION_TYPE IN (5,6) AND IS_CLOSED = 0 AND IS_REOCCURED = 0 AND PK_ID_VEHICLE = " + ip.vehicleID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var ipProcessList = ip.processID;

                tmpDefects = tmpDefects.Where(x => ipProcessList.Contains(x.PK_ID_PROCESS)).ToList();

                List<TB_R_VEH_PR_SCAN_HIST> scanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
                whereCondition = " WHERE PK_ID_LINE = " + ip.lineID + " AND PK_ID_VEHICLE = " + ip.vehicleID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref scanHistory);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var presentList = scanHistory.Where(t => ipProcessList.Contains(t.PK_ID_PROCESS)).ToList();
                var result = presentList.Select(x => x.PK_ID_PROCESS).ToList();
                var remainingList = ipProcessList.Where(x => !result.Contains(x)).ToList();
                ip.remainingCount = remainingList;
                if (remainingList.Count > 0)
                {
                    List<TB_R_VEH_PR_SCAN_HIST> saveScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
                    foreach (var item in remainingList)
                    {
                        TB_R_VEH_PR_SCAN_HIST tmpScan = new TB_R_VEH_PR_SCAN_HIST();
                        tmpScan.VEHICLE_ENTRY = (decimal)vehicleEntry.ENTRY_COUNT;
                        tmpScan.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                        tmpScan.PK_ID_PROCESS = item;
                        tmpScan.LINE_CODE = ip.lineCode;
                        tmpScan.PK_ID_LINE = Convert.ToDecimal(ip.lineID);
                        tmpScan.ACTION_INITIATED = 1;
                        tmpScan.SCANNED_DATE = DateTime.Now;
                        tmpScan.SCANNED_BY = ip.userID;
                        tmpScan.PK_ID_DIVISION = ip.DivisionId;
                        tmpScan.SCAN_TYPE = "WEB";
                        saveScanHistory.Add(tmpScan);
                    }

                    rc = dbc.Save(ref errorMessage, ref saveScanHistory);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if(ip.DivisionId != ip.QIdivisionId)
                    {
                        TB_R_VEH_PR_SCAN_HIST tmpScanQG = new TB_R_VEH_PR_SCAN_HIST();
                        tmpScanQG.VEHICLE_ENTRY = (decimal)vehicleEntry.ENTRY_COUNT;
                        tmpScanQG.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                        tmpScanQG.PK_ID_PROCESS = 0;
                        tmpScanQG.LINE_CODE = ip.lineCode;
                        tmpScanQG.PK_ID_LINE = Convert.ToDecimal(ip.lineID);
                        tmpScanQG.ACTION_INITIATED = 1;
                        tmpScanQG.SCANNED_DATE = DateTime.Now;
                        tmpScanQG.SCANNED_BY = ip.userID;
                        tmpScanQG.PK_ID_DIVISION = ip.DivisionId;
                        tmpScanQG.SCAN_TYPE = "LINE END";
                        rc = dbc.Save(ref errorMessage, ref tmpScanQG);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    List<decimal> scanIds = saveScanHistory.Select(x=>x.PK_ID).ToList();
                    if (scanIds.Count > 0)
                    {
                        var value= UpdateProcessSchedule(scanIds, Convert.ToDecimal(ip.vehicleID));
                        if (value.rc < 0)
                        {
                            op.returnMessage = value.errorMessage;
                            op.returnValue = value.rc;
                            return value.rc;
                        }
                    }
                }
                if (tmpDefects.Count > 0)
                {

                    List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                    for (int i = 0; i < tmpDefects.Count; i++)
                    {
                        tmpDefects[i].IS_CLOSED = true;
                        tmpDefects[i].UPDATE_DATE = DateTime.Now;
                        //tmpDefects[i].UPDATE_BY = ip.vehDefect_H.UPDATE_BY;
                        tmpDefects[i].UPDATE_BY = ip.userID;
                    }
                    rc = dbc.Save(ref errorMessage, ref tmpDefects);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_R_VEH_DEFECT_D> tmpDefectD = new List<TB_R_VEH_DEFECT_D>();
                    for (int i = 0; i < tmpDefects.Count; i++)
                    {
                        TB_R_VEH_DEFECT_D tmp_Defect_D = new TB_R_VEH_DEFECT_D();

                        tmp_Defect_D.PK_ID_VEH_DEFECT = tmpDefects[i].PK_ID;
                        tmp_Defect_D.CREATED_DATE = DateTime.Now;
                        tmp_Defect_D.UPDATE_DATE = DateTime.Now;
                        tmp_Defect_D.REINSPECTION_DECISION = "RE-INSPECTION COMPLETE (BYPASS)";
                        tmp_Defect_D.PK_ID_LINE = Convert.ToDecimal(ip.lineID);
                        tmp_Defect_D.CREATED_BY = ip.userID;
                        tmp_Defect_D.UPDATE_BY = ip.userID;
                        tmpDefectD.Add(tmp_Defect_D);
                    }
                    rc = dbc.Save(ref errorMessage, ref tmpDefectD);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                }

                /// BASED ON THE tmpDefects update THE RECORDS TO H TABLE AS IS_CLOSED = 1 AND UPDATE DATE AND UPDATED BY
                /// BASED ON THE tmpDefects ADD THE RECORDS TO D TABLE AS RE-INSPECTION (BYPASS)

                rc = PutPendingDefects(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<TB_R_VEH_DEFECT_H> tmp_Veh_Defect = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = "WHERE DECLARATION_TYPE IN (5,6) AND IS_CLOSED = 0 AND IS_REOCCURED = 0 AND PK_ID_VEHICLE = " + ip.vehicleID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Veh_Defect);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                // remaining data which are in pending
                tmp_Veh_Defect = tmp_Veh_Defect.Where(x => remainingList.Contains(x.PK_ID_PROCESS)).ToList();

                if (tmp_Veh_Defect.Count > 0)
                {


                    for (int i = 0; i < tmp_Veh_Defect.Count; i++)
                    {
                        List<TB_R_VEH_DEFECT_H> tmpDefect_H = new List<TB_R_VEH_DEFECT_H>();
                        tmp_Veh_Defect[i].IS_CLOSED = true;
                        tmp_Veh_Defect[i].UPDATE_DATE = DateTime.Now;
                        tmp_Veh_Defect[i].UPDATE_BY = ip.userID; //userID we need to update, because it showing null
                    }

                    rc = dbc.Save(ref errorMessage, ref tmp_Veh_Defect);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_R_VEH_DEFECT_D> tmpDefect_D = new List<TB_R_VEH_DEFECT_D>();
                    for (int i = 0; i < tmp_Veh_Defect.Count; i++)
                    {
                        TB_R_VEH_DEFECT_D temp_Table_Defect_D = new TB_R_VEH_DEFECT_D();
                        temp_Table_Defect_D.PK_ID_VEH_DEFECT = tmp_Veh_Defect[i].PK_ID;
                        temp_Table_Defect_D.CREATED_DATE = DateTime.Now;
                        temp_Table_Defect_D.UPDATE_DATE = DateTime.Now;
                        temp_Table_Defect_D.REINSPECTION_DECISION = "RE-INSPECTION COMPLETE (BYPASS)";
                        temp_Table_Defect_D.PK_ID_LINE = Convert.ToDecimal(ip.lineID);
                        temp_Table_Defect_D.CREATED_BY = ip.userID;
                        temp_Table_Defect_D.UPDATE_BY = ip.userID;
                        tmpDefect_D.Add(temp_Table_Defect_D);
                    }
                    rc = dbc.Save(ref errorMessage, ref tmpDefect_D);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                /// added remainingList update THE RECORDS TO H TABLE AS IS_CLOSED = 1 AND UPDATE DATE AND UPDATED BY
                /// added remainingList ADD THE RECORDS TO D TABLE AS RE-INSPECTION (BYPASS)

                if (presentList.Count > 0)
                {
                    List<TB_R_VEH_PR_SCAN_HIST> updScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();

                    foreach (var item in presentList)
                    {
                        if (item.ACTION_INITIATED == 0)
                        {
                            item.ACTION_INITIATED = 1;
                            item.VEHICLE_ENTRY = (decimal)vehicleEntry.ENTRY_COUNT;
                            updScanHistory.Add(item);
                        }
                    }
                    rc = dbc.Save(ref errorMessage, ref updScanHistory);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }



                if (tmp_Veh_Defect.Count == 0 && tmpDefects.Count == 0)
                {
                    rc = -2;
                    errorMessage = "Selected Process Inspection is completed";
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                TB_R_VEHICLE vehiletbl = new TB_R_VEHICLE();
                whereCondition = "WHERE  PK_ID = " + ip.vehicleID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref vehiletbl);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                ip.VinNo = vehiletbl.VIN;
                ip.BodyNo = vehiletbl.BODY_NO;

                List<TB_M_PROCESS_MASTER> processTbl = new List<TB_M_PROCESS_MASTER>();
                whereCondition = " WHERE PK_ID > 0 ";
                rc = dbc.Select(ref errorMessage, whereCondition, ref processTbl);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                foreach (var item in ip.processID)
                {
                    List<pendingInspData> pendingInspDataList = new List<pendingInspData>();
                    var pDetails = processTbl.Where(x => x.PK_ID == item).ToList();
                    int index = ip.processID.IndexOf(item);
                    if (index != -1)
                    {
                        // Ensure ip.processName has enough capacity
                        while (ip.processName.Count <= index)
                        {
                            ip.processName.Add(null); // Or whatever default value you want
                        }

                        ip.processName[index] = pDetails.Count > 0 ? pDetails[0].PROCESS_NAME : ""; // Make sure to handle the case when pDetails is empty
                    }
                    // ip.processName[index] = pDetails[0].PROCESS_NAME;
                }

                TB_M_LINE_MASTER lineTbl = new TB_M_LINE_MASTER();
                whereCondition = "WHERE  PK_ID = " + ip.lineID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref lineTbl);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                ip.lineName = lineTbl.LINE_NAME;

                TB_R_VEH_DEFECT_H defecthTbl = new TB_R_VEH_DEFECT_H();
                whereCondition = "WHERE  PK_ID = " + ip.vehicleID;

                GetPendingInspDetails(ref ip, ref op);

                SendEmail(ref ip, bcpEmail);
            }

            else
            {
                bool isBypass = false;
                bool isCompleted = false;

                foreach (var processValue in processValues)
                {
                    if (processValue.REINSPECTION_DECISION == "RE-INSPECTION COMPLETE (BYPASS)")
                    {
                        isBypass = true;
                    }
                    if (processValue.REINSPECTION_DECISION == "RE-INSPECTION COMPLETE" || processValue.REINSPECTION_DECISION == "RE-INSPECTION COMPLETE (1)")
                    {
                        isCompleted = true;
                    }
                }

                if (isBypass && isCompleted)
                {
                    errorMessage = "Selected Process is Already Completed for Normal Inspection and Bypass Inspection";
                }
                else if (isBypass)
                {
                    errorMessage = "Selected Process is Already ByPassed";
                }
                else if (isCompleted)
                {
                    errorMessage = "Selected Process Inspection is Already Completed";
                }
                //if (isBypass && isCompleted )
                //{
                //    errorMessage = "Selected process Inspection is Already Completed";
                //}
                //else if (isBypass && isCompleted && !mobileInspectionDone)
                //{
                //    errorMessage = "Selected process Inspection and Bypass Inspection Already Completed";
                //}
                //else if (isBypass && !isCompleted && mobileInspectionDone)
                //{
                //    errorMessage = "Selected process Inspection and Bypass Inspection Already Completed";
                //}
                //else if (!isBypass && isCompleted && mobileInspectionDone)
                //{
                //    errorMessage = "Selected process Inspection Already Completed";
                //}
                //else if (isBypass && !isCompleted && !mobileInspectionDone)
                //{
                //    errorMessage = "Selected Process is Already ByPassed";
                //}
                //else if (isCompleted && !isBypass && !mobileInspectionDone)
                //{
                //    errorMessage = "Selected process Inspection Already Completed";
                //}
                //else if (mobileInspectionDone && !isBypass && !isCompleted)
                //{
                //    errorMessage = "Selected process Inspection Already Completed";
                //}

                rc = -2;
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            return rc;
        }

        public (int rc, string errorMessage) UpdateProcessSchedule(List<decimal> scanIds,decimal vehicleID)
        {
            DataSet scheduleDataSet = new DataSet();
            if (scanIds.Count > 0)
            {
                List<string> QueryLists = new List<string>();
                string query = "";
                foreach (var item in scanIds)
                {
                    query = @" 
                                    DECLARE @APPLICABLE_SCHEDULE_ID INT
                                    DECLARE @PK_ID_VEHICLE INT = " + vehicleID+ @"
                                    DECLARE @PK_ID_PROCESS INT
                                    DECLARE @IMPLEMENTED_DATETIME DATETIME
                                    DECLARE @SCANNED_DATETIME DATETIME = GETDATE()
                                    DECLARE @MODELID INT
                                    DECLARE @IMPLEMENT_TIME TIME
                                    DECLARE @IMPLEMENTVEHICLE INT
                                    DECLARE @VEHICLESCANNEDTIME DATETIME
                                    DECLARE @SCANID INT = " + item + @"
									DECLARE @CREATED_BY VARCHAR(30) 
									DECLARE @SCANTYPE VARCHAR(20) = 'WEB'

                                    SELECT @VEHICLESCANNEDTIME = SCANNED_DATE,@CREATED_BY=SCANNED_BY FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID = @SCANID

                                    SELECT @APPLICABLE_SCHEDULE_ID = APPLICABLE_SCHEDULE_ID, @VEHICLESCANNEDTIME = SCANNED_DATE, @PK_ID_PROCESS = PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST
                                    WHERE PK_ID = @SCANID
								    DECLARE @PLANTCODE VARCHAR(30)
								    DECLARE @PK_ID_DIVISION NUMERIC(18,0)
								    SELECT @PLANTCODE=PLANT_CD FROM TB_M_PLANT_MASTER WHERE PK_ID IN (SELECT PK_ID_PLANT FROM TB_M_SCHEDULE WHERE PK_ID=@APPLICABLE_SCHEDULE_ID)

                                    IF @APPLICABLE_SCHEDULE_ID IS NOT NULL AND @APPLICABLE_SCHEDULE_ID<>0
                                    BEGIN
                                        SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME),
                                        @IMPLEMENT_TIME = SCHEDULE_IMPLIMENT_TIME,@IMPLEMENTVEHICLE = PK_ID_VEHICLE,@MODELID=PK_ID_MODEL,@PK_ID_DIVISION=PK_ID_DIVISION FROM TB_M_SCHEDULE
                                        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1;

                                        DECLARE @EXPIREDDATETIME DATETIME

									    SELECT TOP 1 @EXPIREDDATETIME = CAST(CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(ISNULL(SCHEDULE_IMPLIMENT_TIME, '00:00:00') AS DATETIME)AS DATETIME)
									    FROM TB_M_SCHEDULE WHERE PK_ID > @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL=@MODELID AND IS_ACTIVE = 1 AND SCHEDULE_IMPLIMENT_DATE IS NOT NULL
									    ORDER BY PK_ID ASC

                                        IF DATEDIFF(DAY, @EXPIREDDATETIME, @VEHICLESCANNEDTIME) >= 64
                                        BEGIN
                                            SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID FROM TB_M_SCHEDULE
                                            WHERE PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1 AND PK_ID_MODEL=@MODELID AND CAST(SCHEDULE_IMPLIMENT_DATE AS DATE) <= CAST(@VEHICLESCANNEDTIME AS DATE)
                                            ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;

                                            UPDATE TB_R_VEH_PR_SCAN_HIST
                                            SET APPLICABLE_SCHEDULE_ID = @APPLICABLE_SCHEDULE_ID
                                            WHERE PK_ID = @SCANID
                                        END
                                        ELSE
                                        BEGIN
                                            IF @IMPLEMENT_TIME IS NULL
                                            BEGIN
                                                UPDATE TB_M_SCHEDULE
                                                SET SCHEDULE_IMPLIMENT_TIME = @VEHICLESCANNEDTIME
                                                WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
                                                INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET SCHEDULE_IMPLIMENT_TIME = ''' 
													+ CONVERT(VARCHAR(30), @VEHICLESCANNEDTIME, 120) 
													+ ''' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                            END
                                            IF @IMPLEMENTVEHICLE IS NULL
                                            BEGIN
                                                UPDATE TB_M_SCHEDULE
                                                SET PK_ID_VEHICLE = @PK_ID_VEHICLE
                                                WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
                                                INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET PK_ID_VEHICLE = ' 
													+ CAST(@PK_ID_VEHICLE AS VARCHAR(10)) 
													+ ' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                            END
                                        END
                                    INSERT INTO TB_R_VEH_PR_SCAN_HIST(PK_ID_VEHICLE, PK_ID_PROCESS, SCANNED_DATE, SCANNED_BY, VEHICLE_ENTRY, ACTION_INITIATED, LINE_CODE, PK_ID_LINE, PK_ID_DIVISION, SCAN_TYPE, APPLICABLE_SCHEDULE_ID)
                                    SELECT @PK_ID_VEHICLE, @PK_ID_PROCESS, @SCANNED_DATETIME, @CREATED_BY, VEC.ENTRY_COUNT,1,LM.LINE_CODE,LM.PK_ID,LM.PK_ID_DIVISION,@SCANTYPE, @APPLICABLE_SCHEDULE_ID FROM TB_M_PROCESS_MASTER PM
                                    JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                    LEFT JOIN TB_R_VEH_ENTRY_COUNT VEC ON VEC.PK_ID_VEHICLE = @PK_ID_VEHICLE AND VEC.PK_ID_LINE = LM.PK_ID
                                    WHERE PM.PK_ID = @PK_ID_PROCESS;
                                    END
                                    ELSE
                                    BEGIN
                                        SELECT TOP 1 @MODELID = CASE WHEN ISNULL(V.MODEL_CD, '') <> '' THEN
                                                        (SELECT TOP 1 PK_ID_MODEL FROM TB_M_KATASHIKI_MASTER WHERE KATASHIKI_CD = REPLACE(V.MODEL_CD, '-', ''))
                                                    ELSE
                                                        (SELECT TOP 1 PK_ID_MODEL FROM TB_M_SUFFIX_MASTER WHERE VEHICLE_SUFFIX_CODE = V.SUFFIX_CD)
                                                END
                                        FROM TB_R_VEHICLE V
                                        WHERE PK_ID = @PK_ID_VEHICLE

                                        SELECT TOP 1 @APPLICABLE_SCHEDULE_ID = PK_ID,
                                            @IMPLEMENTED_DATETIME = CASE WHEN SCHEDULE_IMPLIMENT_TIME IS NOT NULL
                                                        THEN CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME)
                                                    ELSE CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME)
                                                END
                                        FROM TB_M_SCHEDULE
                                        WHERE IS_ACTIVE = 1 AND PK_ID_PROCESS = @PK_ID_PROCESS AND PK_ID_MODEL = @MODELID
                                            AND(
                                                (SCHEDULE_IMPLIMENT_TIME IS NOT NULL
                                                    AND @VEHICLESCANNEDTIME >= CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME) + CAST(SCHEDULE_IMPLIMENT_TIME AS DATETIME))
                                                OR
                                                (SCHEDULE_IMPLIMENT_TIME IS NULL
                                                    AND @PK_ID_VEHICLE >= ISNULL(PK_ID_VEHICLE, PK_ID_SUBASSY))
                                            )
                                        ORDER BY SCHEDULE_IMPLIMENT_DATE DESC, PK_ID DESC;
    									SELECT @PLANTCODE=PLANT_CD FROM TB_M_PLANT_MASTER WHERE PK_ID IN (SELECT PK_ID_PLANT FROM TB_M_SCHEDULE WHERE PK_ID=@APPLICABLE_SCHEDULE_ID)
                                        UPDATE TB_R_VEH_PR_SCAN_HIST
                                        SET APPLICABLE_SCHEDULE_ID = @APPLICABLE_SCHEDULE_ID
                                        WHERE PK_ID = @SCANID

                                        SELECT TOP 1 @IMPLEMENTED_DATETIME = CAST(SCHEDULE_IMPLIMENT_DATE AS DATETIME),@IMPLEMENT_TIME = SCHEDULE_IMPLIMENT_TIME,@IMPLEMENTVEHICLE = PK_ID_VEHICLE FROM TB_M_SCHEDULE
                                        WHERE PK_ID = @APPLICABLE_SCHEDULE_ID AND PK_ID_PROCESS = @PK_ID_PROCESS AND IS_ACTIVE = 1;
                                        IF @IMPLEMENT_TIME IS NULL
                                        BEGIN
                                            UPDATE TB_M_SCHEDULE
                                            SET SCHEDULE_IMPLIMENT_TIME = @VEHICLESCANNEDTIME
                                            WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
                                            INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET SCHEDULE_IMPLIMENT_TIME = ''' 
													+ CONVERT(VARCHAR(30), @VEHICLESCANNEDTIME, 120) 
													+ ''' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                        END
                                        IF @IMPLEMENTVEHICLE IS NULL
                                        BEGIN
                                            UPDATE TB_M_SCHEDULE
                                            SET PK_ID_VEHICLE = @PK_ID_VEHICLE
                                            WHERE PK_ID = @APPLICABLE_SCHEDULE_ID
                                            INSERT INTO TB_M_PROCESS_MASTER_SYNC (QUERY_STRING, TABLE_NAME,ID,PLANT_CD,PK_ID_DIVISION)
												VALUES (
													'UPDATE TB_M_SCHEDULE SET PK_ID_VEHICLE = ' 
													+ CAST(@PK_ID_VEHICLE AS VARCHAR(10)) 
													+ ' WHERE PK_ID = ' 
													+ CAST(@APPLICABLE_SCHEDULE_ID AS VARCHAR(10)),
													'TB_M_SCHEDULE',@APPLICABLE_SCHEDULE_ID,@PLANTCODE,@PK_ID_DIVISION
												);
                                        END
                                    END";
                    QueryLists.Add(query);
                }
                rc = dbc.ExecuteSql(ref errorMessage, QueryLists, ref scheduleDataSet);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    return (rc,errorMessage);
                }
            }
            return (0,"");
        }

        public void SendEmail(ref PutBCPNewIP ip, string bcpEmail)
        {
            Initialize(ip);
            // Generating Excel Sheet
            string currentDateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            string excelDateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //string filePath = @ip.FILE_PATH;
            string filePath = @"D:\Bypass\bypass_inspection"+ excelDateTime+".xlsx";
            try
            {
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
                {
                    // Add a WorkbookPart to the document
                    WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // Add a Sheets to the Workbook
                    Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());

                    // Add a Sheet to the Sheets
                    Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "bypass_inspection_data" };
                    sheets.Append(sheet);

                    // Populate some data into the worksheet
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                    Row r1 = new Row();
                    r1.Append(new Cell() { CellValue = new CellValue("Report Date & Time:"), DataType = CellValues.String });
                    r1.Append(new Cell() { CellValue = new CellValue(currentDateTime), DataType = CellValues.String });
                    sheetData.Append(r1);

                    Row row1 = new Row();
                    row1.Append(new Cell() { CellValue = new CellValue("SL_NO"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VIN"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("BODY_NO"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_SUFFIX"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_COLOR"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_BRAND"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_USER_ID"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_TIME"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_SHIFT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_DEPT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_CHECK_TYPE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_PROCESS"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEHICLE_AREA"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_CHECK_ITEM_OR_SPEC_ITEM"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_REASON"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_RESP"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("STANDARD_RE_INSPECTION_LOC"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_USER_ID"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_TIME"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_SHIFT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("ACTUAL_VALUE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTION_STATUS"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSP_AFTER_FINAL_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PLANT_DOK_STATUS"), DataType = CellValues.String });
                    if (ip.PlantCode == "PLANT 2"){
                        row1.Append(new Cell() { CellValue = new CellValue("EXPORT_DOK_STATUS"), DataType = CellValues.String });
                    }
                    else 
                    {
                        row1.Append(new Cell() { CellValue = new CellValue("PPO_DOK_STATUS"), DataType = CellValues.String }); 
                    }
                    sheetData.Append(row1);

                    int rowNumber = 1;
                    foreach (var data in ip.pendingInspData)
                    {
                        Row row2 = new Row();
                        row2.Append(new Cell() { CellValue = new CellValue(data.SL_NO), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VIN), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.BODY_NO), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_SUFFIX.Substring(2, 1) != "#" ? data.VEH_SUFFIX : data.VEH_SUFFIX.Substring(0, 2)), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_COLOR), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_BRAND), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_USER_ID), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_TIME), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_SHIFT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_DEPT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_CHECK_TYPE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_PROCESS), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEHICLE_AREA), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_CHECK_ITEM_OR_SPEC_ITEM), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_REASON), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_RESP), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.STANDARD_RE_INSPECTION_LOC), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_USER_ID), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_TIME), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_SHIFT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.ACTUAL_VALUE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTION_STATUS), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSP_AFTER_FINAL_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PLANT_DOK_STATUS), DataType = CellValues.String });
                        if (ip.PlantCode == "PLANT 2") {
                            row2.Append(new Cell() { CellValue = new CellValue(data.EXPORT_DOK_STATUS), DataType = CellValues.String });
                        }
                        else
                        {
                            row2.Append(new Cell() { CellValue = new CellValue(data.PPO_DOK_STATUS), DataType = CellValues.String });
                        }
                        sheetData.Append(row2);
                        rowNumber++;
                    }

                }

            }
            catch (Exception ex)
            {
                log.Error("Mail sending failed : " + ex.Message);
            }

            log.Info("Sending mail initiated");

            try

            {
                string currentDate = DateTime.Now.ToString("dd-MM-yyyy");

                string Mailserverengine = "OutLook";

                if (Mailserverengine.Trim().ToUpper() == "OUTLOOK")

                {

                    string strMailServer = ip.ipAddress;

                    string strUserName = ip.UserName;

                    string strPassword = ip.Password;

                    string strMailFrom = ip.EmailFrom;

                    int smptPortNo = int.Parse(ip.strMailPortNo);

                    bool smptSSL = bool.Parse(ip.SMTPEnableSSL);

                    string hTem = ip.htmlTemplate;

                    hTem = hTem.Replace("@VINNO", ip.VinNo);

                    hTem = hTem.Replace("@USERNAME", ip.userID);

                    hTem = hTem.Replace("@DATATIME", currentDateTime);


                    MailMessage mailMessage = new MailMessage();

                    SmtpClient smtpClient = new SmtpClient(strMailServer, smptPortNo);

                    System.Net.NetworkCredential networkCredential = new System.Net.NetworkCredential(strUserName, strPassword);

                    mailMessage.From = new System.Net.Mail.MailAddress(strMailFrom);

                    string[] arrMailTo = new string[] { bcpEmail };

                    foreach (string MailTo in arrMailTo)

                    {

                        if (MailTo.Trim() != "")

                            mailMessage.To.Add(MailTo);

                    }

                    /*string[] arrMailCC = new string[] { "tf_ganesh@toyota-kirloskar.co.in" };

                    foreach (string MailCc in arrMailCC)

                    {

                        if (MailCc.Trim() != "")

                            mailMessage.CC.Add(MailCc);

                    }*/

                    mailMessage.Subject = "Bypass Inspection";

                    mailMessage.Body = @hTem;

                    /*$"VIN: {ip.VinNo} inspection was bypassed by team member {ip.userID}, {currentDateTime}\n\n" +

                                   $"\nPlease find the details attached in the Excel sheet.\n\n" +

                                   $"\n\nRegards,\nVDEM";*/

                    mailMessage.Priority = MailPriority.Normal;

                    mailMessage.BodyEncoding = System.Text.Encoding.Default;

                    mailMessage.IsBodyHtml = true;

                    // string attachmentPath = @"D:\tkm\bypass_inspection.xlsx"; // Replace with your file path

                    Attachment attachment = new Attachment(filePath);

                    mailMessage.Attachments.Add(attachment);

                    smtpClient.EnableSsl = false;

                    smtpClient.UseDefaultCredentials = false;

                    smtpClient.Credentials = networkCredential;

                    try

                    {

                        smtpClient.Send(mailMessage);

                        log.Info("Email sent successfully.");

                    }

                    catch (Exception ex)

                    {

                        log.Error("Mail sending failed : " + ex.Message);

                    }

                    log.Info("Mail sent");

                }

            }

            catch (Exception ex)

            {

                log.Error("An error occurred in SendEmail: " + ex.Message);

            }
        }

        public int PutPendingDefects(ref PutBCPNewIP ip, ref PutBCPNewOP op)
        {
            Initialize(ip);
            List<int> insertedPkIds = new List<int>();
            int pk_id = 0;

            string SqlQuery = @"
			DECLARE @LineId NUMERIC(18,0)
			DECLARE @PK_ID_PROCESS NUMERIC(18,0)
			DECLARE @PROCESS_CODE VARCHAR(100)
			DECLARE @DECLARATION_TYPE NUMERIC(18,0)
			DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
			DECLARE @DEFECT_SOURCE NUMERIC(18,0)
			DECLARE @IS_CLOSED NUMERIC(18,0)
			DECLARE @PK_ID_REASON NUMERIC(18,0)
			DECLARE @DEFECT_RESP_SHOP VARCHAR(100)
			DECLARE @DEFECT_DESCRIPTION VARCHAR(100)
			DECLARE @SHOP_NAME VARCHAR(100)
			DECLARE @CREATED_BY VARCHAR(100)
			DECLARE @ENTRY_COUNT NUMERIC(18,0)
			DECLARE @SL_NO NUMERIC(18,0)
			DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
			DECLARE @USER_DEPT VARCHAR(100)
            DECLARE @PK_ID_DIVISION NUMERIC(18,0)

			set @LineId = {0}
			SET @PK_ID_VEHICLE = {1}
			SET @CREATED_BY ='{2}'
			SET @PK_ID_PROCESS = {3}
			SET @PROCESS_CODE = '{4}'   
			SET @ENTRY_COUNT = {5}    
            SET @PK_ID_DIVISION={6}
			
			/*SET @DECLARATION_TYPE = 5*/
            IF EXISTS(SELECT 1 FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE PK_ID_PROCESS=@PK_ID_PROCESS)
               BEGIN
                    SET @DECLARATION_TYPE = 5
               END
               ELSE
               BEGIN
                    SET @DECLARATION_TYPE = 6
               END
			SET @DEFECT_SOURCE = 2
			SET @IS_CLOSED = 0

			SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
			JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS

			SELECT @PK_ID_REASON = RM.PK_ID,@DEFECT_DESCRIPTION = RM.REASON,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
			LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY WHERE RM.IS_ACTIVE = 1 AND RM.REASON = 'INSPECTION MISS'

			SELECT @SL_NO = ISNULL(MAX(SL_NO),0) + 1 FROM TB_R_VEH_DEFECT_H WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
			
			IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(PK_ID_AREA,0) = 0 AND 
			DECLARATION_TYPE = @DECLARATION_TYPE)
			BEGIN
				  UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
										  PK_ID_AREA IS NULL AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0

				  INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_RESP_SHOP,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,
				  CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RESP_SHOP,PK_ID_REASON,INSPECTION_DEPT,PK_ID_DIVISION)
				  VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@SHOP_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,
				  @CREATED_BY,GETDATE(),@ENTRY_COUNT,0,@SL_NO,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_REASON,@USER_DEPT,@PK_ID_DIVISION)

			END
			SELECT @@IDENTITY PK_ID_DEFECT";

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            for (int i = 0; i < ip.remainingCount.Count; i++)
            {
                decimal pkIdProcess = 0;// REMAINING LIST ID
                DataSet oDsResults = new DataSet();
                List<string> pendingDefectQuery = new List<string>();
                var prsId = ip.remainingCount[i];
                string processCode = null;
                if (prsId != 0)
                {
                    processCode = tmpProcess.SingleOrDefault(x => x.PK_ID == prsId).PROCESS_CODE;
                    pkIdProcess = tmpProcess.SingleOrDefault(x => x.PK_ID == prsId).PK_ID;

                    List<string> sParams = new List<string>();
                    sParams.Add(ip.lineID.ToString());
                    sParams.Add(ip.vehicleID.ToString());
                    sParams.Add(ip.userID);
                    sParams.Add(pkIdProcess.ToString());
                    sParams.Add(processCode);
                    sParams.Add(1.ToString());
                    sParams.Add(ip.DivisionId.ToString());

                    string pendingProcessSqlQuery = string.Format(SqlQuery, sParams.ToArray());
                    pendingDefectQuery.Add(pendingProcessSqlQuery);

                    rc = dbc.ExecuteSql(ref errorMessage, pendingDefectQuery, ref oDsResults);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (rc >= 0)
                    {
                        if (oDsResults != null && oDsResults.Tables != null)
                        {
                            for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                            {
                                if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                                {
                                    pk_id = 0;
                                    int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                                    insertedPkIds.Add(pk_id);
                                }
                            }
                        }
                    }
                }

            }

            if (insertedPkIds.Count > 0)
            {
                string InsertedIds = string.Join(",", insertedPkIds);

                string SlNoUpdationQuery = @"WITH CTE AS(
						SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0}
						)
						UPDATE VDH SET SL_NO = CTE.SLNO FROM CTE
						JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.DEFECT_NO is not null and VDH.PK_ID IN({1})";

                List<string> sParamValues = new List<string>();
                sParamValues.Add(ip.vehicleID.ToString());
                sParamValues.Add(InsertedIds);
                SlNoUpdationQuery = string.Format(SlNoUpdationQuery, sParamValues.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SlNoUpdationQuery);
                if (rc < 0)
                {
                    log.Error("Error: SlNo Updation " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
            }

            return rc;
        }

        public void GetPendingInspDetails(ref PutBCPNewIP ip, ref PutBCPNewOP op)
        {
            Initialize(ip);
            VW_R_VEHICLE tmpVehicle = new VW_R_VEHICLE();
            whereCondition = "WHERE PK_ID = " + ip.vehicleID + " ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
            }
            if (tmpVehicle.MODEL_CD.Contains("-"))
            {
                tmpVehicle.MODEL_CD = tmpVehicle.MODEL_CD.Replace("-", "");
            }

            string KatCode = tmpVehicle.MODEL_CD;
            string SuffixCode = tmpVehicle.SUFFIX_CD;

            TB_M_KATASHIKI_MASTER tmpKat = new TB_M_KATASHIKI_MASTER();
            whereCondition = "WHERE KATASHIKI_CD = '" + KatCode + "' ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKat);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
            }
            decimal Katid = tmpKat.PK_ID;

            TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
            whereCondition = "WHERE PK_ID_KATASHIKI = " + Katid + " AND VEHICLE_SUFFIX_CODE =  '" + SuffixCode + "' ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
            }

            decimal ModelId = tmpSuffix.PK_ID_MODEL;

            TB_M_LINE_SFX_MAP tmpLineSfxMap = new TB_M_LINE_SFX_MAP();
            /* whereCondition = " where PK_ID_LINE = 17";*/
            whereCondition = $" WHERE PK_ID_LINE = {_ppoInspectionValue} AND PK_ID_MODEL = " + ModelId + " ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
            }
            List<string> Suffixes = tmpLineSfxMap.SUFFIX_STR.Split(',').ToList();



            int slNo = 0;

            List<pendingInspData> pendingInspDataList = new List<pendingInspData>();
            foreach (var item in ip.processID)
            {
                DataTable tmpPendingInspection = new DataTable();
                string SqlQueryForPendingInsp = @"IF OBJECT_ID('tempdb..#TMP_R_VEH_DEFECT_H') IS NOT NULL DROP TABLE #TMP_R_VEH_DEFECT_H;
                                                    IF OBJECT_ID('tempdb..#TMP_R_VEHICLE') IS NOT NULL DROP TABLE #TMP_R_VEHICLE;
                                                    IF OBJECT_ID('tempdb..#TMP_R_VEH_PR_SCAN_HIST') IS NOT NULL DROP TABLE #TMP_R_VEH_PR_SCAN_HIST;
                                                    IF OBJECT_ID('tempdb..#TMP_R_VEH_DEFECT_D') IS NOT NULL DROP TABLE #TMP_R_VEH_DEFECT_D;
                                                    SELECT *
                                                    INTO #TMP_R_VEH_DEFECT_H
                                                    FROM VW_R_VEH_DEFECT_H VDH
                                                    WHERE VDH.PK_ID_VEHICLE = " + ip.vehicleID + " AND VDH.PK_ID_PROCESS = " + item + @"AND VDH.DECLARATION_TYPE IN (5,6);
                                                    SELECT *
                                                    INTO #TMP_R_VEHICLE
                                                    FROM VW_R_VEHICLE
                                                    WHERE PK_ID IN (SELECT DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H);
                                                    SELECT *
                                                    INTO #TMP_R_VEH_PR_SCAN_HIST
                                                    FROM VW_R_VEH_PR_SCAN_HIST
                                                    WHERE PK_ID_VEHICLE IN (SELECT PK_ID FROM #TMP_R_VEHICLE);
                                                    SELECT *
                                                    INTO #TMP_R_VEH_DEFECT_D
                                                    FROM VW_R_VEH_DEFECT_D
                                                    WHERE PK_ID_VEH_DEFECT IN (SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H);
                                                    SELECT VEH.VIN, VEH.BODY_NO, VEH.SUFFIX_CD, VEH.MANUAL_CD, VEH.COLOR_CD, BM.BRAND_NAME, VDH.CREATED_BY, VDH.CREATED_DATE,
                                                    VDH.INSPECTION_DEPT, LM.LINE_NAME, PM.PROCESS_NAME, VDH.VEHICLE_AREA, VDH.INSPECTION_CHECK_ITEM,
                                                    RM.REASON, VDH.DEFECT_RESP_SHOP, DEFECT_DETAILS.CREATED_BY AS RE_CREATED_BY, DEFECT_DETAILS.CREATED_DATE AS RE_CREATED_DATE,
                                                    DEFECT_DETAILS.ACTUAL_VALUE, DEFECT_DETAILS.REINSPECTION_DECISION, LM1.LINE_NAME AS RE_LINE_NAME, VDH.DECLARATION_TYPE,
                                                    RILM.RE_INSPECTION_LOC_NAME, VDH.IS_REOCCURED, VDH.PK_ID_SPEC_CHECK_ITEM_MAP,
                                                    FINAL_LINE_SCAN_DTLS.SCANNED_DATE AS FINAL_LINE_DATE, FINAL_LINE_SCAN_DTLS.PK_ID_LINE AS FINAL_LINE_PK_ID_LINE,
                                                    NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AS NEXT_LINE_DATE, NEXT_SCAN_AFTER_FINAL.PK_ID_LINE AS NEXT_LINE_PK_ID_LINE,
                                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK.SCANNED_DATE AS NEXT_LINE_DATE_FOR_DOK, NEXT_SCAN_AFTER_FINAL_FOR_DOK.PK_ID_LINE AS NEXT_LINE_PK_ID_LINE_FOR_DOK,
                                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK.SCANNED_DATE AS KAKU_LINE_DATE_FOR_DOK, NEXT_SCAN_AFTER_KAKU_FOR_DOK.PK_ID_LINE AS KAKU_LINE_PK_ID_LINE_FOR_DOK,
                                                    VEH.KAKU_STATUS, VEH.UPDATE_ON,
                                                    FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AS FINAL_LINE_DATE_EXP, FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE AS FINAL_LINE_PK_ID_LINE_EXP,
                                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AS NEXT_LINE_DATE_FOR_DOK_EXP, NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.PK_ID_LINE AS NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.SCANNED_DATE AS KAKU_LINE_DATE_FOR_DOK_EXP, NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.PK_ID_LINE AS KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                                    VEH.EXPORT_STATUS, VEH.EXPORT_UPDATE, OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE AS OFF_SCANNED_DATE
                                                    FROM #TMP_R_VEH_DEFECT_H VDH
                                                    LEFT JOIN #TMP_R_VEHICLE VEH ON VEH.PK_ID = VDH.PK_ID_VEHICLE
                                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                                    LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.PK_ID = SM.PK_ID_KATASHIKI
                                                    LEFT JOIN TB_M_BRAND_NAME BM ON BM.PK_ID = SM.PK_ID_BRAND_NAME
                                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                                    LEFT JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SCM.PK_ID = VDH.PK_ID_CHECKITEM 
                                                    LEFT JOIN TB_M_RE_INSPECTION_LOC_MASTER RILM ON RILM.PK_ID = SCM.PK_ID_RE_INSPECTION_LOCATION
                                                    LEFT JOIN TB_M_REASON_MASTER RM ON RM.PK_ID = VDH.PK_ID_REASON
                                                    OUTER APPLY (
                                                        SELECT TOP 1 PK_ID_VEH_DEFECT, CREATED_BY, CREATED_DATE, PK_ID_LINE, REINSPECTION_DECISION, PK_ID_RESP_SHOP,
                                                               REPAIRED_BY, ACTUAL_VALUE
                                                        FROM #TMP_R_VEH_DEFECT_D
                                                        WHERE PK_ID_VEH_DEFECT = VDH.PK_ID
                                                        ORDER BY CREATED_DATE DESC
                                                    ) DEFECT_DETAILS
                                                    LEFT JOIN TB_M_LINE_MASTER LM1 ON LM1.PK_ID = DEFECT_DETAILS.PK_ID_LINE
                                                    /*OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13
                                                        ORDER BY PK_ID ASC
                                                    ) FINAL_LINE_SCAN_DTLS
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 17
                                                        ORDER BY PK_ID ASC
                                                    ) FINAL_LINE_SCAN_DTLS_EXP
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE
                                                        FROM TB_R0_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                                    ) OFFLINE_LINE_SCAN_DTLS
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP*/

                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = "+_finalInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) FINAL_LINE_SCAN_DTLS
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = "+_ppoInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) FINAL_LINE_SCAN_DTLS_EXP
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <>  "+_finalInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <>  "+_finalInspectionValue+@" AND PK_ID_LINE <>  "+_csInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> "+_ppoInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE
                                                        FROM TB_R0_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                                    ) OFFLINE_LINE_SCAN_DTLS
                                                    OUTER APPLY (
                                                        SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                                        FROM #TMP_R_VEH_PR_SCAN_HIST
                                                        WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@"
                                                        ORDER BY PK_ID ASC
                                                    ) NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP";

                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForPendingInsp, ref tmpPendingInspection);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    //return rc;
                }
                if (tmpPendingInspection.Rows != null && tmpPendingInspection.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpPendingInspection.Rows)
                    {
                        string declarationType = string.Empty;
                        pendingInspData tmp = new pendingInspData();
                        bool isExpVeh = false;
                        slNo += 1;
                        tmp.SL_NO = slNo.ToString();
                        tmp.VIN = row["VIN"].ToString();
                        tmp.BODY_NO = row["BODY_NO"].ToString();
                        tmp.VEH_SUFFIX = row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString();
                        tmp.VEH_COLOR = row["COLOR_CD"].ToString();
                        tmp.VEH_BRAND = row["BRAND_NAME"].ToString();
                        tmp.PENDING_DECLARATION_USER_ID = row["CREATED_BY"].ToString();
                        if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                        {
                            tmp.PENDING_DECLARATION_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                        }

                        tmp.PENDING_DECLARATION_SHIFT = "";
                        tmp.INSPECTION_PENDING_DEPT = row["INSPECTION_DEPT"].ToString();
                        tmp.INSPECTION_PENDING_LINE = row["LINE_NAME"].ToString();

                        tmp.INSPECTION_PENDING_PROCESS = row["PROCESS_NAME"].ToString();

                        tmp.VEHICLE_AREA = row["VEHICLE_AREA"].ToString();
                        tmp.VEH_CHECK_ITEM_OR_SPEC_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                        tmp.INSPECTION_PENDING_REASON = row["REASON"].ToString();
                        tmp.INSPECTION_PENDING_RESP = row["DEFECT_RESP_SHOP"].ToString();

                        tmp.RE_INSPECTED_USER_ID = row["RE_CREATED_BY"].ToString();
                        if (!string.IsNullOrEmpty(row["RE_CREATED_DATE"].ToString()))
                        {
                            tmp.RE_INSPECTED_TIME = Convert.ToDateTime(row["RE_CREATED_DATE"]);
                        }

                        tmp.RE_INSPECTED_SHIFT = "";
                        tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                        tmp.RE_INSPECTION_STATUS = row["REINSPECTION_DECISION"].ToString();
                        tmp.RE_INSPECTED_LINE = row["RE_LINE_NAME"].ToString();
                        tmp.IS_REOCCURED = row["IS_REOCCURED"].ToString();
                        tmp.PK_ID_SPEC_CHECK_ITEM_MAP = row["PK_ID_SPEC_CHECK_ITEM_MAP"].ToString();

                        tmp.DECLARATION_TYPE = row["DECLARATION_TYPE"].ToString();
                        if (tmp.DECLARATION_TYPE == "5")
                        {
                            tmp.INSPECTION_PENDING_CHECK_TYPE = "Area Inspection";
                        }
                        if (tmp.DECLARATION_TYPE == "6")
                        {
                            tmp.INSPECTION_PENDING_CHECK_TYPE = "Spec Inspection";
                            tmp.STANDARD_RE_INSPECTION_LOC = row["RE_INSPECTION_LOC_NAME"].ToString();
                        }
                        if (string.IsNullOrEmpty(tmp.RE_INSPECTION_STATUS) && tmp.RE_INSPECTED_TIME != default(DateTime))
                        {
                            tmp.RE_INSPECTION_STATUS = "Pending Inspection";
                        }
                        if (!string.IsNullOrEmpty(row["UPDATE_ON"].ToString()))
                        {
                            tmp.VEH_UPDATE_ON = Convert.ToDateTime(row["UPDATE_ON"].ToString());
                        }
                        tmp.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();


                        DateTime? resultDate = null;
                        DateTime? nextScanDateForDok = null;
                        string nextScanLine = string.Empty;
                        DateTime? kakuScanDateForDok = null;
                        string nextScanLineForDok = null;
                        DateTime? offlineScannedDate = null;

                        if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE"].ToString()))
                        {
                            resultDate = Convert.ToDateTime(row["FINAL_LINE_DATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK"].ToString()))
                        {
                            nextScanDateForDok = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK"]);
                        }
                        nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK"].ToString()))
                        {
                            kakuScanDateForDok = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString()))
                        {
                            nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                        }

                        if ((resultDate != null && tmp.RE_INSPECTED_TIME != default(DateTime)) && (tmp.RE_INSPECTED_TIME > resultDate))
                        {
                            tmp.RE_INSP_AFTER_FINAL_LINE = "YES";
                        }
                        else
                        {
                            tmp.RE_INSP_AFTER_FINAL_LINE = "NO";
                        }

                        tmp.PLANT_DOK_STATUS = "Not DOK";

                        DateTime? ExportUpdate = null;

                        if (!string.IsNullOrEmpty(row["EXPORT_UPDATE"].ToString()))
                        {
                            ExportUpdate = Convert.ToDateTime(row["EXPORT_UPDATE"]);
                        }
                        if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                        {
                            offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                        }

                        var ExportStatus = row["EXPORT_STATUS"].ToString() == "False" ? false : true;
                        if (offlineScannedDate != null)
                        {
                            tmp.PLANT_DOK_STATUS = "Not DOK";
                        }
                        else
                        {
                            if (resultDate != null)
                            {
                                if (nextScanDateForDok != null)
                                {
                                    if (nextScanLineForDok == _kakuInspectionValue.ToString() || nextScanLineForDok == _ppoInspectionValue.ToString())
                                    {
                                        bool? isKakuDone = false;

                                        if (kakuScanDateForDok == null)
                                        {
                                            isKakuDone = ExportStatus == true ? true : tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                        else
                                        {
                                            if (ExportUpdate != null)
                                            {
                                                isKakuDone = kakuScanDateForDok > ExportUpdate && ExportStatus == true ? true : false;
                                            }
                                            else if (tmp.VEH_UPDATE_ON != null)
                                            {
                                                isKakuDone = kakuScanDateForDok > tmp.VEH_UPDATE_ON && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                            }
                                        }

                                        if (isKakuDone == true)
                                        {
                                            tmp.PLANT_DOK_STATUS = "DOK";
                                        }
                                    }
                                }
                            }
                        }

                        DateTime? resultDateExp = null;
                        DateTime? nextScanDateForDokExp = null;
                        string nextScanLineForDokExp = null;
                        //string kakuScanLineForDokExp = null;
                        DateTime? kakuScanDateForDokExp = null;

                        if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                        {
                            resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK_EXP"].ToString()))
                        {
                            nextScanDateForDokExp = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK_EXP"]);
                        }
                        if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString()))
                        {
                            nextScanLineForDokExp = row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString();
                        }
                        if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK_EXP"].ToString()))
                        {
                            kakuScanDateForDokExp = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK_EXP"]);
                        }

                        isExpVeh = Suffixes.Any(x => x == tmp.VEH_SUFFIX);

                        if (isExpVeh == true)
                        {
                            if (ip.PlantCode == "PLANT 2")
                            {
                                tmp.EXPORT_DOK_STATUS = "Not DOK";
                            }
                            else
                            {
                                tmp.PPO_DOK_STATUS = "Not DOK";
                            }
                        }

                        if (resultDateExp != null)
                        {
                            if (nextScanDateForDokExp != null)
                            {
                                if (nextScanLineForDokExp == _kakuInspectionValue.ToString())
                                {
                                    bool? isKakuDone = false;

                                    if (kakuScanDateForDokExp == null)
                                    {
                                        isKakuDone = tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (tmp.VEH_UPDATE_ON != null)
                                        {
                                            isKakuDone = kakuScanDateForDokExp > tmp.VEH_UPDATE_ON
                                        && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                    }

                                    if (isKakuDone == true)
                                    {
                                        if (ip.PlantCode == "PLANT 2")
                                        {
                                            tmp.EXPORT_DOK_STATUS = "Not DOK";
                                        }
                                        else
                                        {
                                            tmp.PPO_DOK_STATUS = "Not DOK";
                                        }
                                    }
                                }
                            }
                        }

                        if (isExpVeh == true && offlineScannedDate != null)
                        {
                            if (ip.PlantCode == "PLANT 2")
                            {
                                tmp.EXPORT_DOK_STATUS = "Not DOK";
                            }
                            else
                            {
                                tmp.PPO_DOK_STATUS = "Not DOK";
                            }
                        }

                        pendingInspDataList.Add(tmp);

                    }

                }
                //}

                DataTable tmpShiftTimingMaster = new DataTable();
                string SqlQueryForShiftTimingMaster = @"select * from TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = YEAR(GETDATE())";
                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTimingMaster, ref tmpShiftTimingMaster);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    //return rc;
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
                    //return rc;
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

                var pendingDeclarationShiftName = string.Empty;
                var reInspectedShiftName = string.Empty;
                for (int i = 0; i < pendingInspDataList.Count; i++)
                {
                    pendingInspData tmp = new pendingInspData();

                    if (pendingInspDataList[i].IS_REOCCURED == "True")
                    {
                        if (pendingInspDataList[i].DECLARATION_TYPE == "5")
                        {
                            if (!string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                            {
                                tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                      && x.VEHICLE_AREA == pendingInspDataList[i].VEHICLE_AREA && x.IS_REOCCURED == "False");
                                if (tmp != null)
                                {
                                    pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                                }
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                                {
                                    if (!string.IsNullOrEmpty(pendingInspDataList[i].INSPECTION_PENDING_PROCESS))
                                    {
                                        tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                              && x.INSPECTION_PENDING_PROCESS == pendingInspDataList[i].INSPECTION_PENDING_PROCESS && x.IS_REOCCURED == "False");
                                        if (tmp != null)
                                        {
                                            pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                                        }
                                    }
                                }
                            }
                        }

                        if (pendingInspDataList[i].DECLARATION_TYPE == "6")
                        {
                            tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                  && x.PK_ID_SPEC_CHECK_ITEM_MAP == pendingInspDataList[i].PK_ID_SPEC_CHECK_ITEM_MAP && x.IS_REOCCURED == "False");
                            if (tmp != null)
                            {
                                pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                            }
                        }
                    }



                    if (pendingInspDataList[i].PENDING_DECLARATION_TIME != default(DateTime))
                    {
                        TimeSpan pendingDeclarationTime = Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME).TimeOfDay;


                        List<shiftTiming> shiftTiming = new List<shiftTiming>();
                        shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < pendingDeclarationTime && x.TO_TIME > pendingDeclarationTime).ToList();

                        if (shiftTiming.Count > 0)
                        {
                            pendingDeclarationShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                                && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                                && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                            pendingInspDataList[i].PENDING_DECLARATION_SHIFT = pendingDeclarationShiftName;
                        }

                    }

                    if (pendingInspDataList[i].RE_INSPECTED_TIME != default(DateTime))
                    {
                        TimeSpan reInspectedTime = Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME).TimeOfDay;


                        List<shiftTiming> shiftTiming = new List<shiftTiming>();
                        shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                        if (shiftTiming.Count > 0)
                        {
                            reInspectedShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                                && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                                && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                            pendingInspDataList[i].RE_INSPECTED_SHIFT = reInspectedShiftName;
                        }

                    }
                }
                ip.pendingInspData = pendingInspDataList;
                //return rc;
            }
        }

        public int PutBCPMultipleLineNew(ref PutBCPMultipleLineNewIP ip, ref PutBCPNewOP op)
        {
            string processIds = string.Empty;
            foreach (var bodyData in ip.bcpBodyData)
            {
                for (var i = 0; i < bodyData.processID.Count; i++)
                {
                    if (string.IsNullOrEmpty(processIds))
                    {
                        processIds = bodyData.processID[i].ToString();
                    }
                    else
                    {
                        processIds = processIds + "," + bodyData.processID[i].ToString();
                    }
                }

            }

            List<processDetails> processValues = new List<processDetails>();
            DataTable processDetailsTable = new DataTable();
            string sqlQueryforProcess = @"select VDH.PK_ID, VDH.PK_ID_PROCESS, VDH.IS_CLOSED, VDD.REINSPECTION_DECISION from TB_R_VEH_DEFECT_H VDH
            left join TB_R_VEH_DEFECT_D VDD on VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
            WHERE VDH.IS_CLOSED = 1 and VDH.PK_ID_VEHICLE = " + ip.vehicleID + " and VDH.PK_ID_PROCESS in (" + processIds + ") AND DEFECT_NO IS NULL AND DECLARATION_TYPE NOT IN (8,11)";

            rc = dbc.ExecuteSql(ref errorMessage, sqlQueryforProcess, ref processDetailsTable);

            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (processDetailsTable.Rows != null && processDetailsTable.Rows.Count > 0)
            {
                foreach (DataRow row in processDetailsTable.Rows)
                {
                    processDetails tmp = new processDetails();
                    tmp.PK_ID = Convert.ToInt32(row["PK_ID"]);
                    tmp.PK_ID_PROCESS = Convert.ToInt32(row["PK_ID_PROCESS"]);
                    tmp.IS_CLOSED = Convert.ToInt32(row["IS_CLOSED"]);
                    tmp.REINSPECTION_DECISION = row["REINSPECTION_DECISION"].ToString();
                    processValues.Add(tmp);
                }
            }
            var deletingProcessIds = processValues.Select(x => x.PK_ID_PROCESS).ToList();
            //deleting processids is from Backend DB
            string[] stringArray = processIds.Split(',');
            //string converting to arry form
            decimal[] intArray = new decimal[stringArray.Length];
            for(int i = 0; i < stringArray.Length; i++)
            {
                intArray[i] = decimal.Parse(stringArray[i]);
            }

            List<decimal> filteredList = new List<decimal>();
            for(int i = 0; i < intArray.Length; i++)
            {
                if
                (!deletingProcessIds.Contains(intArray[i])) { filteredList.Add(intArray[i]); }
                // deleting proceess id list contains already completed processids (intArray is what ever we are getting in frontend)
            }

            decimal[] filteredArray = filteredList.ToArray();
            ip.FilteredprocessID = filteredArray.ToList();
            if (filteredArray.Length > 1)
            {

                //Table BCP code
                //BCP validation
                List<TB_M_APP_SETTINGS> bcpCode = new List<TB_M_APP_SETTINGS>();
                whereCondition = " WHERE BCP_CODE = '" + ip.BCP_CODE + "' AND PK_ID_DIVISION = " + ip.DivisionId;

                rc = dbc.Select(ref errorMessage, whereCondition, ref bcpCode);

                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var ipbcpcodeList = ip.BCP_CODE;
                var bcpEmail = "";
                if (bcpCode.Count > 0)
                {
                    bcpEmail = bcpCode[0].EMAIL;
                }

                bcpCode = bcpCode.Where(x => ipbcpcodeList.Contains(x.BCP_CODE)).ToList();

                if (bcpCode.Count == 0)
                {
                    rc = -3;
                }

                if (rc < 0)
                {
                    errorMessage = "ByPass Code is Incorrect";
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string allLineIds = string.Empty;

                for (var i = 0; i < ip.bcpBodyData.Count; i++)
                {
                    if (string.IsNullOrEmpty(allLineIds))
                    {
                        allLineIds = ip.bcpBodyData[i].lineID.ToString();
                    }
                    else
                    {
                        allLineIds = allLineIds + "," + ip.bcpBodyData[i].lineID.ToString();
                    }
                }


                List<TB_R_VEH_PR_SCAN_HIST> lineEndScanList = new List<TB_R_VEH_PR_SCAN_HIST>();
                if(ip.DivisionId == ip.QIdivisionId)
                {
                    whereCondition = "WHERE PK_ID_PROCESS = 0 and PK_ID_LINE in (" + allLineIds + ") and PK_ID_VEHICLE = " + ip.vehicleID;
                }
                else
                {
                    whereCondition = "WHERE SCAN_TYPE='LINE END' AND PK_ID_PROCESS = 0 and PK_ID_LINE in (" + allLineIds + ") and PK_ID_VEHICLE = " + ip.vehicleID;
                }
                rc = dbc.Select(ref errorMessage, whereCondition, ref lineEndScanList);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                //                    
                var countLineEndScan = lineEndScanList.Select(x => x.PK_ID_LINE).Distinct().ToList();

                //var remainingLineIds = allLineIds.Where(id => !countLineEndScan.Contains(decimal.Parse(PK_ID_LINE))).ToList();
                //allLineIds = string.Join(",", remainingLineIds);
                var inputLineIds = ip.bcpBodyData.Select(x => x.lineID).Distinct().Select(id => Convert.ToDecimal(id)).ToList();
                var remainingLineIDs = inputLineIds.Except(countLineEndScan).ToList();
                var totalLineCount = allLineIds.ToList();

                if (remainingLineIDs.Count > 0)
                {
                    List<TB_R_VEH_PR_SCAN_HIST> saveLineScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
                    foreach (var items in remainingLineIDs)
                    {
                        TB_R_VEH_PR_SCAN_HIST tmpLineScan = new TB_R_VEH_PR_SCAN_HIST();
                        tmpLineScan.VEHICLE_ENTRY = 1;
                        tmpLineScan.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                        tmpLineScan.PK_ID_PROCESS = 0;
                        tmpLineScan.LINE_CODE = ip.bcpBodyData.Where(x => Convert.ToDecimal(x.lineID) == items).Select(x => x.lineCode).FirstOrDefault();
                        tmpLineScan.PK_ID_LINE = Convert.ToDecimal(items);
                        tmpLineScan.ACTION_INITIATED = 1;
                        tmpLineScan.SCANNED_DATE = DateTime.Now;
                        tmpLineScan.SCANNED_BY = ip.userID;
                        tmpLineScan.PK_ID_DIVISION = ip.DivisionId;
                        tmpLineScan.SCAN_TYPE = "LINE END";
                        saveLineScanHistory.Add(tmpLineScan);
                    }

                    rc = dbc.Save(ref errorMessage, ref saveLineScanHistory);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }

                foreach (var bodyData in ip.bcpBodyData)
                {

                    TB_R_VEH_ENTRY_COUNT vehicleEntry = new TB_R_VEH_ENTRY_COUNT();
                    whereCondition = " WHERE PK_ID_LINE = " + bodyData.lineID + " AND PK_ID_VEHICLE = " + ip.vehicleID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref vehicleEntry);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    ///Updating/Inserting a record in TB_R_VEH_ENTRY_COUNT
                    if (vehicleEntry.PK_ID == 0)
                    {
                        vehicleEntry.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                        vehicleEntry.PK_ID_LINE = Convert.ToDecimal(bodyData.lineID);
                        vehicleEntry.ENTRY_COUNT = 1;
                        vehicleEntry.IS_RE_ENTRY_CONFIRMED = 0;
                        rc = dbc.Save(ref errorMessage, ref vehicleEntry);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    else
                    {
                        if (vehicleEntry.ENTRY_COUNT == 0)
                        {
                            vehicleEntry.ENTRY_COUNT = 1;
                            vehicleEntry.IS_RE_ENTRY_CONFIRMED = 0;
                            rc = dbc.Save(ref errorMessage, ref vehicleEntry);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                    }

                    List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                    whereCondition = "WHERE DECLARATION_TYPE IN (5,6) AND IS_CLOSED = 0 AND IS_REOCCURED = 0 AND PK_ID_VEHICLE = " + ip.vehicleID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    var ipProcessList = bodyData.processID;

                    tmpDefects = tmpDefects.Where(x => ipProcessList.Contains(x.PK_ID_PROCESS)).ToList();

                    /// BASED ON THE tmpDefects update THE RECORDS TO H TABLE AS IS_CLOSED = 1 AND UPDATE DATE AND UPDATED BY
                    /// BASED ON THE tmpDefects ADD THE RECORDS TO D TABLE AS RE-INSPECTION (BYPASS)

                    List<TB_R_VEH_PR_SCAN_HIST> scanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
                    whereCondition = " WHERE PK_ID_LINE = " + bodyData.lineID + " AND PK_ID_VEHICLE = " + ip.vehicleID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref scanHistory);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    var presentList = scanHistory.Where(t => ipProcessList.Contains(t.PK_ID_PROCESS)).ToList();
                    var result = presentList.Select(x => x.PK_ID_PROCESS).ToList();
                    var remainingList = ipProcessList.Where(x => !result.Contains(x)).ToList();
                    ip.remainingCount = remainingList;

                    if (presentList.Count > 0)
                    {
                        List<TB_R_VEH_PR_SCAN_HIST> updScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();

                        foreach (var item in presentList)
                        {
                            if (item.ACTION_INITIATED == 0)
                            {
                                item.ACTION_INITIATED = 1;
                                item.VEHICLE_ENTRY = (decimal)vehicleEntry.ENTRY_COUNT;
                                updScanHistory.Add(item);
                            }
                        }
                        rc = dbc.Save(ref errorMessage, ref updScanHistory);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }

                    if (remainingList.Count > 0)
                    {
                        List<TB_R_VEH_PR_SCAN_HIST> saveScanHistory = new List<TB_R_VEH_PR_SCAN_HIST>();
                        foreach (var item in remainingList)
                        {
                            TB_R_VEH_PR_SCAN_HIST tmpScan = new TB_R_VEH_PR_SCAN_HIST();
                            tmpScan.VEHICLE_ENTRY = (decimal)vehicleEntry.ENTRY_COUNT;
                            tmpScan.PK_ID_VEHICLE = Convert.ToDecimal(ip.vehicleID);
                            tmpScan.PK_ID_PROCESS = item;
                            tmpScan.LINE_CODE = bodyData.lineCode;
                            tmpScan.PK_ID_LINE = Convert.ToDecimal(bodyData.lineID);
                            tmpScan.ACTION_INITIATED = 1;
                            tmpScan.SCANNED_DATE = DateTime.Now;
                            tmpScan.SCANNED_BY = ip.userID;
                            tmpScan.PK_ID_DIVISION = ip.DivisionId;
                            tmpScan.SCAN_TYPE = "WEB";
                            saveScanHistory.Add(tmpScan);
                        }

                        rc = dbc.Save(ref errorMessage, ref saveScanHistory);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        List<decimal> scanIds = saveScanHistory.Select(x => x.PK_ID).ToList();
                        if (scanIds.Count > 0)
                        {
                            var value = UpdateProcessSchedule(scanIds, Convert.ToDecimal(ip.vehicleID));
                            if (value.rc < 0)
                            {
                                op.returnMessage = value.errorMessage;
                                op.returnValue = value.rc;
                                return value.rc;
                            }
                        }
                    }

                    if (tmpDefects.Count > 0)
                    {
                        List<TB_R_VEH_DEFECT_H> tmpDefectH = new List<TB_R_VEH_DEFECT_H>();
                        for (int i = 0; i < tmpDefects.Count; i++)
                        {
                            tmpDefects[i].IS_CLOSED = true;
                            tmpDefects[i].UPDATE_DATE = DateTime.Now;
                            tmpDefects[i].UPDATE_BY = ip.vehDefect_H.UPDATE_BY;
                        }
                        rc = dbc.Save(ref errorMessage, ref tmpDefects);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        List<TB_R_VEH_DEFECT_D> tmpDefectD = new List<TB_R_VEH_DEFECT_D>();
                        for (int i = 0; i < tmpDefects.Count; i++)
                        {
                            TB_R_VEH_DEFECT_D tmp_Defect_D = new TB_R_VEH_DEFECT_D();

                            tmp_Defect_D.PK_ID_VEH_DEFECT = tmpDefects[i].PK_ID;
                            tmp_Defect_D.CREATED_DATE = DateTime.Now;
                            tmp_Defect_D.UPDATE_DATE = DateTime.Now;
                            tmp_Defect_D.REINSPECTION_DECISION = "RE-INSPECTION COMPLETE (BYPASS)";
                            tmp_Defect_D.PK_ID_LINE = Convert.ToDecimal(bodyData.lineID);
                            tmp_Defect_D.CREATED_BY = ip.userID;
                            tmp_Defect_D.UPDATE_BY = ip.userID;
                            tmpDefectD.Add(tmp_Defect_D);
                        }
                        rc = dbc.Save(ref errorMessage, ref tmpDefectD);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                    }

                    
                    rc = PutPendingDefectsMultiple(bodyData.lineID, bodyData.lineCode, bodyData.lineName, bodyData.processID, bodyData.processName, ip.vehicleID, ref ip, ref op);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    List<TB_R_VEH_DEFECT_H> tmp_Veh_Defect = new List<TB_R_VEH_DEFECT_H>();
                    whereCondition = "WHERE DECLARATION_TYPE IN (5,6) AND IS_CLOSED = 0 AND IS_REOCCURED = 0 AND PK_ID_VEHICLE = " + ip.vehicleID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Veh_Defect);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    // remaining data which are in pending
                    tmp_Veh_Defect = tmp_Veh_Defect.Where(x => remainingList.Contains(x.PK_ID_PROCESS)).ToList();

                    if (tmp_Veh_Defect.Count > 0)
                    {
                        for (int i = 0; i < tmp_Veh_Defect.Count; i++)
                        {
                            List<TB_R_VEH_DEFECT_H> tmpDefect_H = new List<TB_R_VEH_DEFECT_H>();
                            tmp_Veh_Defect[i].IS_CLOSED = true;
                            tmp_Veh_Defect[i].UPDATE_DATE = DateTime.Now;
                            tmp_Veh_Defect[i].UPDATE_BY = ip.userID; //userID we need to update, because it showing null
                        }

                        rc = dbc.Save(ref errorMessage, ref tmp_Veh_Defect);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        List<TB_R_VEH_DEFECT_D> tmpDefect_D = new List<TB_R_VEH_DEFECT_D>();
                        for (int i = 0; i < tmp_Veh_Defect.Count; i++)
                        {
                            TB_R_VEH_DEFECT_D temp_Table_Defect_D = new TB_R_VEH_DEFECT_D();
                            temp_Table_Defect_D.PK_ID_VEH_DEFECT = tmp_Veh_Defect[i].PK_ID;
                            temp_Table_Defect_D.CREATED_DATE = DateTime.Now;
                            temp_Table_Defect_D.UPDATE_DATE = DateTime.Now;
                            temp_Table_Defect_D.REINSPECTION_DECISION = "RE-INSPECTION COMPLETE (BYPASS)";
                            temp_Table_Defect_D.PK_ID_LINE = Convert.ToDecimal(bodyData.lineID);
                            temp_Table_Defect_D.CREATED_BY = ip.userID;
                            temp_Table_Defect_D.UPDATE_BY = ip.userID;
                            tmpDefect_D.Add(temp_Table_Defect_D);
                        }
                        rc = dbc.Save(ref errorMessage, ref tmpDefect_D);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                    }
                    /// added remainingList update THE RECORDS TO H TABLE AS IS_CLOSED = 1 AND UPDATE DATE AND UPDATED BY
                    /// added remainingList ADD THE RECORDS TO D TABLE AS RE-INSPECTION (BYPASS)
                    //if (tmp_Veh_Defect.Count == 0 && tmpDefects.Count == 0)
                    //{
                    //    rc = -2;
                    //    errorMessage = "Selected Process Inspection is Already Completed";
                    //    log.Error("Error: " + errorMessage);
                    //    op.returnMessage = errorMessage;
                    //    op.returnValue = rc;
                    //    return rc;
                    //}
                    TB_R_VEHICLE vehiletbl = new TB_R_VEHICLE();
                    whereCondition = "WHERE  PK_ID = " + ip.vehicleID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref vehiletbl);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    ip.VinNo = vehiletbl.VIN;
                    ip.BodyNo = vehiletbl.BODY_NO;

                    List<TB_M_PROCESS_MASTER> processTbl = new List<TB_M_PROCESS_MASTER>();
                    whereCondition = " WHERE PK_ID > 0 ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref processTbl);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    foreach (var item in bodyData.processID)
                    {
                        List<pendingInspData> pendingInspDataList = new List<pendingInspData>();
                        var pDetails = processTbl.Where(x => x.PK_ID == item).ToList();
                        int index = bodyData.processID.IndexOf(item);
                        if (index != -1)
                        {
                            // Ensure ip.processName has enough capacity
                            while (bodyData.processName.Count <= index)
                            {
                                bodyData.processName.Add(null); // Or whatever default value you want
                            }

                            bodyData.processName[index] = pDetails.Count > 0 ? pDetails[0].PROCESS_NAME : ""; // Make sure to handle the case when pDetails is empty
                        }
                        // ip.processName[index] = pDetails[0].PROCESS_NAME;
                    }

                    TB_M_LINE_MASTER lineTbl = new TB_M_LINE_MASTER();
                    whereCondition = "WHERE  PK_ID = " + bodyData.lineID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref lineTbl);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    bodyData.lineName = lineTbl.LINE_NAME;

                    TB_R_VEH_DEFECT_H defecthTbl = new TB_R_VEH_DEFECT_H();
                    whereCondition = "WHERE  PK_ID = " + ip.vehicleID;

                }
                GetPendingInspDetailsMultiple(ref ip, ref op);
                if (ip.pendingInspData.Count == 0)
                {
                    rc = -4;
                    errorMessage = "Selected Process Inspection is Already Completed";
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                SendEmailAllforLine(ref ip, bcpEmail);
            }
            else
            {
                bool isBypass = false;
                bool isCompleted = false;

                foreach (var processValue in processValues)
                {
                    if (processValue.REINSPECTION_DECISION == "RE-INSPECTION COMPLETE (BYPASS)")
                    {
                        isBypass = true;
                    }
                    if (processValue.REINSPECTION_DECISION == "RE-INSPECTION COMPLETE" || processValue.REINSPECTION_DECISION=="RE-INSPECTION COMPLETE (1)")
                    {
                        isCompleted = true;
                    }
                }

                if (isBypass && isCompleted)
                {
                    errorMessage = "Selected Process Inspection is Already Completed";
                }
                else if (isBypass && !isCompleted)
                {
                    errorMessage = "Selected Process is Already ByPassed";
                }
                else if (isCompleted && !isBypass)
                {
                    errorMessage = "Selected Process Inspection is Already Completed";
                }

                rc = -2;
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            return rc;
        }

        public int PutPendingDefectsMultiple(string lineID, string lineCode, string lineName, List<decimal> processID, List<string> processName, string vehicleID, ref PutBCPMultipleLineNewIP ip, ref PutBCPNewOP op)
        {
            List<int> insertedPkIds = new List<int>();
            int pk_id = 0;

            string SqlQuery = @"
			DECLARE @LineId NUMERIC(18,0)
			DECLARE @PK_ID_PROCESS NUMERIC(18,0)
			DECLARE @PROCESS_CODE VARCHAR(100)
			DECLARE @DECLARATION_TYPE NUMERIC(18,0)
			DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
			DECLARE @DEFECT_SOURCE NUMERIC(18,0)
			DECLARE @IS_CLOSED NUMERIC(18,0)
			DECLARE @PK_ID_REASON NUMERIC(18,0)
			DECLARE @DEFECT_RESP_SHOP VARCHAR(100)
			DECLARE @DEFECT_DESCRIPTION VARCHAR(100)
			DECLARE @SHOP_NAME VARCHAR(100)
			DECLARE @CREATED_BY VARCHAR(100)
			DECLARE @ENTRY_COUNT NUMERIC(18,0)
			DECLARE @SL_NO NUMERIC(18,0)
			DECLARE @PK_ID_DEFECT_RESP_SHOP NUMERIC(18,0)
			DECLARE @USER_DEPT VARCHAR(100)
            DECLARE @PK_ID_DIVISION NUMERIC(18,0)

			set @LineId = {0}
			SET @PK_ID_VEHICLE = {1}
			SET @CREATED_BY ='{2}'
			SET @PK_ID_PROCESS = {3}
			SET @PROCESS_CODE = '{4}'   
			SET @ENTRY_COUNT = {5}  
            SET @PK_ID_DIVISION={6}
			
			 /*SET @DECLARATION_TYPE = 5*/
            IF EXISTS(SELECT 1 FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE PK_ID_PROCESS=@PK_ID_PROCESS)
            BEGIN
                 SET @DECLARATION_TYPE = 5
            END
            ELSE
            BEGIN
                 SET @DECLARATION_TYPE = 6
            END          
			SET @DEFECT_SOURCE = 2
			SET @IS_CLOSED = 0

			SELECT @USER_DEPT = UDM.USER_DEPARTMENT_NAME FROM TB_M_PROCESS_MASTER PM 
			JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
			JOIN TB_M_USER_DEPT_MASTER UDM ON UDM.PK_ID = LM.PK_ID_DEPT WHERE PM.PK_ID = @PK_ID_PROCESS

			SELECT @PK_ID_REASON = RM.PK_ID,@DEFECT_DESCRIPTION = RM.REASON,@PK_ID_DEFECT_RESP_SHOP = DRM.PK_ID,@SHOP_NAME = DRM.DEFECT_RESP_SHOP_NAME FROM TB_M_REASON_MASTER RM WITH (NOLOCK)
			LEFT JOIN TB_M_DEFECT_RESP_MASTER DRM WITH (NOLOCK) ON DRM.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY WHERE RM.IS_ACTIVE = 1 AND RM.REASON = 'INSPECTION MISS'

			SELECT @SL_NO = ISNULL(MAX(SL_NO),0) + 1 FROM TB_R_VEH_DEFECT_H WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
			
			IF NOT EXISTS(SELECT 1 FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND ISNULL(PK_ID_AREA,0) = 0 AND 
			DECLARATION_TYPE = @DECLARATION_TYPE)
			BEGIN
				  UPDATE TB_R_VEH_DEFECT_H SET IS_REOCCURED = 1,IS_CLOSED = 1 WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE AND PK_ID_PROCESS = @PK_ID_PROCESS AND 
										  PK_ID_AREA IS NULL AND DECLARATION_TYPE = @DECLARATION_TYPE AND IS_REOCCURED = 0

				  INSERT INTO TB_R_VEH_DEFECT_H(PK_ID_VEHICLE,PK_ID_PROCESS,DECLARATION_TYPE,DEFECT_SOURCE,DEFECT_RESP_SHOP,DEFECT_DESCRIPTION,PROCESS_CD,IS_CLOSED,
				  CREATED_BY,CREATED_DATE,VEHICLE_ENTRY,IS_REOCCURED,SL_NO,PK_ID_DEFECT_RESP_SHOP,PK_ID_REASON,INSPECTION_DEPT,PK_ID_DIVISION)
				  VALUES(@PK_ID_VEHICLE,@PK_ID_PROCESS,@DECLARATION_TYPE,@DEFECT_SOURCE,@SHOP_NAME,@DEFECT_DESCRIPTION,@PROCESS_CODE,@IS_CLOSED,
				  @CREATED_BY,GETDATE(),@ENTRY_COUNT,0,null,@PK_ID_DEFECT_RESP_SHOP,@PK_ID_REASON,@USER_DEPT,@PK_ID_DIVISION)

			END
			SELECT @@IDENTITY PK_ID_DEFECT";

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            for (int i = 0; i < ip.remainingCount.Count; i++)
            {
                decimal pkIdProcess = 0;// REMAINING LIST ID
                DataSet oDsResults = new DataSet();
                List<string> pendingDefectQuery = new List<string>();
                var prsId = ip.remainingCount[i];
                string processCode = null;
                if (prsId != 0)
                {
                    processCode = tmpProcess.SingleOrDefault(x => x.PK_ID == prsId).PROCESS_CODE;
                    pkIdProcess = tmpProcess.SingleOrDefault(x => x.PK_ID == prsId).PK_ID;

                    List<string> sParams = new List<string>();
                    sParams.Add(lineID.ToString());
                    sParams.Add(vehicleID.ToString());
                    sParams.Add(ip.userID);
                    sParams.Add(pkIdProcess.ToString());
                    sParams.Add(processCode);
                    sParams.Add(1.ToString());
                    sParams.Add(ip.DivisionId.ToString());

                    string pendingProcessSqlQuery = string.Format(SqlQuery, sParams.ToArray());
                    pendingDefectQuery.Add(pendingProcessSqlQuery);

                    rc = dbc.ExecuteSql(ref errorMessage, pendingDefectQuery, ref oDsResults);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (rc >= 0)
                    {
                        if (oDsResults != null && oDsResults.Tables != null)
                        {
                            for (int itr = 0; itr < oDsResults.Tables.Count; itr++)
                            {
                                if (oDsResults.Tables[itr].Rows != null && oDsResults.Tables[0].Rows.Count > 0)
                                {
                                    pk_id = 0;
                                    int.TryParse(oDsResults.Tables[itr].Rows[0]["PK_ID_DEFECT"].ToString(), out pk_id);
                                    insertedPkIds.Add(pk_id);
                                }
                            }
                        }
                    }
                }

            }

            if (insertedPkIds.Count > 0)
            {
                string InsertedIds = string.Join(",", insertedPkIds);

                string SlNoUpdationQuery = @"WITH CTE AS(
						SELECT PK_ID_VEHICLE,PK_ID,ROW_NUMBER() OVER(PARTITION BY PK_ID_VEHICLE ORDER BY CREATED_DATE) SLNO FROM TB_R_VEH_DEFECT_H WITH (NOLOCK) WHERE PK_ID_VEHICLE = {0}
						)
						UPDATE VDH SET SL_NO = CTE.SLNO FROM CTE
						JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID = CTE.PK_ID WHERE VDH.PK_ID IN({1})";

                List<string> sParamValues = new List<string>();
                sParamValues.Add(vehicleID.ToString());
                sParamValues.Add(InsertedIds);
                SlNoUpdationQuery = string.Format(SlNoUpdationQuery, sParamValues.ToArray());

                rc = dbc.ExecuteSql(ref errorMessage, SlNoUpdationQuery);
                if (rc < 0)
                {
                    log.Error("Error: SlNo Updation " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
            }

            return rc;
        }

        public void GetPendingInspDetailsMultiple(ref PutBCPMultipleLineNewIP ip, ref PutBCPNewOP op)
        {
            Initialize(ip);

            VW_R_VEHICLE tmpVehicle = new VW_R_VEHICLE();
            whereCondition += "WHERE PK_ID = '" + ip.vehicleID + "' ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
            }
            if (tmpVehicle.MODEL_CD.Contains("-"))
            {
                tmpVehicle.MODEL_CD = tmpVehicle.MODEL_CD.Replace("-", "");
            }

            string KatCode = tmpVehicle.MODEL_CD;
            string SuffixCode = tmpVehicle.SUFFIX_CD;

            TB_M_KATASHIKI_MASTER tmpKat = new TB_M_KATASHIKI_MASTER();
            whereCondition += "WHERE KATASHIKI_CD = '" + KatCode + "' ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKat);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
            }
            decimal Katid = tmpKat.PK_ID;

            TB_M_SUFFIX_MASTER tmpSuffix = new TB_M_SUFFIX_MASTER();
            whereCondition += "WHERE PK_ID_KATASHIKI = '" + Katid + "' AND VEHICLE_SUFFIX_CODE =  '" + SuffixCode + "' ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
            }

            decimal ModelId = tmpSuffix.PK_ID_MODEL;


            TB_M_LINE_SFX_MAP tmpLineSfxMap = new TB_M_LINE_SFX_MAP();
            /*            whereCondition = " where PK_ID_LINE = 17";*/
            whereCondition = $" WHERE PK_ID_LINE = {_ppoInspectionValue}  AND PK_ID_MODEL = '" + ModelId + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                //return rc;
            }
            List<string> Suffixes = tmpLineSfxMap.SUFFIX_STR.Split(',').ToList();



            int slNo = 0;
            string FilteredprocessID = string.Join(",", ip.FilteredprocessID);
            List<pendingInspData> pendingInspDataList = new List<pendingInspData>();
            //foreach (var item in processID)
            //{
            DataTable tmpPendingInspection = new DataTable();
            string SqlQueryForPendingInsp = @"select * INTO #TMP_R_VEH_DEFECT_H from VW_R_VEH_DEFECT_H VDH
                                    where VDH.PK_ID_VEHICLE = " + ip.vehicleID + @" and VDH.PK_ID_PROCESS IN ( "+ FilteredprocessID +@")  and VDH.DECLARATION_TYPE in(5,6)
                                    select * INTO #TMP_R_VEHICLE from VW_R_VEHICLE WHERE PK_ID IN(select DISTINCT PK_ID_VEHICLE FROM #TMP_R_VEH_DEFECT_H)
                                    SELECT * INTO #TMP_R_VEH_PR_SCAN_HIST FROM VW_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN(select PK_ID FROM #TMP_R_VEHICLE)
                                    SELECT * INTO #TMP_R_VEH_DEFECT_D FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT IN(SELECT PK_ID FROM #TMP_R_VEH_DEFECT_H)
                                    select VEH.VIN,VEH.BODY_NO,VEH.SUFFIX_CD,VEH.MANUAL_CD,VEH.COLOR_CD,BM.BRAND_NAME,VDH.CREATED_BY,VDH.CREATED_DATE,
                                    VDH.INSPECTION_DEPT,LM.LINE_NAME,PM.PROCESS_NAME,VDH.VEHICLE_AREA,VDH.INSPECTION_CHECK_ITEM,
                                    RM.REASON,VDH.DEFECT_RESP_SHOP,DEFECT_DETAILS.CREATED_BY  as RE_CREATED_BY,DEFECT_DETAILS.CREATED_DATE as RE_CREATED_DATE,
                                    DEFECT_DETAILS.ACTUAL_VALUE,DEFECT_DETAILS.REINSPECTION_DECISION,LM1.LINE_NAME as RE_LINE_NAME,VDH.DECLARATION_TYPE,
                                    RILM.RE_INSPECTION_LOC_NAME,VDH.IS_REOCCURED,VDH.PK_ID_SPEC_CHECK_ITEM_MAP,
                                    FINAL_LINE_SCAN_DTLS.SCANNED_DATE as FINAL_LINE_DATE,FINAL_LINE_SCAN_DTLS.PK_ID_LINE as FINAL_LINE_PK_ID_LINE,
                                    NEXT_SCAN_AFTER_FINAL.SCANNED_DATE as NEXT_LINE_DATE,NEXT_SCAN_AFTER_FINAL.PK_ID_LINE as NEXT_LINE_PK_ID_LINE,
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_FINAL_FOR_DOK.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK,
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK,NEXT_SCAN_AFTER_KAKU_FOR_DOK.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK,
                                    VEH.KAKU_STATUS,VEH.UPDATE_ON,
                                    FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE as FINAL_LINE_DATE_EXP,FINAL_LINE_SCAN_DTLS_EXP.PK_ID_LINE as FINAL_LINE_PK_ID_LINE_EXP,
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE as NEXT_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.PK_ID_LINE as NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.SCANNED_DATE as KAKU_LINE_DATE_FOR_DOK_EXP,NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP.PK_ID_LINE as KAKU_LINE_PK_ID_LINE_FOR_DOK_EXP,
                                    VEH.EXPORT_STATUS,VEH.EXPORT_UPDATE,OFFLINE_LINE_SCAN_DTLS.SCANNED_DATE as OFF_SCANNED_DATE
                                    from #TMP_R_VEH_DEFECT_H VDH
                                    left join #TMP_R_VEHICLE VEH on VEH.PK_ID = VDH.PK_ID_VEHICLE
                                    LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VEH.MODEL_CD, '-', '')
                                    LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VEH.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID 
                                    left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SM.PK_ID_KATASHIKI
                                    left join TB_M_BRAND_NAME BM on BM.PK_ID = SM.PK_ID_BRAND_NAME
                                    left join TB_M_PROCESS_MASTER PM on PM.PK_ID = VDH.PK_ID_PROCESS
                                    left join TB_M_LINE_MASTER LM on LM.PK_ID = PM.PK_ID_LINE
                                    left join TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = VDH.PK_ID_CHECKITEM 
                                    left join TB_M_RE_INSPECTION_LOC_MASTER RILM on RILM.PK_ID = SCM.PK_ID_RE_INSPECTION_LOCATION
                                    left join TB_M_REASON_MASTER RM on RM.PK_ID = VDH.PK_ID_REASON
                                    OUTER APPLY(
                                    select top 1 PK_ID_VEH_DEFECT,CREATED_BY,CREATED_DATE,PK_ID_LINE,REINSPECTION_DECISION,PK_ID_RESP_SHOP,
                                    REPAIRED_BY,ACTUAL_VALUE from #TMP_R_VEH_DEFECT_D where
                                    PK_ID_VEH_DEFECT = VDH.PK_ID order by CREATED_DATE desc)DEFECT_DETAILS
                                    left join TB_M_LINE_MASTER LM1 on LM1.PK_ID = DEFECT_DETAILS.PK_ID_LINE
                                    /*OUTER APPLY( 
                                    SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 13 ORDER BY PK_ID ASC
                                    )
                                    FINAL_LINE_SCAN_DTLS
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                    FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = 17 ORDER BY PK_ID ASC
                                    )FINAL_LINE_SCAN_DTLS_EXP 
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 ORDER BY PK_ID ASC
                                    )
                                    NEXT_SCAN_AFTER_FINAL
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> 13 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC
                                    )
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                    OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> 17 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC 
                                    )
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = 12 AND SCANNED_DATE 
                                    < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                    )
                                    OFFLINE_LINE_SCAN_DTLS
                                    OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                    SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> 10 AND PK_ID_LINE <> 3 ORDER BY PK_ID ASC)
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP*/ 

                                    OUTER APPLY( 
                                    SELECT TOP 1 SCANNED_DATE,PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = "+_finalInspectionValue+@" ORDER BY PK_ID ASC
                                    )
                                    FINAL_LINE_SCAN_DTLS
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE
                                    FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_PROCESS = 0 AND PK_ID_LINE = "+_ppoInspectionValue+@" ORDER BY PK_ID ASC
                                    )FINAL_LINE_SCAN_DTLS_EXP 
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> "+_finalInspectionValue+@" ORDER BY PK_ID ASC
                                    )
                                    NEXT_SCAN_AFTER_FINAL
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS.SCANNED_DATE AND PK_ID_LINE <> "+_finalInspectionValue+ @" AND PK_ID_LINE <> "+_csInspectionValue+@" ORDER BY PK_ID ASC
                                    )
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK
                                    OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                    SCANNED_DATE > FINAL_LINE_SCAN_DTLS_EXP.SCANNED_DATE AND PK_ID_LINE <> " + _ppoInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" ORDER BY PK_ID ASC)
                                    NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP 
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND
                                    SCANNED_DATE > NEXT_SCAN_AFTER_FINAL.SCANNED_DATE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" ORDER BY PK_ID ASC 
                                    )
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK
                                    OUTER APPLY(
                                    SELECT TOP 1 SCANNED_DATE FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND PK_ID_LINE = "+_repairOfflineId+@" AND SCANNED_DATE 
                                    < FINAL_LINE_SCAN_DTLS.SCANNED_DATE
                                    )
                                    OFFLINE_LINE_SCAN_DTLS
                                    OUTER APPLY(SELECT TOP 1 SCANNED_DATE, PK_ID_LINE FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = VDH.PK_ID_VEHICLE AND 
                                    SCANNED_DATE > NEXT_SCAN_AFTER_FINAL_FOR_DOK_EXP.SCANNED_DATE AND PK_ID_LINE <> "+_kakuInspectionValue+@" AND PK_ID_LINE <> "+_csInspectionValue+@" ORDER BY PK_ID ASC)
                                    NEXT_SCAN_AFTER_KAKU_FOR_DOK_EXP";

            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForPendingInsp, ref tmpPendingInspection);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                //return rc;
            }
            if (tmpPendingInspection.Rows != null && tmpPendingInspection.Rows.Count > 0)
            {
                foreach (DataRow row in tmpPendingInspection.Rows)
                {
                    string declarationType = string.Empty;
                    pendingInspData tmp = new pendingInspData();
                    bool isExpVeh = false;
                    slNo += 1;
                    tmp.SL_NO = slNo.ToString();
                    tmp.VIN = row["VIN"].ToString();
                    tmp.BODY_NO = row["BODY_NO"].ToString();
                    tmp.VEH_SUFFIX = row["SUFFIX_CD"].ToString() + row["MANUAL_CD"].ToString();
                    tmp.VEH_COLOR = row["COLOR_CD"].ToString();
                    tmp.VEH_BRAND = row["BRAND_NAME"].ToString();
                    tmp.PENDING_DECLARATION_USER_ID = row["CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["CREATED_DATE"].ToString()))
                    {
                        tmp.PENDING_DECLARATION_TIME = Convert.ToDateTime(row["CREATED_DATE"]);
                    }

                    tmp.PENDING_DECLARATION_SHIFT = "";
                    tmp.INSPECTION_PENDING_DEPT = row["INSPECTION_DEPT"].ToString();
                    tmp.INSPECTION_PENDING_LINE = row["LINE_NAME"].ToString();

                    tmp.INSPECTION_PENDING_PROCESS = row["PROCESS_NAME"].ToString();

                    tmp.VEHICLE_AREA = row["VEHICLE_AREA"].ToString();
                    tmp.VEH_CHECK_ITEM_OR_SPEC_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                    tmp.INSPECTION_PENDING_REASON = row["REASON"].ToString();
                    tmp.INSPECTION_PENDING_RESP = row["DEFECT_RESP_SHOP"].ToString();

                    tmp.RE_INSPECTED_USER_ID = row["RE_CREATED_BY"].ToString();
                    if (!string.IsNullOrEmpty(row["RE_CREATED_DATE"].ToString()))
                    {
                        tmp.RE_INSPECTED_TIME = Convert.ToDateTime(row["RE_CREATED_DATE"]);
                    }

                    tmp.RE_INSPECTED_SHIFT = "";
                    tmp.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                    tmp.RE_INSPECTION_STATUS = row["REINSPECTION_DECISION"].ToString();
                    tmp.RE_INSPECTED_LINE = row["RE_LINE_NAME"].ToString();
                    tmp.IS_REOCCURED = row["IS_REOCCURED"].ToString();
                    tmp.PK_ID_SPEC_CHECK_ITEM_MAP = row["PK_ID_SPEC_CHECK_ITEM_MAP"].ToString();

                    tmp.DECLARATION_TYPE = row["DECLARATION_TYPE"].ToString();
                    if (tmp.DECLARATION_TYPE == "5")
                    {
                        tmp.INSPECTION_PENDING_CHECK_TYPE = "Area Inspection";
                    }
                    if (tmp.DECLARATION_TYPE == "6")
                    {
                        tmp.INSPECTION_PENDING_CHECK_TYPE = "Spec Inspection";
                        tmp.STANDARD_RE_INSPECTION_LOC = row["RE_INSPECTION_LOC_NAME"].ToString();
                    }
                    if (string.IsNullOrEmpty(tmp.RE_INSPECTION_STATUS) && tmp.RE_INSPECTED_TIME != default(DateTime))
                    {
                        tmp.RE_INSPECTION_STATUS = "Pending Inspection";
                    }
                    if (!string.IsNullOrEmpty(row["UPDATE_ON"].ToString()))
                    {
                        tmp.VEH_UPDATE_ON = Convert.ToDateTime(row["UPDATE_ON"].ToString());
                    }
                    tmp.VDEM_KAKU_STATUS = row["KAKU_STATUS"].ToString();


                    DateTime? resultDate = null;
                    DateTime? nextScanDateForDok = null;
                    string nextScanLine = string.Empty;
                    DateTime? kakuScanDateForDok = null;
                    string nextScanLineForDok = null;
                    DateTime? offlineScannedDate = null;

                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE"].ToString()))
                    {
                        resultDate = Convert.ToDateTime(row["FINAL_LINE_DATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        nextScanDateForDok = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK"]);
                    }
                    nextScanLine = row["NEXT_LINE_PK_ID_LINE"].ToString();
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK"].ToString()))
                    {
                        kakuScanDateForDok = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString()))
                    {
                        nextScanLineForDok = row["NEXT_LINE_PK_ID_LINE_FOR_DOK"].ToString();
                    }

                    if ((resultDate != null && tmp.RE_INSPECTED_TIME != default(DateTime)) && (tmp.RE_INSPECTED_TIME > resultDate))
                    {
                        tmp.RE_INSP_AFTER_FINAL_LINE = "YES";
                    }
                    else
                    {
                        tmp.RE_INSP_AFTER_FINAL_LINE = "NO";
                    }

                    tmp.PLANT_DOK_STATUS = "Not DOK";

                    DateTime? ExportUpdate = null;

                    if (!string.IsNullOrEmpty(row["EXPORT_UPDATE"].ToString()))
                    {
                        ExportUpdate = Convert.ToDateTime(row["EXPORT_UPDATE"]);
                    }
                    if (!string.IsNullOrEmpty(row["OFF_SCANNED_DATE"].ToString()))
                    {
                        offlineScannedDate = Convert.ToDateTime(row["OFF_SCANNED_DATE"]);
                    }

                    var ExportStatus = row["EXPORT_STATUS"].ToString() == "False" ? false : true;
                    if (offlineScannedDate != null)
                    {
                        tmp.PLANT_DOK_STATUS = "Not DOK";
                    }
                    else
                    {
                        if (resultDate != null)
                        {
                            if (nextScanDateForDok != null)
                            {
                                if (nextScanLineForDok == _kakuInspectionValue.ToString() || nextScanLineForDok == _ppoInspectionValue.ToString())
                                {
                                    bool? isKakuDone = false;

                                    if (kakuScanDateForDok == null)
                                    {
                                        isKakuDone = ExportStatus == true ? true : tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                    else
                                    {
                                        if (ExportUpdate != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > ExportUpdate && ExportStatus == true ? true : false;
                                        }
                                        else if (tmp.VEH_UPDATE_ON != null)
                                        {
                                            isKakuDone = kakuScanDateForDok > tmp.VEH_UPDATE_ON && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                        }
                                    }

                                    if (isKakuDone == true)
                                    {
                                        tmp.PLANT_DOK_STATUS = "DOK";
                                    }
                                }
                            }
                        }
                    }

                    DateTime? resultDateExp = null;
                    DateTime? nextScanDateForDokExp = null;
                    string nextScanLineForDokExp = null;
                    //string kakuScanLineForDokExp = null;
                    DateTime? kakuScanDateForDokExp = null;

                    if (!string.IsNullOrEmpty(row["FINAL_LINE_DATE_EXP"].ToString()))
                    {
                        resultDateExp = Convert.ToDateTime(row["FINAL_LINE_DATE_EXP"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanDateForDokExp = Convert.ToDateTime(row["NEXT_LINE_DATE_FOR_DOK_EXP"]);
                    }
                    if (!string.IsNullOrEmpty(row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString()))
                    {
                        nextScanLineForDokExp = row["NEXT_LINE_PK_ID_LINE_FOR_DOK_EXP"].ToString();
                    }
                    if (!string.IsNullOrEmpty(row["KAKU_LINE_DATE_FOR_DOK_EXP"].ToString()))
                    {
                        kakuScanDateForDokExp = Convert.ToDateTime(row["KAKU_LINE_DATE_FOR_DOK_EXP"]);
                    }

                    isExpVeh = Suffixes.Any(x => x == tmp.VEH_SUFFIX);

                    if (isExpVeh == true)
                    {
                        if (ip.PlantCode == "PLANT 2")
                        {
                            tmp.EXPORT_DOK_STATUS = "Not DOK";
                        }
                        else
                        {
                            tmp.PPO_DOK_STATUS = "Not DOK";
                        }
                    }

                    if (resultDateExp != null)
                    {
                        if (nextScanDateForDokExp != null)
                        {
                            if (nextScanLineForDokExp == _kakuInspectionValue.ToString())
                            {
                                bool? isKakuDone = false;

                                if (kakuScanDateForDokExp == null)
                                {
                                    isKakuDone = tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                }
                                else
                                {
                                    if (tmp.VEH_UPDATE_ON != null)
                                    {
                                        isKakuDone = kakuScanDateForDokExp > tmp.VEH_UPDATE_ON
                                    && tmp.VDEM_KAKU_STATUS == "YES" ? true : false;
                                    }
                                }

                                if (isKakuDone == true)
                                {
                                    if (ip.PlantCode == "PLANT 2")
                                    {
                                        tmp.EXPORT_DOK_STATUS = "DOK";
                                    }
                                    else
                                    {
                                        tmp.PPO_DOK_STATUS = "DOK";
                                    }
                                }
                            }
                        }
                    }

                    if (isExpVeh == true && offlineScannedDate != null)
                    {
                        if (ip.PlantCode == "PLANT 2")
                        {
                            tmp.EXPORT_DOK_STATUS = "Not DOK";
                        }
                        else
                        {
                            tmp.PPO_DOK_STATUS = "Not DOK";
                        }
                    }

                    pendingInspDataList.Add(tmp);

                }

            }
            //}

            DataTable tmpShiftTimingMaster = new DataTable();
            string SqlQueryForShiftTimingMaster = @"select * from TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = YEAR(GETDATE())";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForShiftTimingMaster, ref tmpShiftTimingMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                // return rc;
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
                //return rc;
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

            var pendingDeclarationShiftName = string.Empty;
            var reInspectedShiftName = string.Empty;
            for (int i = 0; i < pendingInspDataList.Count; i++)
            {
                pendingInspData tmp = new pendingInspData();

                if (pendingInspDataList[i].IS_REOCCURED == "True")
                {
                    if (pendingInspDataList[i].DECLARATION_TYPE == "5")
                    {
                        if (!string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                        {
                            tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                  && x.VEHICLE_AREA == pendingInspDataList[i].VEHICLE_AREA && x.IS_REOCCURED == "False");
                            if (tmp != null)
                            {
                                pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(pendingInspDataList[i].VEHICLE_AREA))
                            {
                                if (!string.IsNullOrEmpty(pendingInspDataList[i].INSPECTION_PENDING_PROCESS))
                                {
                                    tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                                          && x.INSPECTION_PENDING_PROCESS == pendingInspDataList[i].INSPECTION_PENDING_PROCESS && x.IS_REOCCURED == "False");
                                    if (tmp != null)
                                    {
                                        pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                                    }
                                }
                            }
                        }
                    }

                    if (pendingInspDataList[i].DECLARATION_TYPE == "6")
                    {
                        tmp = pendingInspDataList.FirstOrDefault(x => x.VIN == pendingInspDataList[i].VIN
                              && x.PK_ID_SPEC_CHECK_ITEM_MAP == pendingInspDataList[i].PK_ID_SPEC_CHECK_ITEM_MAP && x.IS_REOCCURED == "False");
                        if (tmp != null)
                        {
                            pendingInspDataList[i].RE_INSPECTION_STATUS = "Refer Sl No : " + tmp.SL_NO;
                        }
                    }
                }



                if (pendingInspDataList[i].PENDING_DECLARATION_TIME != default(DateTime))
                {
                    TimeSpan pendingDeclarationTime = Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME).TimeOfDay;


                    List<shiftTiming> shiftTiming = new List<shiftTiming>();
                    shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < pendingDeclarationTime && x.TO_TIME > pendingDeclarationTime).ToList();

                    if (shiftTiming.Count > 0)
                    {
                        pendingDeclarationShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                            && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].PENDING_DECLARATION_TIME)
                                            && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                        pendingInspDataList[i].PENDING_DECLARATION_SHIFT = pendingDeclarationShiftName;
                    }

                }

                if (pendingInspDataList[i].RE_INSPECTED_TIME != default(DateTime))
                {
                    TimeSpan reInspectedTime = Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME).TimeOfDay;


                    List<shiftTiming> shiftTiming = new List<shiftTiming>();
                    shiftTiming = tmpShiftTimingMasterList.Where(x => x.FROM_TIME < reInspectedTime && x.TO_TIME > reInspectedTime).ToList();

                    if (shiftTiming.Count > 0)
                    {
                        reInspectedShiftName = tmpCalenderList.SingleOrDefault(x => Convert.ToDateTime(x.FROM_DATE) < Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                            && Convert.ToDateTime(x.TO_DATE) > Convert.ToDateTime(pendingInspDataList[i].RE_INSPECTED_TIME)
                                            && x.PK_ID_SHIFT_TIMING == shiftTiming[0].PK_ID).SHIFT_NAME;

                        pendingInspDataList[i].RE_INSPECTED_SHIFT = reInspectedShiftName;
                    }

                }
            }
            ip.pendingInspData = pendingInspDataList;
            //return rc;
        }

        public void SendEmailAllforLine(ref PutBCPMultipleLineNewIP ip, string bcpEmail)
        {
            // Generating Excel Sheet
            string currentDateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            string excelDateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //string filePath = @ip.FILE_PATH;
            string filePath = @"D:\Bypass\bypass_inspection" + excelDateTime + ".xlsx";
            try
            {
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
                {
                    // Add a WorkbookPart to the document
                    WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // Add a Sheets to the Workbook
                    Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());

                    // Add a Sheet to the Sheets
                    Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "bypass_inspection_data" };
                    sheets.Append(sheet);

                    // Populate some data into the worksheet
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                    Row r1 = new Row();
                    r1.Append(new Cell() { CellValue = new CellValue("Report Date & Time:"), DataType = CellValues.String });
                    r1.Append(new Cell() { CellValue = new CellValue(currentDateTime), DataType = CellValues.String });
                    sheetData.Append(r1);

                    Row row1 = new Row();
                    row1.Append(new Cell() { CellValue = new CellValue("SL_NO"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VIN"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("BODY_NO"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_SUFFIX"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_COLOR"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_BRAND"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_USER_ID"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_TIME"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PENDING_DECLARATION_SHIFT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_DEPT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_CHECK_TYPE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_PROCESS"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEHICLE_AREA"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("VEH_CHECK_ITEM_OR_SPEC_ITEM"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_REASON"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("INSPECTION_PENDING_RESP"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("STANDARD_RE_INSPECTION_LOC"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_USER_ID"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_TIME"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_SHIFT"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTED_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("ACTUAL_VALUE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSPECTION_STATUS"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("RE_INSP_AFTER_FINAL_LINE"), DataType = CellValues.String });
                    row1.Append(new Cell() { CellValue = new CellValue("PLANT_DOK_STATUS"), DataType = CellValues.String });
                    if (ip.PlantCode == "PLANT 2") {
                        row1.Append(new Cell() { CellValue = new CellValue("EXPORT_DOK_STATUS"), DataType = CellValues.String });

                    }
                    else
                    {
                        row1.Append(new Cell() { CellValue = new CellValue("PPO_DOK_STATUS"), DataType = CellValues.String });
                    }
                    sheetData.Append(row1);

                    int rowNumber = 1;
                    foreach (var data in ip.pendingInspData)
                    {
                        Row row2 = new Row();
                        row2.Append(new Cell() { CellValue = new CellValue(data.SL_NO), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VIN), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.BODY_NO), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_SUFFIX.Substring(2, 1) != "#" ? data.VEH_SUFFIX : data.VEH_SUFFIX.Substring(0, 2)), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_COLOR), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_BRAND), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_USER_ID), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_TIME), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PENDING_DECLARATION_SHIFT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_DEPT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_CHECK_TYPE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_PROCESS), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEHICLE_AREA), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.VEH_CHECK_ITEM_OR_SPEC_ITEM), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_REASON), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.INSPECTION_PENDING_RESP), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.STANDARD_RE_INSPECTION_LOC), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_USER_ID), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_TIME), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_SHIFT), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTED_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.ACTUAL_VALUE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSPECTION_STATUS), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.RE_INSP_AFTER_FINAL_LINE), DataType = CellValues.String });
                        row2.Append(new Cell() { CellValue = new CellValue(data.PLANT_DOK_STATUS), DataType = CellValues.String });
                        if (ip.PlantCode == "PLANT 2") {
                            row2.Append(new Cell() { CellValue = new CellValue(data.EXPORT_DOK_STATUS), DataType = CellValues.String });
                        }
                        else
                        {
                            row2.Append(new Cell() { CellValue = new CellValue(data.PPO_DOK_STATUS), DataType = CellValues.String });
                        }
                        sheetData.Append(row2);
                        rowNumber++;
                    }

                }

            }
            catch (Exception ex)
            {
                log.Error("Mail sending failed : " + ex.Message);
            }

            log.Info("Sending mail initiated");

            try

            {
                string currentDate = DateTime.Now.ToString("dd-MM-yyyy");

                string Mailserverengine = "OutLook";

                if (Mailserverengine.Trim().ToUpper() == "OUTLOOK")

                {

                    string strMailServer = ip.ipAddress;

                    string strUserName = ip.UserName;

                    string strPassword = ip.Password;

                    string strMailFrom = ip.EmailFrom;

                    int smptPortNo = int.Parse(ip.strMailPortNo);

                    bool smptSSL = bool.Parse(ip.SMTPEnableSSL);

                    string hTem = ip.htmlTemplate;

                    hTem = hTem.Replace("@VINNO", ip.VinNo);

                    hTem = hTem.Replace("@USERNAME", ip.userID);

                    hTem = hTem.Replace("@DATATIME", currentDateTime);


                    MailMessage mailMessage = new MailMessage();

                    SmtpClient smtpClient = new SmtpClient(strMailServer, smptPortNo);

                    System.Net.NetworkCredential networkCredential = new System.Net.NetworkCredential(strUserName, strPassword);

                    mailMessage.From = new System.Net.Mail.MailAddress(strMailFrom);

                    string[] arrMailTo = new string[] { bcpEmail };

                    foreach (string MailTo in arrMailTo)

                    {

                        if (MailTo.Trim() != "")

                            mailMessage.To.Add(MailTo);

                    }

                    /*string[] arrMailCC = new string[] { "tf_ganesh@toyota-kirloskar.co.in" };

                    foreach (string MailCc in arrMailCC)

                    {

                        if (MailCc.Trim() != "")

                            mailMessage.CC.Add(MailCc);

                    }*/

                    mailMessage.Subject = "Bypass Inspection";

                    mailMessage.Body = @hTem;

                    /*$"VIN: {ip.VinNo} inspection was bypassed by team member {ip.userID}, {currentDateTime}\n\n" +

                                   $"\nPlease find the details attached in the Excel sheet.\n\n" +

                                   $"\n\nRegards,\nVDEM";*/

                    mailMessage.Priority = MailPriority.Normal;

                    mailMessage.BodyEncoding = System.Text.Encoding.Default;

                    mailMessage.IsBodyHtml = true;

                    // string attachmentPath = @"D:\tkm\bypass_inspection.xlsx"; // Replace with your file path

                    Attachment attachment = new Attachment(filePath);

                    mailMessage.Attachments.Add(attachment);

                    smtpClient.EnableSsl = false;

                    smtpClient.UseDefaultCredentials = false;

                    smtpClient.Credentials = networkCredential;

                    try

                    {

                        smtpClient.Send(mailMessage);

                        log.Info("Email sent successfully.");

                    }

                    catch (Exception ex)

                    {

                        log.Error("Mail sending failed : " + ex.Message);

                    }

                    log.Info("Mail sent");

                }

            }

            catch (Exception ex)

            {

                log.Error("An error occurred in SendEmail: " + ex.Message);

            }
        }
    }
}

