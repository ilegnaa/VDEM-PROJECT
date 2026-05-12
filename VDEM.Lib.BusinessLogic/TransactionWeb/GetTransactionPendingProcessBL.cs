using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionPendingProcessBL : BusinessLogicBC
    {
        public GetTransactionPendingProcessBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of incomplete Process.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing incomplete Process data</returns>
        public int GetTransactionPendingProcess(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
            whereCondition = " Where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {

                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicle.PK_ID == 0)
            {
                int rc = GetTransactionPendingProcessR0(ref ip, ref op);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = '" + ip.lineId + "'";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.LineName = tmpLine.LINE_NAME;

            DataTable tmpProcess = new DataTable();
            string SqlQuery = @"DECLARE @VIN VARCHAR(20)
                                DECLARE @LineId int
 
                                SET @VIN = '" + ip.vinNo + @"'
                                SET @LineId = " + ip.lineId + @"
 
                                SELECT 
                                ROW_NUMBER() OVER (ORDER BY LPM.PITCH_NAME,PM.PROCESS_CODE ASC) AS SLNO,
                                CASE DEFECT_STATUS.DEFECT_COUNT 
                                    WHEN 0 THEN PROCESS_NAME 
                                    ELSE CONCAT(PROCESS_NAME,' (',DEFECT_STATUS.DEFECT_COUNT,')') 
                                END AS PROCESS_NAME,

                                CASE ISNULL(INSP_AFTER_BYPASS.PK_ID_PROCESS, -3)
                                    WHEN -3 THEN
                                        CASE ISNULL(VEH_STATUS_D.VDD_PK_ID, -2)
                                            WHEN -2 THEN
                                                CASE ISNULL(RE_INSPECTION_STATUS.VEHICLE_ENTRY, -1)
                                                    WHEN 1 THEN
                                                        CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                            WHEN -1 THEN 
                                                                CASE 
                                                                    WHEN PM.IS_MANDATORY = 0 
                                                                         --AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
																		 AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                                    THEN 'NM=>O'
                                        
                                                                    ELSE 
                                                                        CASE 
                                                                            WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                                 AND PENDING_STATUS.IS_CLOSED = 1 
                                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
																				 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                                            THEN 'PND=>O' 

                                                                            ELSE 
                                                                                CASE 
                                                                                    WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                                         AND PENDING_STATUS.IS_CLOSED = 0 
                                                                                         AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0)
                                                                                    THEN 'PND' 

                                                                                    ELSE 
                                                                                        CASE 
                                                                                            WHEN PENDING_STATUS.IS_CLOSED = 1 
                                                                                                 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)' 
																								 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) = 0 
																								 AND  ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                                                            THEN 'X=>O' 
                                                                                            ELSE 'O' 
                                                                                        END
                                                                                END
                                                                        END
                                                                END
                                                            ELSE 'T'
                                                        END

                                                    WHEN -1 THEN
                                                        CASE 
                                                            WHEN PM.IS_MANDATORY = 0 THEN 'NM'
                                                            ELSE 'X'
                                                        END

                                                    ELSE
                                                        CASE 
                                                             WHEN ISNULL(PENDING_STATUS.PK_ID,-1) = -1 
                                                                 AND VEH_STATUS.ACTION_INITIATED = 1 AND PM.IS_MANDATORY=1
                                                            THEN 'O'
															WHEN ISNULL(PENDING_STATUS.PK_ID,-1) = -1 
                                                                 AND VEH_STATUS.ACTION_INITIATED = 1 AND PM.IS_MANDATORY=0
                                                            THEN 'NM=>O'

                                                            WHEN ISNULL(PENDING_STATUS.PK_ID,-1) <> -1
                                                                 AND PENDING_STATUS.IS_CLOSED = 1 
                                                                 AND PM.IS_MANDATORY = 1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                            THEN 'X=>O'

                                                            WHEN PENDING_STATUS.REINSPECTION_DECISION IS NULL 
                                                                 AND PM.IS_MANDATORY = 1
                                                                 AND PENDING_STATUS.IS_CLOSED = 0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
                                                            THEN 'X'

                                                            WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                            THEN '-'
                                                            WHEN PM.IS_MANDATORY = 1 
                                                               --  AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
															   AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                            THEN 'NM=>O'
                                                            WHEN PM.IS_MANDATORY = 0 
                                                               --  AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
															   AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                            THEN 'NM=>O'
                                                            WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													        THEN 'NM'
                                                            WHEN PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													        THEN 'NM'
                                                            WHEN PENDING_STATUS.IS_CLOSED = 0
                                                            THEN 
                                                                CASE 
                                                                    WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                         AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0 )
                                                                    THEN 'PND'
                                                                    ELSE 
                                                                        CASE 
                                                                            WHEN PM.IS_MANDATORY = 0 and PENDING_STATUS.REINSPECTION_DECISION IS NULL
                                                                           AND PENDING_STATUS.IS_CLOSED = 0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 THEN 'NM'
                                                                            ELSE 'PND=>O'
                                                                        END
                                                                END

                                                            WHEN PENDING_STATUS.IS_CLOSED = 1 
                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0 ) 
																 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                            THEN 'PND=>O'

                                                            ELSE '-'
                                                        END
                                                END

                                            ELSE 
                                                CASE 
                                                    WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                    THEN '-' 
                                                    WHEN PENDING_STATUS.IS_CLOSED= 0 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X'
													WHEN PENDING_STATUS.IS_CLOSED= 0 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X=>O'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND=>O'
													WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													THEN 'NM'
													ELSE  'NM=>O'
                                                END
                                        END
			                            ELSE 
                                                CASE 
                                                    WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                    THEN '-' 
                                                     WHEN PENDING_STATUS.IS_CLOSED= 0 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X'
													WHEN PENDING_STATUS.IS_CLOSED= 0 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X=>O'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND=>O'
													WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													THEN 'NM'
													ELSE  'NM=>O'
                                                END
                                END AS STATUS,VEH_STATUS.SCANNED_BY
								FROM TB_M_PROCESS_MASTER PM
								JOIN TB_M_LINE_PITCH_MASTER LPM ON LPM.PK_ID = PM.PK_ID_PITCH
								OUTER APPLY
								(
								SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VDH.PK_ID FROM TB_R_VEH_PR_SCAN_HIST VSH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
								LEFT JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 0
								where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
								ORDER BY SCANNED_DATE DESC
								)VEH_STATUS
								OUTER APPLY
								(
								SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VDH.PK_ID, VDD.PK_ID as VDD_PK_ID FROM TB_R_VEH_PR_SCAN_HIST VSH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
								LEFT JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 1
								LEFT JOIN TB_R_VEH_DEFECT_D VDD ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID AND VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
								where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
								ORDER BY SCANNED_DATE DESC
								)VEH_STATUS_D
								OUTER APPLY
								(
								SELECT TOP 1 VEHICLE_ENTRY FROM TB_R_VEH_PR_SCAN_HIST VSH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1 ORDER BY SCANNED_DATE ASC
								)RE_INSPECTION_STATUS
								OUTER APPLY
								(
								SELECT COUNT(*) DEFECT_COUNT FROM TB_R_VEH_DEFECT_H VDH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VDH.PK_ID_PROCESS = PM.PK_ID and IS_REOCCURED = 0 AND DECLARATION_TYPE IN(1,2,7,3,4,9)
								)DEFECT_STATUS
								OUTER APPLY
								(
								SELECT TOP 1 UPDATE_ON FROM TB_R_VEHICLE WHERE VIN = @VIN
								)VEH_DETAILS
								OUTER APPLY
								(
 
								SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VSH.PK_ID_PROCESS FROM TB_R_VEH_PR_SCAN_HIST VSH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
								where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1 AND VSH.SCANNED_DATE> (
								SELECT TOP 1 VDD.CREATED_DATE FROM TB_R_VEH_PR_SCAN_HIST VSH
								JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
								LEFT JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 1
								LEFT JOIN TB_R_VEH_DEFECT_D VDD ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID AND VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
								where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
								ORDER BY SCANNED_DATE DESC
								)
								)INSP_AFTER_BYPASS
								OUTER APPLY (
								SELECT TOP 1 VDH.PK_ID, IS_CLOSED, RD.REINSPECTION_DECISION,VDH.PK_ID_REASON ,VDH.PK_ID_CHECKITEM,VDH.PK_ID_AREA
									FROM TB_R_VEH_DEFECT_H VDH
									JOIN TB_R_VEHICLE RV 
									ON RV.PK_ID = VDH.PK_ID_VEHICLE 
									AND RV.VIN = @VIN 
									AND VDH.PK_ID_PROCESS = PM.PK_ID 
									AND DECLARATION_TYPE in (5,6)
									LEFT JOIN TB_R_VEH_DEFECT_D RD on 
									VDH.PK_ID = RD.PK_ID_VEH_DEFECT
									ORDER BY VDH.CREATED_DATE DESC
							) PENDING_STATUS
							OUTER APPLY (
								SELECT TOP 1 VDH.PK_ID, IS_CLOSED 
								FROM TB_R_VEH_DEFECT_H VDH
								JOIN TB_R_VEHICLE RV 
									ON RV.PK_ID = VDH.PK_ID_VEHICLE 
									AND RV.VIN = @VIN 
									AND VDH.PK_ID_PROCESS = PM.PK_ID 
									AND DECLARATION_TYPE IN (5, 6) 
									AND VDH.INSPECTION_CHECK_ITEM IS NOT NULL 
									AND PK_ID_AREA IS NOT NULL
								ORDER BY IS_CLOSED ASC
							) PENDING_PROCESS_STATUS
							WHERE LPM.PK_ID_LINE=@LineId AND PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND (PM.PROCESS_CATEGORY <> 'Manufacturing Process' OR EXISTS (
									SELECT 1 
									FROM TB_R_VEH_DEFECT_H VDH
									JOIN TB_R_VEHICLE RV 
										ON RV.PK_ID = VDH.PK_ID_VEHICLE 
										AND RV.VIN = @VIN 
									WHERE PM.PK_ID = VDH.PK_ID_PROCESS 
									AND PM.PK_ID_LINE = @LineId 
									AND PM.PROCESS_CATEGORY = 'Manufacturing Process'
								)) 
								ORDER BY SLNO
";
            log.Info("whereCondition :  " + SqlQuery);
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
                for (int i = 0; i < tmpProcess.Rows.Count; i++)
                {
                    PROCESSDATA tmpkt = new PROCESSDATA();
                    tmpkt.SLNO = (long)tmpProcess.Rows[i]["SLNO"];
                    tmpkt.PROCESS_NAME = tmpProcess.Rows[i]["PROCESS_NAME"].ToString();
                    tmpkt.STATUS = tmpProcess.Rows[i]["STATUS"].ToString();
                    tmpkt.SCANNED_BY = tmpProcess.Rows[i]["SCANNED_BY"] == null ? null : tmpProcess.Rows[i]["SCANNED_BY"].ToString();
                    op.PendingProcessList.Add(tmpkt);
                }
            }

            return 1;
        }

        public int GetTransactionPendingProcessR0(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            TB_M_LINE_MASTER tmpLine = new TB_M_LINE_MASTER();
            whereCondition = " Where PK_ID = '" + ip.lineId + "'";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.LineName = tmpLine.LINE_NAME;

            DataTable tmpProcess = new DataTable();
            string SqlQuery = @"DECLARE @VIN VARCHAR(20)
                                DECLARE @LineId int
                                DECLARE @PK_ID_VEHICLE numeric(18, 0)

                                SET @VIN = '" + ip.vinNo + @"'
                                SET @LineId = " + ip.lineId + @"

                                select* into #WEMP_R0_VEHICLE FROM TB_R0_VEHICLE WHERE VIN = @VIN
                                select TOP 1 @PK_ID_VEHICLE = PK_ID FROM #WEMP_R0_VEHICLE
                                select *into #WEMP_R0_VEH_PR_SCAN_HIST FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                select* into #WEMP_R0_VEH_DEFECT_H FROM TB_R0_VEH_DEFECT_H WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                SELECT  * INTO #TMP_R_VEH_DEFECT_D FROM  VW_R_VEH_DEFECT_D
                                WHERE        PK_ID_VEH_DEFECT IN(SELECT  PK_ID FROM  #WEMP_R0_VEH_DEFECT_H)

                               SELECT 
                                ROW_NUMBER() OVER (ORDER BY LPM.PITCH_NAME,PM.PROCESS_CODE ASC) AS SLNO,
                                CASE DEFECT_STATUS.DEFECT_COUNT 
                                    WHEN 0 THEN PROCESS_NAME 
                                    ELSE CONCAT(PROCESS_NAME,' (',DEFECT_STATUS.DEFECT_COUNT,')') 
                                END AS PROCESS_NAME,

                                CASE ISNULL(INSP_AFTER_BYPASS.PK_ID_PROCESS, -3)
                                    WHEN -3 THEN
                                        CASE ISNULL(VEH_STATUS_D.VDD_PK_ID, -2)
                                            WHEN -2 THEN
                                                CASE ISNULL(RE_INSPECTION_STATUS.VEHICLE_ENTRY, -1)
                                                    WHEN 1 THEN
                                                        CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                            WHEN -1 THEN 
                                                                CASE 
                                                                    WHEN PM.IS_MANDATORY = 0 
                                                                         --AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
																		 AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                                    THEN 'NM=>O'
                                        
                                                                    ELSE 
                                                                        CASE 
                                                                            WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                                 AND PENDING_STATUS.IS_CLOSED = 1 
                                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
																				 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                                            THEN 'PND=>O' 

                                                                            ELSE 
                                                                                CASE 
                                                                                    WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                                         AND PENDING_STATUS.IS_CLOSED = 0 
                                                                                         AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0)
                                                                                    THEN 'PND' 

                                                                                    ELSE 
                                                                                        CASE 
                                                                                            WHEN PENDING_STATUS.IS_CLOSED = 1 
                                                                                                 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)' 
																								 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) = 0 
																								 AND  ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                                                            THEN 'X=>O' 
                                                                                            ELSE 'O' 
                                                                                        END
                                                                                END
                                                                        END
                                                                END
                                                            ELSE 'T'
                                                        END

                                                    WHEN -1 THEN
                                                        CASE 
                                                            WHEN PM.IS_MANDATORY = 0 THEN 'NM'
                                                            ELSE 'X'
                                                        END

                                                    ELSE
                                                        CASE 
                                                            WHEN ISNULL(PENDING_STATUS.PK_ID,-1) = -1 
                                                                 AND VEH_STATUS.ACTION_INITIATED = 1 AND PM.IS_MANDATORY=1
                                                            THEN 'O'
															WHEN ISNULL(PENDING_STATUS.PK_ID,-1) = -1 
                                                                 AND VEH_STATUS.ACTION_INITIATED = 1 AND PM.IS_MANDATORY=0
                                                            THEN 'NM=>O'

                                                            WHEN ISNULL(PENDING_STATUS.PK_ID,-1) <> -1
                                                                 AND PENDING_STATUS.IS_CLOSED = 1 
                                                                 AND PM.IS_MANDATORY = 1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                            THEN 'X=>O'

                                                            WHEN PENDING_STATUS.REINSPECTION_DECISION IS NULL 
                                                                 AND PM.IS_MANDATORY = 1
                                                                 AND PENDING_STATUS.IS_CLOSED = 0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
                                                            THEN 'X'

                                                            WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                            THEN '-'

                                                            WHEN PM.IS_MANDATORY = 1 
                                                               --  AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
															   AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                            THEN 'NM=>O'
                                                            WHEN PM.IS_MANDATORY = 0 
                                                               --  AND (PENDING_STATUS.PK_ID_REASON IS NULL OR PENDING_STATUS.PK_ID_REASON = 0) 
															   AND PENDING_STATUS.IS_CLOSED=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0
                                                            THEN 'NM=>O'
                                                            WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													        THEN 'NM'
                                                            WHEN PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													        THEN 'NM'
                                                            WHEN PENDING_STATUS.IS_CLOSED = 0
                                                            THEN 
                                                                CASE 
                                                                    WHEN (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                         AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0 )
                                                                    THEN 'PND'
                                                                    ELSE 
                                                                        CASE 
                                                                            WHEN PM.IS_MANDATORY = 0 and PENDING_STATUS.REINSPECTION_DECISION IS NULL
                                                                           AND PENDING_STATUS.IS_CLOSED = 0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 THEN 'NM'
                                                                            ELSE 'PND=>O'
                                                                        END
                                                                END

                                                            WHEN PENDING_STATUS.IS_CLOSED = 1 
                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_REASON,0) <> 0 OR PENDING_STATUS.PK_ID_REASON <> 0) 
                                                                 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0) <> 0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0 ) 
																 AND PENDING_STATUS.REINSPECTION_DECISION <> 'RE-INSPECTION COMPLETE (BYPASS)'
                                                            THEN 'PND=>O'

                                                            ELSE '-'
                                                        END
                                                END

                                            ELSE 
                                                CASE 
                                                    WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                    THEN '-' 
                                                    WHEN PENDING_STATUS.IS_CLOSED= 0 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X'
													WHEN PENDING_STATUS.IS_CLOSED= 0 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X=>O'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND=>O'
													WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													THEN 'NM'
													ELSE  'NM=>O'
                                                END
                                        END
			                            ELSE 
                                                CASE 
                                                    WHEN PENDING_STATUS.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                    THEN '-' 
                                                     WHEN PENDING_STATUS.IS_CLOSED= 0 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X'
													WHEN PENDING_STATUS.IS_CLOSED= 0 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND PM.IS_MANDATORY=1 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 
													THEN 'X=>O'
													WHEN PENDING_STATUS.IS_CLOSED= 1 AND (ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)<>0 OR ISNULL(PENDING_STATUS.PK_ID_AREA,0)<>0) 
													THEN 'PND=>O'
													WHEN PM.IS_MANDATORY=0 AND ISNULL(PENDING_STATUS.PK_ID_CHECKITEM,0)=0 AND ISNULL(PENDING_STATUS.PK_ID_AREA,0)=0 AND PENDING_STATUS.IS_CLOSED= 0
													THEN 'NM'
													ELSE  'NM=>O'
                                                END
                                END AS STATUS,VEH_STATUS.SCANNED_BY
                                FROM TB_M_PROCESS_MASTER PM
								JOIN TB_M_LINE_PITCH_MASTER LPM ON LPM.PK_ID = PM.PK_ID_PITCH
                                OUTER APPLY
                                (
                                SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VDH.PK_ID FROM #WEMP_R0_VEH_PR_SCAN_HIST VSH
                                JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
                                LEFT JOIN #WEMP_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 0
                                where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
                                ORDER BY SCANNED_DATE DESC
                                )VEH_STATUS
                                OUTER APPLY
                                (
                                SELECT TOP 1 VEHICLE_ENTRY FROM #WEMP_R0_VEH_PR_SCAN_HIST VSH
                                JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1 ORDER BY SCANNED_DATE ASC
                                )RE_INSPECTION_STATUS
                                OUTER APPLY
                                (
                                SELECT COUNT(*) DEFECT_COUNT FROM #WEMP_R0_VEH_DEFECT_H VDH
                                JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VDH.PK_ID_PROCESS = PM.PK_ID and IS_REOCCURED = 0 AND DECLARATION_TYPE IN(1,2,7,3,4,9)
                                )DEFECT_STATUS
                                OUTER APPLY
                                (
                                SELECT TOP 1 UPDATE_ON FROM #WEMP_R0_VEHICLE WHERE VIN = @VIN
                                )VEH_DETAILS
                                 OUTER APPLY
                                (
 
                                SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VSH.PK_ID_PROCESS FROM #WEMP_R0_VEH_PR_SCAN_HIST VSH
                                JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
                                where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1 AND VSH.SCANNED_DATE> (
                                SELECT TOP 1 VDD.CREATED_DATE FROM #WEMP_R0_VEH_PR_SCAN_HIST VSH
                                JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
                                LEFT JOIN #WEMP_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 1
                                LEFT JOIN #TMP_R_VEH_DEFECT_D VDD ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID AND VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
                                where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
                                ORDER BY SCANNED_DATE DESC
                                )
                                )INSP_AFTER_BYPASS
                                OUTER APPLY (
                                SELECT TOP 1 VDH.PK_ID, IS_CLOSED, RD.REINSPECTION_DECISION,VDH.PK_ID_REASON ,VDH.PK_ID_CHECKITEM,VDH.PK_ID_AREA
                                    FROM #WEMP_R0_VEH_DEFECT_H VDH
                                    JOIN #WEMP_R0_VEHICLE RV 
                                    ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                    AND RV.VIN = @VIN 
                                    AND VDH.PK_ID_PROCESS = PM.PK_ID 
                                    AND DECLARATION_TYPE in (5,6)
                                    LEFT JOIN #TMP_R_VEH_DEFECT_D RD on 
                                    VDH.PK_ID = RD.PK_ID_VEH_DEFECT
                                   ORDER BY VDH.CREATED_DATE DESC
                            ) PENDING_STATUS
                            OUTER APPLY (
                                SELECT TOP 1 VDH.PK_ID, IS_CLOSED 
                                FROM #WEMP_R0_VEH_DEFECT_H VDH
                                JOIN #WEMP_R0_VEHICLE RV 
                                    ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                    AND RV.VIN = @VIN 
                                    AND VDH.PK_ID_PROCESS = PM.PK_ID 
                                    AND DECLARATION_TYPE IN (5, 6) 
                                   -- AND VDH.INSPECTION_CHECK_ITEM IS NOT NULL 
                                   -- AND PK_ID_AREA IS NOT NULL
                                ORDER BY IS_CLOSED ASC
                            ) PENDING_PROCESS_STATUS
							OUTER APPLY
							(
							SELECT TOP 1 ACTION_INITIATED,SCANNED_BY,VDH.PK_ID, VDD.PK_ID as VDD_PK_ID FROM #WEMP_R0_VEH_PR_SCAN_HIST VSH
							JOIN #WEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE
							LEFT JOIN #WEMP_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 1
							LEFT JOIN  #TMP_R_VEH_DEFECT_D VDD ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID AND VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
							where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ACTION_INITIATED = 1
							ORDER BY SCANNED_DATE DESC
							)VEH_STATUS_D
                                WHERE LPM.PK_ID_LINE=@LineId AND PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND (PM.PROCESS_CATEGORY <> 'Manufacturing Process' OR EXISTS (
									SELECT 1 
									FROM #WEMP_R0_VEH_DEFECT_H VDH
									JOIN #WEMP_R0_VEHICLE RV 
										ON RV.PK_ID = VDH.PK_ID_VEHICLE 
										AND RV.VIN = @VIN 
									WHERE PM.PK_ID = VDH.PK_ID_PROCESS 
									AND PM.PK_ID_LINE = @LineId 
									AND PM.PROCESS_CATEGORY = 'Manufacturing Process'
								)) 
								ORDER BY SLNO

                                DROP TABLE #WEMP_R0_VEHICLE 
                                DROP TABLE #WEMP_R0_VEH_PR_SCAN_HIST
                                DROP TABLE #WEMP_R0_VEH_DEFECT_H
                                DROP TABLE #TMP_R_VEH_DEFECT_D";
            log.Info("whereCondition :  " + SqlQuery);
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
                for (int i = 0; i < tmpProcess.Rows.Count; i++)
                {
                    PROCESSDATA tmpkt = new PROCESSDATA();
                    tmpkt.SLNO = (long)tmpProcess.Rows[i]["SLNO"];
                    tmpkt.PROCESS_NAME = tmpProcess.Rows[i]["PROCESS_NAME"].ToString();
                    tmpkt.STATUS = tmpProcess.Rows[i]["STATUS"].ToString();
                    tmpkt.SCANNED_BY = tmpProcess.Rows[i]["SCANNED_BY"] == null ? null : tmpProcess.Rows[i]["SCANNED_BY"].ToString();
                    op.PendingProcessList.Add(tmpkt);
                }
            }

            return 1;
        }
    }
}
