using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Data;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using System.Net.Mail;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionValidateKakuBL : BusinessLogicBC
    {
        private int _kakuInspectionValue;
        private int _ppoInspectionValue;
        private int _cngInspectionValue;
        private int _rclInspectionValue;

        public PutTransactionValidateKakuBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(PutTransactionValidateKakuIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _cngInspectionValue = ip.CngInspection;
            _rclInspectionValue = ip.RclInspection;
        }

            /// <summary>
            /// Business logic to Kaku Validate a Transaction.
            /// </summary>
            /// <param name="ip"></param>
            /// <param name="op"></param>
            public int PutTransactionValidateKaku(ref PutTransactionValidateKakuIP ip, ref PutTransactionValidateKakuOP op)
        {
            Initialize(ip);
            TB_R_VEH_PR_SCAN_HIST checkScan = new TB_R_VEH_PR_SCAN_HIST();
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehDefectPkid + "";
            rc = dbc.Select(ref errorMessage, whereCondition, ref checkScan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            TB_R0_VEHICLE R0Vehicle = new TB_R0_VEHICLE();
            whereCondition = "where PK_ID = " + ip.vehDefectPkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref R0Vehicle);


            DataTable tmpProcess = new DataTable();
            DataTable tmpLine = new DataTable();
            /* string values = ip.isCngVehicle == true ? "17" : ip.isExportVehicle == true ? "14" : "14,17";*/
            string values = ip.isCngVehicle == true ? _ppoInspectionValue.ToString() : ip.isExportVehicle == true ? _cngInspectionValue.ToString(): _cngInspectionValue.ToString() + "," + _ppoInspectionValue.ToString();
            //string lineValues = "10,14,17";
            
            //string lineValues= ip.isCngVehicle == true ? "10,17" : ip.isExportVehicle == true ? "10,14" : "10,14,17";
            string lineValues = ip.isCngVehicle == true ? _kakuInspectionValue.ToString() + "," + _ppoInspectionValue.ToString() : ip.isExportVehicle == true ? _kakuInspectionValue.ToString() + ","+ _cngInspectionValue.ToString() : _kakuInspectionValue.ToString() + "," + _cngInspectionValue.ToString()+","+_ppoInspectionValue.ToString();
            string RequiredLines = ip.RequiredLines.Count > 0 ? string.Join(',', ip.RequiredLines.ToArray()):"";
            if (checkScan.PK_ID != 0)
            {
                List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                if (ip.isExportVehicleForQHoldValidation == true && ip.exportStatusForQHoldValidation == false)
                {
                    whereCondition = "where PK_ID_VEHICLE = " + ip.vehDefectPkid + " and IS_CLOSED = 0 and IS_REOCCURED = 0 and DECLARATION_TYPE IN (1,2,3,4,9)";
                }
                else
                {
                    whereCondition = "where PK_ID_VEHICLE = " + ip.vehDefectPkid + " and IS_CLOSED = 0 and IS_REOCCURED = 0 and DECLARATION_TYPE IN (1,2,3,4,7,9)";
                }
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                //string SqlQuery = @"SELECT PM.PROCESS_NAME FROM TB_M_PROCESS_MASTER PM LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE 
                //                 WHERE PM.IS_ACTIVE=1 AND PM.IS_MANDATORY=1 AND LM.IS_MANDATORY=1 AND  LM.IS_ACTIVE=1 AND LM.PK_ID NOT IN (" + values + @") 
                //                 AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON , GETDATE()) FROM TB_R_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                //                 AND PM.PK_ID NOT IN (
                //                 SELECT  DISTINCT PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + " AND ACTION_INITIATED=1)";

                //string SqlQuery = @"SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                //                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                //                    outer apply(
                //                    select* from TB_R_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                //                    )
                //                    SCAN_HISTORY
                //                    WHERE PM.IS_ACTIVE = 1 AND PM.IS_MANDATORY = 1 AND LM.IS_MANDATORY = 1 
                //                    AND PM.IS_MANDATORY_DATE < (SELECT ISNULL(SCAN_HISTORY.SCANNED_DATE, GETDATE()))
                //                    AND LM.IS_ACTIVE = 1 AND LM.PK_ID NOT IN(" + values + @")
                //                    AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON, GETDATE()) FROM TB_R_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                //                    AND PM.PK_ID NOT IN(
                //                    SELECT  DISTINCT PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + " AND ACTION_INITIATED = 1)";

                string SqlQuery = @"SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                    outer apply(
                                    select* from TB_R_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                                    )
                                    SCAN_HISTORY
                                    WHERE PM.IS_ACTIVE = 1 AND PM.IS_MANDATORY = 1 AND PM.PROCESS_CATEGORY<> 'Manufacturing Process' AND LM.IS_MANDATORY = 1 AND LM.PK_ID IN (" + RequiredLines + @")
                                    AND PM.IS_MANDATORY_DATE < (SELECT ISNULL(SCAN_HISTORY.SCANNED_DATE, GETDATE()))
                                    AND LM.IS_ACTIVE = 1 AND LM.PK_ID NOT IN(" + values + @")
                                    AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON, GETDATE()) FROM TB_R_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                                    AND PM.PK_ID NOT IN(
                                    SELECT  DISTINCT PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST 
                                    WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + " AND ACTION_INITIATED = 1 AND PK_ID_PROCESS NOT IN (SELECT DISTINCT PK_ID_PROCESS FROM TB_R_VEH_DEFECT_H WHERE (PK_ID_REASON IS NOT NULL OR PK_ID_REASON <>0)  AND IS_CLOSED=0 AND PK_ID_VEHICLE = " + ip.vehDefectPkid + @"))
                                    UNION
                                    SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                    outer apply(
                                    select* from TB_R_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                                    )
                                    SCAN_HISTORY
                                    WHERE PM.IS_ACTIVE = 1 AND PM.IS_MANDATORY = 0 AND PM.PROCESS_CATEGORY<> 'Manufacturing Process' AND LM.IS_MANDATORY = 1 AND LM.PK_ID IN (" + RequiredLines + @")
                                    AND LM.IS_ACTIVE = 1 AND LM.PK_ID NOT IN(" + values + @")
                                    AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON, GETDATE()) FROM TB_R_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                                    AND PM.PK_ID NOT IN(
                                    SELECT  DISTINCT PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST 
                                    WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + @" AND ACTION_INITIATED = 1 AND PK_ID_PROCESS NOT IN (SELECT PK_ID_PROCESS FROM TB_R_VEH_DEFECT_H where (PK_ID_REASON is not null or PK_ID_REASON <>0)  AND IS_CLOSED=0 AND PK_ID_VEHICLE=" + ip.vehDefectPkid + @")
                                    )
                                    AND PM.PK_ID IN (
                                    select distinct SH.PK_ID_PROCESS from TB_R_VEH_PR_SCAN_HIST SH
                                    JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = SH.PK_ID_PROCESS
                                    where SH.PK_ID_VEHICLE = " + ip.vehDefectPkid + @" AND PM.IS_MANDATORY=0 AND SH.ACTION_INITIATED=1
                                    )
                                    UNION 
                                    SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
									JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS= PM.PK_ID
                                    outer apply(
                                    select* from TB_R_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                                    )
                                    SCAN_HISTORY
									WHERE VDH.DECLARATION_TYPE IN (8,11) AND VDH.IS_CLOSED=0 AND (VDH.IS_REOCCURED IS NULL OR VDH.IS_REOCCURED=0) AND VDH.PK_ID_VEHICLE= " + ip.vehDefectPkid + @"
                                    ";
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpProcess);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpProcess.Rows != null && tmpProcess.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpProcess.Rows)
                    {
                        PROCESS_MASTER tmpPrs = new PROCESS_MASTER();
                        tmpPrs.PROCESS_NAME = row["PROCESS_NAME"].ToString();
                        op.processMaster.Add(tmpPrs);
                    }
                }

                SqlQuery = @"SELECT ML.PK_ID AS LINE_ID FROM TB_M_LINE_MASTER ML
                            LEFT JOIN TB_R_VEH_PR_SCAN_HIST MV ON ML.PK_ID = MV.PK_ID_LINE AND MV.PK_ID_PROCESS = 0
                            AND PK_ID_VEHICLE = " + ip.vehDefectPkid + " WHERE ML.PK_ID IN (" + RequiredLines + @") AND ML.IS_MANDATORY = 1 AND ML.IS_ACTIVE=1 AND MV.PK_ID_LINE IS NULL" +
                            " AND ML.PK_ID NOT IN (" + lineValues + ")";
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpDefects.Count == 0 && tmpLine.Rows.Count == 0 && tmpProcess.Rows.Count == 0)
                {
                    op.isCompleted = true;
                    //SqlQuery = @"UPDATE TB_R_FAMILY_VEH_DEFECT_H SET IS_CLOSED = 1 , DEFECT_DESCRIPTION = 'KAKU COMPLETED' WHERE PK_ID_SELECTED_SPEC_CON > 0";
                    SqlQuery = @"DELETE from TB_R_FAMILY_VEH_DEFECT_H WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + " ";
                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpLine);

                    #region Closing Henkaten
                    //For Each Vehicle  update kaku status in Henkaten Vehicle Map table.
                    List<TB_R_HENKATEN_VEHICLE_MAP> hktvehmap = new List<TB_R_HENKATEN_VEHICLE_MAP>();
                    whereCondition = "Where PK_ID>0 AND PK_ID_VEHICLE=" + ip.vehDefectPkid;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref hktvehmap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    List<string> henkatenIds = hktvehmap.Select(x=>x.PK_ID_HENKATEN.ToString()).ToList();
                    if (hktvehmap.Count > 0)
                    {
                        SqlQuery = @"UPDATE TB_R_HENKATEN_VEHICLE_MAP SET KAKU_STATUS=1 WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + "";
                        rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (henkatenIds.Count > 0)
                        {
                            foreach(var id in henkatenIds)
                            {
                                List<TB_R_HENKATEN_VEHICLE_MAP> henkatenvehicles = new List<TB_R_HENKATEN_VEHICLE_MAP>();
                                whereCondition = "Where PK_ID_HENKATEN in (" + id + ") AND KAKU_STATUS=0";
                                rc = dbc.Select(ref errorMessage,whereCondition,ref henkatenvehicles);
                                if (rc < 0)
                                {
                                    log.Error("Error: " + errorMessage);
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if(henkatenvehicles.Count == 0)
                                {
                                    SqlQuery = @"UPDATE TB_R_HENKATEN_DETAILS SET IS_HENKATEN_COMPLETED=1 WHERE IS_CLOSED=1 AND PK_ID = " + id;
                                    rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                                    if (rc < 0)
                                    {
                                        log.Error("Error: " + errorMessage);
                                        op.returnMessage = errorMessage;
                                        op.returnValue = rc;
                                        return rc;
                                    }
                                }

                            }
                        }

                    }

                    #endregion
                }
                if (R0Vehicle.PK_ID != 0)
                {
                    op.isCompleted = true;
                }
            }
            else
            {
                List<TB_R0_VEH_DEFECT_H> tmpDefects = new List<TB_R0_VEH_DEFECT_H>();
                whereCondition = "where PK_ID_VEHICLE = " + ip.vehDefectPkid + " and IS_CLOSED = 0 and IS_REOCCURED = 0 and DECLARATION_TYPE IN (1,2,3,4,7,9)";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                //string SqlQuery = @"SELECT PM.PROCESS_NAME FROM TB_M_PROCESS_MASTER PM LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE 
                //                 WHERE PM.IS_ACTIVE=1 AND PM.IS_MANDATORY=1 AND LM.IS_MANDATORY=1 AND LM.IS_ACTIVE=1 AND LM.PK_ID NOT IN (" + values + @") 
                //                 AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON , GETDATE()) FROM TB_R0_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                //                 AND PM.PK_ID NOT IN (
                //                 SELECT  DISTINCT PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid + " AND ACTION_INITIATED=1)";

                string SqlQuery = @"SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                    outer apply(
                                    select * from TB_R0_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                                    )
                                    SCAN_HISTORY
                                    WHERE PM.IS_ACTIVE = 1 AND PM.IS_MANDATORY = 1 AND PM.PROCESS_CATEGORY<> 'Manufacturing Process' AND LM.IS_MANDATORY = 1 AND LM.PK_ID IN (" + RequiredLines + @")
                                    AND PM.IS_MANDATORY_DATE < (SELECT ISNULL(SCAN_HISTORY.SCANNED_DATE, GETDATE()))
                                    AND LM.IS_ACTIVE = 1 AND LM.PK_ID NOT IN(" + values + @")
                                    AND PM.CREATED_DATE < (SELECT ISNULL(UPDATE_ON, GETDATE()) FROM TB_R_VEHICLE WHERE PK_ID = " + ip.vehDefectPkid + @") 
                                    AND PM.PK_ID NOT IN(
                                    SELECT  DISTINCT PK_ID_PROCESS FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = " + ip.vehDefectPkid +@" AND ACTION_INITIATED = 1)
                                    UNION 
                                    SELECT PM.PROCESS_NAME,LM.LINE_NAME,Scan_History.SCANNED_DATE,Scan_History.PK_ID_PROCESS FROM TB_M_PROCESS_MASTER PM
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
									JOIN TB_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS= PM.PK_ID
                                    outer apply(
                                    select* from TB_R0_VEH_PR_SCAN_HIST where PK_ID_PROCESS = 0 and PK_ID_VEHICLE = " + ip.vehDefectPkid + @" and PK_ID_LINE = LM.PK_ID
                                    )
                                    SCAN_HISTORY
									WHERE VDH.DECLARATION_TYPE IN (8,11) AND VDH.IS_CLOSED=0 AND (VDH.IS_REOCCURED IS NULL OR VDH.IS_REOCCURED=0) AND VDH.PK_ID_VEHICLE= " + ip.vehDefectPkid + @" "
                                    ;

                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpProcess);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpProcess.Rows != null && tmpProcess.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpProcess.Rows)
                    {
                        PROCESS_MASTER tmpPrs = new PROCESS_MASTER();
                        tmpPrs.PROCESS_NAME = row["PROCESS_NAME"].ToString();
                        op.processMaster.Add(tmpPrs);
                    }
                }

                SqlQuery = @"SELECT ML.PK_ID AS LINE_ID FROM TB_M_LINE_MASTER ML
                            LEFT JOIN TB_R0_VEH_PR_SCAN_HIST MV ON ML.PK_ID = MV.PK_ID_LINE AND MV.PK_ID_PROCESS = 0 AND ML.PK_ID IN (" + RequiredLines + @")
                            AND PK_ID_VEHICLE = " + ip.vehDefectPkid + " WHERE ML.IS_MANDATORY = 1  AND MV.PK_ID_LINE IS NULL" +
                            " AND ML.PK_ID NOT IN (" + lineValues + ")";
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpDefects.Count == 0 && tmpLine.Rows.Count == 0 && tmpProcess.Rows.Count == 0)
                {
                    op.isCompleted = true;
                }
                if (R0Vehicle.PK_ID != 0)
                {
                    op.isCompleted = true;
                }
            }

            return rc;
        }
    }
}
