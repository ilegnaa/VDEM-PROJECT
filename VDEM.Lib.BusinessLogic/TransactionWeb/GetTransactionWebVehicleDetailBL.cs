using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionWebVehicleDetailBL : BusinessLogicBC
    {
        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _trimInspectionValue;
        private int _csInspectionValue;
        private int _miniInspectionValue;
        private int _onlineInspectionValue;
        private int _functionInspectionValue;
        private int _ManufacturingLineValue;
        private int _CngInspectionValue;
        private int _RclInspectionValue;
        private int _XpressBayValue;
        private string _startTime;
        private string _endTime;
        public GetTransactionWebVehicleDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetTransactionWebVehicleDetailIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
            _repairOfflineId = ip.OfflineInspection;
            _kakuInspectionValue = ip.KakuInspection;
            _trimInspectionValue = ip.TrimInspection;
            _csInspectionValue = ip.CSInspection;
            _miniInspectionValue = ip.MiniOffline;
            _onlineInspectionValue = ip.OnlineReConfirmation;
            _functionInspectionValue = ip.FunctionInspection;
            _ManufacturingLineValue = ip.ManufacturingLine;
            _CngInspectionValue = ip.CngInspection;
            _RclInspectionValue = ip.RclInspection;
            _XpressBayValue = ip.XpressBay;
            _startTime = ip.StartTime;
            _endTime = ip.EndTime;
        }

        /// <summary>
        /// Business logic to fetch detail of specific TransactionWeb.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb data</returns>
        public int GetTransactionWebVehicleDetail(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            Initialize(ip);
            TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
            whereCondition = " Where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_LINE_MASTER> tmpLinediv = new List<TB_M_LINE_MASTER>();
            whereCondition = "WHERE PK_ID=" + ip.lineId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinediv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            decimal divid = ip.DivisionId == 0 ? tmpLinediv[0].PK_ID_DIVISION : ip.DivisionId;
            decimal Plantid = tmpLinediv[0].PK_ID_PLANT;

            if (tmpVehicle.PK_ID == 0)
            {
                if (!ip.isVehiclePrint)
                {
                    int rc = GetTransactionWebVehicleDetailR0(ref ip, ref op);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    return rc;
                }
            }

            op.vehicleDetail = tmpVehicle;

            if (tmpVehicle.PK_ID != 0)
            {
                List<TB_R_VEH_DEFECT_H> allDefects = new List<TB_R_VEH_DEFECT_H>();
                List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = " Where PK_ID_VEHICLE = '" + tmpVehicle.PK_ID + "' and PK_ID_DIVISION =" + divid + " and DECLARATION_TYPE IN (1,2,7,3,4,9)";
                rc = dbc.Select(ref errorMessage, whereCondition, ref allDefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string joinDef = string.Join(",", allDefects.Where(x => x.IS_REOCCURED == false && x.IS_CLOSED == true).Select(x => x.PK_ID));

                decimal[] DefectsRegistered = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection, (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection, (int)Enumerators.VehicleInspection.DeclarationType.AddedDefect, (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriageDefect };
                decimal[] DeclarationRegistered = { (int)Enumerators.VehicleInspection.DeclarationType.DeclaredDefect,(int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration};
                decimal[] TotalDefects = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection, (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection, (int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration,(int)Enumerators.VehicleInspection.DeclarationType.AddedDefect, (int)Enumerators.VehicleInspection.DeclarationType.DeclaredDefect, (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriageDefect };

                List<decimal> notaDefectpkids = new List<decimal>();
                List<decimal> confirmedOkpkids = new List<decimal>();

                List<TB_R_VEH_DEFECT_D> descions = new List<TB_R_VEH_DEFECT_D>();
                if (joinDef != "")
                {
                    whereCondition = " Where PK_ID_VEH_DEFECT in (" + joinDef + ")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref descions);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.notaDefect = descions.Where(x => x.REINSPECTION_DECISION == "Not a Defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                    notaDefectpkids = descions.Where(x => x.REINSPECTION_DECISION == "Not a Defect").ToList()
                                       .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    if (ip.isQIshopclicked || divid == 2)
                    {
                        op.confirmedOk = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                        confirmedOkpkids = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").ToList()
                                           .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    }
                    else{
                        op.confirmedOk = descions.Where(x => x.REINSPECTION_DECISION == "Repair Complete" || x.REINSPECTION_DECISION == "Repaired & Confirmed Ok").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                        confirmedOkpkids = descions.Where(x => x.REINSPECTION_DECISION == "Repair Complete" || x.REINSPECTION_DECISION == "Repaired & Confirmed Ok").ToList()
                                           .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    }
                }

                tmpDefects = allDefects.Where(x => x.IS_REOCCURED == false).ToList();

                op.totalIssuesIdentified = allDefects.Count();
                op.reoccurDefects = allDefects.Where(x => x.IS_REOCCURED == true).Count();
                op.totalDefects = op.totalIssuesIdentified - op.notaDefect - op.reoccurDefects;
                op.ConfirmationPending = op.totalDefects - op.confirmedOk;

                if (op.notaDefect != 0)
                {
                    op.Defects = allDefects.Where(x => x.IS_REOCCURED != true && !notaDefectpkids.Contains(x.PK_ID)
                                                  && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DefectsRegistered.Contains(x.DECLARATION_TYPE)).Count();
                    op.Declare = allDefects.Where(x => x.IS_REOCCURED != true && !notaDefectpkids.Contains(x.PK_ID)
                                             && !confirmedOkpkids.Contains(x.PK_ID)
                                             && DeclarationRegistered.Contains(x.DECLARATION_TYPE)).Count();
                }
                else
                {
                    op.Defects = allDefects.Where(x => x.IS_REOCCURED != true && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DefectsRegistered.Contains(x.DECLARATION_TYPE)).Count();
                    op.Declare = allDefects.Where(x => x.IS_REOCCURED != true && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DeclarationRegistered.Contains(x.DECLARATION_TYPE)).Count();
                }

                List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
                whereCondition = "WHERE PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.defectRankMaster = tmpDefectRank;

                List<DEFECT_RANK> def = new List<DEFECT_RANK>();

                int dftreg = 0;
                int decreg = 0;
                int recpen = 0;

                List<TB_R_VEH_DEFECT_H> tmpDefectsFINAL = new List<TB_R_VEH_DEFECT_H>();
                foreach (var item in tmpDefects)
                {
                    var result = descions.Any(x => x.REINSPECTION_DECISION == "Not a Defect" && x.PK_ID_VEH_DEFECT == item.PK_ID);
                    if (!result)
                    {
                        tmpDefectsFINAL.Add(item);
                    }
                }

                for (int i = 0; i < tmpDefectRank.Count; i++)
                {
                    DEFECT_RANK tmp = new DEFECT_RANK();
                    List<TB_R_VEH_DEFECT_H> tmpDefects1 = new List<TB_R_VEH_DEFECT_H>();
                    List<TB_R_VEH_DEFECT_H> tmpDefects2 = new List<TB_R_VEH_DEFECT_H>();
                    tmp.rankname = tmpDefectRank[i].DEFECT_RANK_NAME;
                    tmpDefects1 = tmpDefectsFINAL.Where(X => X.DEFECT_RANK == tmp.rankname).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();


                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    def.Add(tmp);

                    dftreg = dftreg + tmp.defectsRegistered;
                    decreg = decreg + tmp.declarationRegistered;
                    recpen = recpen + tmp.reconfirmPending;

                }

                DEFECT_RANK tmpTotal = new DEFECT_RANK();
                tmpTotal.rankname = "TOTAL";
                tmpTotal.defectsRegistered = dftreg;
                tmpTotal.declarationRegistered = decreg;
                tmpTotal.reconfirmPending = recpen;
                tmpTotal.closed = dftreg + decreg - recpen;
                def.Add(tmpTotal);

                op.defectRankSummary = def;

                List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = "WHERE PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }


                List<DEFECT_RESP> defResp = new List<DEFECT_RESP>();

                int dftregForResp = 0;
                int decregForResp = 0;
                int recpenForResp = 0;

                for (int i = 0; i < tmpDefectResp.Count; i++)
                {
                    DEFECT_RESP tmp = new DEFECT_RESP();
                    List<TB_R_VEH_DEFECT_H> tmpDefects1 = new List<TB_R_VEH_DEFECT_H>();
                    List<TB_R_VEH_DEFECT_H> tmpDefects2 = new List<TB_R_VEH_DEFECT_H>();
                    tmp.respname = tmpDefectResp[i].DEFECT_RESP_SHOP_NAME;
                    tmpDefects1 = tmpDefectsFINAL.Where(X => X.DEFECT_RESP_SHOP == tmp.respname).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();
                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    defResp.Add(tmp);

                    dftregForResp = dftregForResp + tmp.defectsRegistered;
                    decregForResp = decregForResp + tmp.declarationRegistered;
                    recpenForResp = recpenForResp + tmp.reconfirmPending;
                }

                DEFECT_RESP tmpTotalForResp = new DEFECT_RESP();
                tmpTotalForResp.respname = "TOTAL";
                tmpTotalForResp.defectsRegistered = dftregForResp;
                tmpTotalForResp.declarationRegistered = decregForResp;
                tmpTotalForResp.reconfirmPending = recpenForResp;
                tmpTotalForResp.closed = dftregForResp + decregForResp - recpenForResp;
                defResp.Add(tmpTotalForResp);

                op.defectRespSummary = defResp;

                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                whereCondition = " WHERE LINE_NAME NOT LIKE '%Manufacturing%' and PK_ID_PLANT=" + Plantid+ " and PK_ID_DIVISION =" + divid+ "  order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                DataTable tmpDefectsForLine = new DataTable();
                string SqlQuery = @"SELECT VDH.PK_ID,ISNULL(VDH.PK_ID_CHEKITEM_GR_ABR_CON,0)PK_ID_CHEKITEM_GR_ABR_CON,ISNULL(VDH.PK_ID_SPEC_CHECK_ITEM_MAP,0)PK_ID_SPEC_CHECK_ITEM_MAP,
                                    ISNULL(VDH.PK_ID_SELECTED_SPEC_CON,0)PK_ID_SELECTED_SPEC_CON,ISNULL(VDH.PK_ID_VEHICLE,0)PK_ID_VEHICLE,
                                    ISNULL(VDH.PK_ID_PROCESS,0)PK_ID_PROCESS,ISNULL(PM.PROCESS_NAME,'')PROCESS_NAME,ISNULL(LM.LINE_NAME,'') LINE_NAME ,
                                    ISNULL(VDH.DEFECT_NO,'')DEFECT_NO,ISNULL(VDH.DECLARATION_TYPE,0)DECLARATION_TYPE,ISNULL(VDH.DEFECT_SOURCE,0)DEFECT_SOURCE,
                                    ISNULL(VDH.VEHICLE_AREA,'')VEHICLE_AREA,ISNULL(VDH.INSPECTION_CHECK_ITEM,'')INSPECTION_CHECK_ITEM,
                                    ISNULL(VDH.ABNORMILITY_CONDITION,'')ABNORMILITY_CONDITION,ISNULL(VDH.ACTUAL_VALUE,0)ACTUAL_VALUE,
                                    ISNULL(VDH.DEFECT_PHOTO_PATH,'')DEFECT_PHOTO_PATH,ISNULL(VDH.DEFECT_RANK,'')DEFECT_RANK,
                                    ISNULL(VDH.DEFECT_PROIRITY,'')DEFECT_PROIRITY,ISNULL(VDH.DEFECT_RESP_SHOP,'')DEFECT_RESP_SHOP,
                                    ISNULL(VDH.DEFECT_CATAGORY,'')DEFECT_CATAGORY,ISNULL(VDH.DEFECT_DESCRIPTION,'')DEFECT_DESCRIPTION,ISNULL(VDH.INSPECTION_DEPT,'')INSPECTION_DEPT,
                                    ISNULL(VDH.PROCESS_CD,'')PROCESS_CD,ISNULL(VDH.IS_CLOSED,0)IS_CLOSED,ISNULL(VDH.CREATED_BY,'')CREATED_BY,
                                    ISNULL(VDH.CREATED_DATE,'')CREATED_DATE,ISNULL(VDH.UPDATE_BY,'')UPDATE_BY,ISNULL(VDH.UPDATE_DATE,'')UPDATE_DATE,
                                    ISNULL(VDH.PK_ID_AREA,0)PK_ID_AREA,ISNULL(VDH.VEHICLE_ENTRY,0)VEHICLE_ENTRY,VDH.IS_REOCCURED,
                                    ISNULL(VDH.PK_ID_REASON,0)PK_ID_REASON,ISNULL(RQ.STANDARD_CONDITION,'')STANDARD_CONDITION FROM TB_R_VEH_DEFECT_H VDH
                                    LEFT JOIN TB_M_REASON_QHOLD RQ ON VDH.PK_ID_QHOLD_NO = RQ.PK_ID
                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE Where PK_ID_VEHICLE = '" + tmpVehicle.PK_ID + "' and IS_REOCCURED = 0" + " and VDH.PK_ID_DIVISION =" + divid;
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<VEH_DEFECT> vehDefectList = new List<VEH_DEFECT>();

                if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefectsForLine.Rows)
                    {
                        VEH_DEFECT tmpkt = new VEH_DEFECT();
                        tmpkt.PK_ID = (decimal)row["PK_ID"];
                        tmpkt.PK_ID_CHEKITEM_GR_ABR_CON = (decimal)row["PK_ID_CHEKITEM_GR_ABR_CON"];
                        tmpkt.PK_ID_SPEC_CHECK_ITEM_MAP = (decimal)row["PK_ID_SPEC_CHECK_ITEM_MAP"];
                        tmpkt.PK_ID_SELECTED_SPEC_CON = (decimal)row["PK_ID_SELECTED_SPEC_CON"];
                        tmpkt.PK_ID_VEHICLE = (decimal)row["PK_ID_VEHICLE"];
                        tmpkt.PK_ID_PROCESS = (decimal)row["PK_ID_PROCESS"];
                        tmpkt.PROCESS_NAME = row["PROCESS_NAME"].ToString();
                        tmpkt.LINE_NAME = row["LINE_NAME"].ToString();
                        tmpkt.DEFECT_NO = row["DEFECT_NO"].ToString();
                        tmpkt.DECLARATION_TYPE = (decimal)row["DECLARATION_TYPE"];
                        tmpkt.DEFECT_SOURCE = (decimal)row["DEFECT_SOURCE"];
                        tmpkt.VEHICLE_AREA = row["VEHICLE_AREA"].ToString();
                        tmpkt.INSPECTION_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                        tmpkt.ABNORMILITY_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                        tmpkt.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                        tmpkt.DEFECT_PHOTO_PATH = row["DEFECT_PHOTO_PATH"].ToString();
                        tmpkt.DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        tmpkt.DEFECT_PROIRITY = row["DEFECT_PROIRITY"].ToString();
                        tmpkt.DEFECT_RESP_SHOP = row["DEFECT_RESP_SHOP"].ToString();
                        tmpkt.DEFECT_CATAGORY = row["DEFECT_CATAGORY"].ToString();
                        tmpkt.DEFECT_DESCRIPTION = row["DEFECT_DESCRIPTION"].ToString();
                        tmpkt.INSPECTION_DEPT = row["INSPECTION_DEPT"].ToString();
                        tmpkt.PROCESS_CD = row["PROCESS_CD"].ToString();
                        tmpkt.IS_CLOSED = (bool)row["IS_CLOSED"];
                        tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                        tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                        tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                        tmpkt.PK_ID_AREA = (decimal)row["PK_ID_AREA"];
                        tmpkt.VEHICLE_ENTRY = (decimal)row["VEHICLE_ENTRY"];
                        tmpkt.IS_REOCCURED = (bool)row["IS_REOCCURED"];
                        tmpkt.PK_ID_REASON = (decimal)row["PK_ID_REASON"];
                        tmpkt.STANDARD_CONDITION = row["STANDARD_CONDITION"].ToString();
                        vehDefectList.Add(tmpkt);
                    }
                }

                op.vehDefect = vehDefectList;

                List<VEH_DEFECT> tmpDefectsFINAL1 = new List<VEH_DEFECT>();
                foreach (var item in op.vehDefect)
                {
                    var result = descions.Any(x => x.REINSPECTION_DECISION == "Not a Defect" && x.PK_ID_VEH_DEFECT == item.PK_ID);
                    if (!result)
                    {
                        tmpDefectsFINAL1.Add(item);
                    }
                }

                List<LINE_MASTER> line = new List<LINE_MASTER>();

                int dftregForLine = 0;
                int decregForLine = 0;
                int recpenForLine = 0;

                for (int i = 0; i < tmpLine.Count; i++)
                {
                    LINE_MASTER tmp = new LINE_MASTER();
                    List<VEH_DEFECT> tmpDefects1 = new List<VEH_DEFECT>();
                    List<VEH_DEFECT> tmpDefects2 = new List<VEH_DEFECT>();
                    tmp.linename = tmpLine[i].LINE_NAME;
                    tmpDefects1 = tmpDefectsFINAL1.Where(X => X.LINE_NAME == tmp.linename).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();
                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    line.Add(tmp);

                    dftregForLine = dftregForLine + tmp.defectsRegistered;
                    decregForLine = decregForLine + tmp.declarationRegistered;
                    recpenForLine = recpenForLine + tmp.reconfirmPending;
                }

                LINE_MASTER tmpTotalForLine = new LINE_MASTER();
                tmpTotalForLine.linename = "TOTAL";
                tmpTotalForLine.defectsRegistered = dftregForLine;
                tmpTotalForLine.declarationRegistered = decregForLine;
                tmpTotalForLine.reconfirmPending = recpenForLine;
                tmpTotalForLine.closed = dftregForLine + decregForLine - recpenForLine;
                line.Add(tmpTotalForLine);

                op.lineMasterSummary = line;

                //List<int> selectedLine = new List<int>() { 7, 14, 19, 13, 10, 11, 15, 3, 12 };
                //List<int> selectedLine = new List<int>() { 7, 14, 19, 21, 10, 20, 23 };

                //List<int> selectedLine = new List<int>() { 7, 12, 6, 13, 10, 18, 3,19 };

                //List<int> selectedLine = new List<int>();
                List<int> selectedLineQG = new List<int>();
                List<TB_M_LINE_MASTER> tmpLinedetails = new List<TB_M_LINE_MASTER>();
                whereCondition = ip.requiredLines != null && ip.requiredLines.Length > 0?"WHERE PK_ID>0 AND PK_ID_PLANT=" + Plantid+ " AND PK_ID IN ("+string.Join(",",ip.requiredLines)+")" : "WHERE PK_ID > 0 AND PK_ID_PLANT = " + Plantid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinedetails);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                //List<TB_M_LINE_MASTER> tmpLineheader = new List<TB_M_LINE_MASTER>();
                //whereCondition = ip.requiredLines!=null && ip.requiredLines.Length>0 && divid!=ip.QIDivisionId ?"WHERE PK_ID_DIVISION= " + divid + " AND PK_ID_PLANT=" + Plantid + " AND PK_ID IN ("+string.Join(",",ip.requiredLines)+") order by DISPLAY_SEQUENCE":
                //    "WHERE PK_ID_DIVISION= " + divid + " AND PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineheader);
                //if (rc < 0)
                //{
                //    log.Error("Error: " + errorMessage);
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}
                selectedLineQG.AddRange(tmpLinedetails.Select(l => (int)l.PK_ID));
                //var headerIds = new HashSet<decimal>(tmpLineheader.Select(h => h.PK_ID));
                //var settingValues = ip.lineSettings.Values.Select(Convert.ToDecimal).ToList();

                //bool isQILine = settingValues.Any(val => headerIds.Contains(val));

                //if (isQILine)
                //{
                //    selectedLine.AddRange(ip.lineSettings.Values.Where(v => v!= _ppoInspectionValue));

                //    if (ip.isExportVehicle)
                //        selectedLine.Insert(4, _ppoInspectionValue);
                //}
                //else
                //{
                //    selectedLine.AddRange(tmpLineheader.Select(l => (int)l.PK_ID));
                //}
                //List<COMPLETIONDATA> tmpprocessstatuslist = new List<COMPLETIONDATA>();
                for (var i = 0; i < selectedLineQG.Count; i++)
                {
                    //int Index = selectedLine.IndexOf(selectedLineQG[i]);
                    decimal Divid = tmpLinedetails.Where(x => x.PK_ID == (decimal)selectedLineQG[i]).Select(x => x.PK_ID_DIVISION).FirstOrDefault();
                    DataTable oData = new DataTable();
                    string strQuery = @"DECLARE @LINE_ENTERED VARCHAR(20)
                                        DECLARE @PENDING_PROCESS_COUNT VARCHAR(20)
                                        DECLARE @MANDATORY_PENDING_PROCESS_COUNT VARCHAR(20)
                                        DECLARE @NONMANDATORY_PENDING_PROCESS_COUNT VARCHAR(20)
                                                                             
                                        DECLARE @PENDING_DEFECT_COUNT VARCHAR(20)
                                        DECLARE @BYPASS_COUNT VARCHAR(20)
                                        DECLARE @QGPENDING_PROCESS VARCHAR(20)
                                        DECLARE @ENTRY_STATUS VARCHAR(20)
                                        DECLARE @VIN VARCHAR(20)
                                        DECLARE @LineId INT
                                        DECLARE @EntryCount numeric(18,0)
                                        DECLARE @Divid INT
										DECLARE @QGLINENDSCAN bit
                                        SET @VIN = '" + ip.vinNo + @"'
                                        SET @PENDING_PROCESS_COUNT = 0
                                        SET @LineId = " + selectedLineQG[i] + @"
                                        SET @Divid = "+ Divid + @"
                                        SELECT TOP 1 @EntryCount = ENTRY_COUNT 
                                        FROM TB_R_VEH_ENTRY_COUNT 
                                        WHERE PK_ID_VEHICLE in (select PK_ID FROM TB_R_VEHICLE WHERE VIN = @VIN) and PK_ID_LINE = @LineId
                                        SELECT @QGLINENDSCAN = 
										CASE 
											WHEN @Divid = 2 THEN 0 
											WHEN EXISTS (
												SELECT 1 
												FROM TB_R_VEH_PR_SCAN_HIST 
												WHERE PK_ID_LINE = @LineId 
												  AND PK_ID_PROCESS = 0 
												  AND SCAN_TYPE = 'LINE END' 
												  AND PK_ID_VEHICLE IN (SELECT PK_ID FROM TB_R_VEHICLE WHERE VIN = @VIN)
											) 
											THEN 1 
											ELSE 0 
										END;
                                        IF  @Divid <> 2 AND @QGLINENDSCAN=0
										BEGIN
											SET @EntryCount=0
										END
                                        SET @PENDING_PROCESS_COUNT = '---'
                                        SET @PENDING_DEFECT_COUNT = '---'
                                        SET @BYPASS_COUNT = '---'
                                        
                                        DECLARE @LINEMAND INT
                                        SELECT @LINEMAND = IS_MANDATORY FROM 
                                        TB_M_LINE_MASTER WHERE PK_ID = @LineId
                                                                              
                                       IF ISNULL(@EntryCount, 0) > 0 --OR @Divid<>2
                                        BEGIN
                                            SELECT PM.PROCESS_NAME, 
                                                    VEH_DEFECT_STATUS.DEFECT_COUNT,
                                                    CASE
                                                        WHEN  ISNULL(VEH_STATUS.ACTION_INITIATED, -1)= -1 THEN -1
                                                        ELSE 0 
                                                    END AS VEH_ENTRY_STATUS,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 
                                                            CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                                WHEN -1 THEN 0 
                                                                ELSE -1 
                                                            END
                                                    END AS PROCESS_STATUS, 
                                                    BYPASS_STATUS.BypassCount
                                            INTO #TEMP
                                            FROM TB_M_PROCESS_MASTER PM
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED, VDH.PK_ID 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                                LEFT JOIN TB_R_VEH_DEFECT_H VDH 
                                                    ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS 
                                                    AND VDH.PK_ID_VEHICLE = RV.PK_ID 
                                                    AND VDH.DECLARATION_TYPE IN (5,6) 
                                                    AND VDH.IS_CLOSED = 0 
                                                WHERE RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID
                                                    AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                                ORDER BY SCANNED_DATE DESC
                                            ) VEH_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE 
                                                    AND RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID 												
                                            ) VEH_ENTRY_STATUS
                                            OUTER APPLY (
                                                SELECT COUNT(*) DEFECT_COUNT 
                                                FROM TB_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                                JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
												WHERE PRM.PK_ID_LINE = @LineId
                                                    AND RV.VIN = @VIN 
                                                    AND VDH.DECLARATION_TYPE IN (1,2,7,3,4,9) 
                                                    AND VDH.PK_ID_PROCESS = PRM.PK_ID 
                                                    AND VDH.IS_REOCCURED = 0 
                                                    AND VDH.IS_CLOSED = 0
                                            ) VEH_DEFECT_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 UPDATE_ON 
                                                FROM TB_R_VEHICLE 
                                                WHERE VIN = @VIN
                                            ) VEH_DETAILS
                                            OUTER APPLY (
                                                SELECT CASE 
                                                    WHEN EXISTS (
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_D VDD
                                                        JOIN TB_R_VEH_DEFECT_H VDH 
                                                            ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                                        JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                            AND VDD.PK_ID_LINE = @LineId
                                                            AND RV.VIN = @VIN                  
                                                            AND VDH.DECLARATION_TYPE IN (5, 6)
                                                            AND VDH.IS_CLOSED = 1
                                                    ) THEN 1
                                                    ELSE 0
                                                END AS BypassCount
                                            ) BYPASS_STATUS
                                            WHERE PK_ID_LINE = @LineId 
                                                AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1

                                            SELECT PM.PROCESS_NAME,
                                                    VEH_DEFECT_STATUS.DEFECT_COUNT,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 0 
                                                    END AS VEH_ENTRY_STATUS,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 
                                                            CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                                WHEN -1 THEN 0 
                                                                ELSE -1 
                                                            END
                                                    END AS PROCESS_STATUS, 
                                                    BYPASS_STATUS.BypassCount 
                                            INTO #TEMP1
                                            FROM TB_M_PROCESS_MASTER PM
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED, VDH.PK_ID 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                                LEFT JOIN TB_R_VEH_DEFECT_H VDH 
                                                    ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS 
                                                    AND VDH.PK_ID_VEHICLE = RV.PK_ID 
                                                    AND VDH.DECLARATION_TYPE IN (5,6) 
                                                    AND VDH.IS_CLOSED = 0
                                                WHERE RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID 
                                                    AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                                ORDER BY SCANNED_DATE DESC
                                            ) VEH_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE 
                                                    AND RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID				
                                            ) VEH_ENTRY_STATUS
                                            OUTER APPLY (
                                                SELECT COUNT(*) DEFECT_COUNT 
                                                FROM TB_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                                JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
												WHERE PRM.PK_ID_LINE = @LineId
                                                    AND RV.VIN = @VIN 
                                                    AND VDH.DECLARATION_TYPE IN (1,2,7,3,4,9) 
                                                    AND VDH.PK_ID_PROCESS = PRM.PK_ID 
                                                    AND VDH.IS_REOCCURED = 0 
                                                    AND VDH.IS_CLOSED = 0
                                            ) VEH_DEFECT_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 UPDATE_ON 
                                                FROM TB_R_VEHICLE 
                                                WHERE VIN = @VIN
                                            ) VEH_DETAILS
                                            OUTER APPLY (
                                                SELECT CASE 
                                                    WHEN EXISTS (
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_D VDD
                                                        JOIN TB_R_VEH_DEFECT_H VDH 
                                                            ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                                        JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
                                                            AND VDD.PK_ID_LINE = @LineId
                                                            AND RV.VIN = @VIN                  
                                                            AND VDH.DECLARATION_TYPE IN (5, 6)
                                                            AND VDH.IS_CLOSED = 1
                                                    ) THEN 1
                                                    ELSE 0
                                                END AS BypassCount
                                            ) BYPASS_STATUS
                                            WHERE PK_ID_LINE = @LineId 
                                                AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) 
                                                AND IS_MANDATORY = 1 AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1

                                            SELECT PM.PROCESS_NAME,
                                                    VEH_DEFECT_STATUS.DEFECT_COUNT,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 0 
                                                    END AS VEH_ENTRY_STATUS,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 
                                                            CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                                WHEN -1 THEN 0 
                                                                ELSE -1 
                                                            END
                                                    END AS PROCESS_STATUS, 
                                                    BYPASS_STATUS.BypassCount 
                                            INTO #TEMP2
                                            FROM TB_M_PROCESS_MASTER PM
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED, VDH.PK_ID 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                                LEFT JOIN TB_R_VEH_DEFECT_H VDH 
                                                    ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS 
                                                    AND VDH.PK_ID_VEHICLE = RV.PK_ID 
                                                    AND VDH.DECLARATION_TYPE IN (5,6) 
                                                    AND VDH.IS_CLOSED = 0
                                                WHERE RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID 
                                                    AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                                ORDER BY SCANNED_DATE DESC
                                            ) VEH_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED 
                                                FROM TB_R_VEH_PR_SCAN_HIST VSH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE 
                                                    AND RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID													
                                            ) VEH_ENTRY_STATUS
                                            OUTER APPLY (
                                                SELECT COUNT(*) DEFECT_COUNT 
                                                FROM TB_R_VEH_DEFECT_H VDH
                                                JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                                JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
												WHERE PRM.PK_ID_LINE = @LineId
                                                    AND RV.VIN = @VIN 
                                                    AND VDH.DECLARATION_TYPE IN (1,2,3,4,7,9) 
                                                    AND VDH.PK_ID_PROCESS = PRM.PK_ID 
                                                    AND VDH.IS_REOCCURED = 0 
                                                    AND VDH.IS_CLOSED = 0
                                            ) VEH_DEFECT_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 UPDATE_ON 
                                                FROM TB_R_VEHICLE 
                                                WHERE VIN = @VIN
                                            ) VEH_DETAILS
                                            OUTER APPLY (
                                                SELECT CASE 
                                                    WHEN EXISTS (
                                                        SELECT 1
                                                        FROM TB_R_VEH_DEFECT_D VDD
                                                        JOIN TB_R_VEH_DEFECT_H VDH 
                                                            ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                                        JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                            AND VDD.PK_ID_LINE = @LineId
                                                            AND RV.VIN = @VIN                  
                                                            AND VDH.DECLARATION_TYPE IN (5, 6)
                                                            AND VDH.IS_CLOSED = 1
                                                    ) THEN 1
                                                    ELSE 0
                                                END AS BypassCount
                                            ) BYPASS_STATUS
                                            WHERE PK_ID_LINE = @LineId 
                                                AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) 
                                                AND IS_MANDATORY = 0 AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1

	                                        --DECLARE @QGPROCESSCOUNT INT =0
	                                        --IF @Divid <>2
	                                        --BEGIN
	                                        --    Select @QGPROCESSCOUNT=COUNT(*) FROM TB_M_PROCESS_MASTER PM
	                                        --    OUTER APPLY(
		                                       -- SELECT TOP 1 UPDATE_ON 
			                                      --  FROM TB_R_VEHICLE 
			                                      --  WHERE VIN = @VIN
	                                        --    )VEH_DETAILS
	                                        --    WHERE PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND PM.PROCESS_CATEGORY <> 'Manufacturing Process'
	                                        --END
                                            SET @PENDING_PROCESS_COUNT = '---'
	
                                            IF EXISTS(SELECT 1 FROM #TEMP WHERE VEH_ENTRY_STATUS = 0)
                                            BEGIN
                                                SET @PENDING_PROCESS_COUNT = 'O'
                                                IF EXISTS(SELECT 1 FROM #TEMP WHERE PROCESS_STATUS = -1)
                                                BEGIN
			                                        --IF @QGPROCESSCOUNT=0 
			                                        --BEGIN
				                                        SELECT @PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
				                                        FROM #TEMP 
				                                        WHERE PROCESS_STATUS = -1
			                                        --END
			                                        --ELSE 
			                                        --BEGIN
				                                       -- SELECT @PENDING_PROCESS_COUNT = CAST((@QGPROCESSCOUNT-COUNT(*)) AS VARCHAR(20)) 
				                                       -- FROM #TEMP 
				                                       -- WHERE PROCESS_STATUS = 0
			                                        --END
                                                END
                                            END

	                                        --DECLARE @QGPROCESSMANDATORYCOUNT INT =0
	                                        --IF @Divid <>2
	                                        --BEGIN
	                                        --    Select @QGPROCESSMANDATORYCOUNT=COUNT(*) FROM TB_M_PROCESS_MASTER PM
	                                        --    OUTER APPLY(
		                                       -- SELECT TOP 1 UPDATE_ON 
			                                      --  FROM TB_R_VEHICLE 
			                                      --  WHERE VIN = @VIN
	                                        --    )VEH_DETAILS
	                                        --    WHERE PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND PM.PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_MANDATORY=1
	                                        --END
                                            SET @MANDATORY_PENDING_PROCESS_COUNT = '---'
                                            IF EXISTS(SELECT 1 FROM #TEMP1 WHERE VEH_ENTRY_STATUS = 0)
                                            BEGIN
                                                SET @MANDATORY_PENDING_PROCESS_COUNT = 'O'
                                                IF EXISTS(SELECT 1 FROM #TEMP1 WHERE PROCESS_STATUS = -1)
                                                BEGIN
			                                        --IF @QGPROCESSMANDATORYCOUNT=0 
			                                        --BEGIN
				                                        SELECT @MANDATORY_PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
				                                        FROM #TEMP1
				                                        WHERE PROCESS_STATUS = -1
			                                        --END
			                                        --ELSE 
			                                        --BEGIN
				                                       -- SELECT @MANDATORY_PENDING_PROCESS_COUNT = CAST((@QGPROCESSMANDATORYCOUNT-COUNT(*)) AS VARCHAR(20)) 
				                                       -- FROM #TEMP1 
				                                       -- WHERE PROCESS_STATUS = 0
			                                        --END
                                                END
                                            END
                                            IF EXISTS(SELECT 1 FROM #TEMP2 WHERE PROCESS_STATUS = -1)
                                            BEGIN
                                                SELECT @NONMANDATORY_PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
                                                FROM #TEMP2 
                                                WHERE PROCESS_STATUS = -1
                                            END
                                            ELSE
                                            BEGIN
                                                SET @NONMANDATORY_PENDING_PROCESS_COUNT = '---'
                                            END

                                            IF @LINEMAND = 1 
                                            BEGIN
                                                SET @PENDING_DEFECT_COUNT = '---'
                                                IF EXISTS(SELECT 1 FROM #TEMP WHERE VEH_ENTRY_STATUS = 0)
                                                BEGIN
                                                    SET @PENDING_DEFECT_COUNT = 'O'
                                                    IF EXISTS(SELECT 1 FROM #TEMP WHERE DEFECT_COUNT > 0)
                                                    BEGIN
                                                        SELECT @PENDING_DEFECT_COUNT = CAST(DEFECT_COUNT AS VARCHAR(20)) 
                                                        FROM #TEMP 
                                                        WHERE DEFECT_COUNT > 0
                                                    END
                                                END
                                            END
                                            ELSE 
                                            BEGIN
                                                SET @PENDING_DEFECT_COUNT = '---'
                                                IF EXISTS(SELECT 1 FROM #TEMP WHERE DEFECT_COUNT > 0)
                                                BEGIN
                                                    SELECT @PENDING_DEFECT_COUNT = CAST(DEFECT_COUNT AS VARCHAR(20)) 
                                                    FROM #TEMP 
                                                    WHERE DEFECT_COUNT > 0
                                                END
                                            END

                                            IF EXISTS(SELECT 1 FROM #TEMP)
                                            BEGIN
                                                SELECT TOP 1 @BYPASS_COUNT = CAST(BypassCount AS VARCHAR(20)) 
                                                FROM #TEMP
                                                IF @BYPASS_COUNT = '1'
                                                    SET @BYPASS_COUNT = '1'
                                                ELSE
                                                    SET @BYPASS_COUNT = '0'
                                            END
                                            ELSE
                                            BEGIN
                                                SET @BYPASS_COUNT = '0'
                                            END
                                           
                                            IF EXISTS (
                                                SELECT 1 FROM TB_R_VEH_DEFECT_H VDH
                                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
												JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                                WHERE VDH.IS_CLOSED = 0 AND VDH.DECLARATION_TYPE IN (8, 11) AND (VDH.IS_REOCCURED IS NULL OR VDH.IS_REOCCURED = 0) AND PM.PK_ID_LINE=@LineId AND RV.VIN = @VIN
                                            )
                                            BEGIN
                                                SET @QGPENDING_PROCESS = 'O';
                                            END
                                            ELSE
                                            BEGIN
                                                SET @QGPENDING_PROCESS = 'X';
                                            END                                            
                                            DROP TABLE #TEMP
                                            DROP TABLE #TEMP1
                                            DROP TABLE #TEMP2
                                        END

                                        SELECT @PENDING_PROCESS_COUNT AS PENDING_PROCESS_COUNT,
                                                @PENDING_DEFECT_COUNT AS PENDING_DEFECT_COUNT, 
                                                @BYPASS_COUNT AS BYPASS_COUNT, 
                                                @MANDATORY_PENDING_PROCESS_COUNT AS MANDATORY_PENDING_PROCESS_COUNT,
                                                @NONMANDATORY_PENDING_PROCESS_COUNT AS NONMANDATORY_PENDING_PROCESS_COUNT,
                                                @QGPENDING_PROCESS AS QGPENDING_PROCESS
                                                ";

                    //if (Index != -1)
                    //{
                        rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (oData.Rows != null && oData.Rows.Count > 0)
                        {
                            COMPLETIONDATA tmpkt = new COMPLETIONDATA();
                            tmpkt.LINEID = selectedLineQG[i];
                            tmpkt.PENDING_PROCESS_COUNT = oData.Rows[0]["PENDING_PROCESS_COUNT"].ToString();
                            tmpkt.PENDING_DEFECT_COUNT = oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString();
                            tmpkt.BYPASS_COUNT = oData.Rows[0]["BYPASS_COUNT"].ToString();
                            tmpkt.MANDATORY_PENDING_PROCESS_COUNT = oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString();
                            tmpkt.NONMANDATORY_PENDING_PROCESS_COUNT = oData.Rows[0]["NONMANDATORY_PENDING_PROCESS_COUNT"].ToString();

                            op.ProcessStatus.Add(tmpkt);
                        }
                        DiviOpenDefectsData diviOpenDefectsData = new DiviOpenDefectsData();
                        diviOpenDefectsData.DivisionId = (int)Divid;
                        diviOpenDefectsData.IS_OPEN_DEFECTS =  Opendefects(oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString()) || Opendefects(oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString()) || oData.Rows[0]["QGPENDING_PROCESS"].ToString()=="O";
                        op.OPEN_DEFECTS.Add(diviOpenDefectsData);

                    //}
                    //else
                    //{
                    //    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                    //    if (rc < 0)
                    //    {
                    //        log.Error("Error: " + errorMessage);
                    //        op.returnValue = rc;
                    //        op.returnMessage = errorMessage;
                    //        return rc;
                    //    }
                    //    DiviOpenDefectsData diviOpenDefectsData = new DiviOpenDefectsData();
                    //    diviOpenDefectsData.DivisionId = (int)Divid;
                    //    diviOpenDefectsData.IS_OPEN_DEFECTS =  Opendefects(oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString()) || Opendefects(oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString()) || oData.Rows[0]["QGPENDING_PROCESS"].ToString() == "O";
                    //    op.OPEN_DEFECTS.Add(diviOpenDefectsData);
                    //}
                }

                //foreach (var lineId in selectedLine)
                //{
                //    var data = tmpprocessstatuslist.FirstOrDefault(x => x.LINEID == lineId);
                //    if (data != null)
                //    {
                //        op.ProcessStatus.Add(data);
                //    }
                //}

         
            }
            return rc;
        }

        private bool Opendefects(string value)
        {
            return value != "O" && value != "" && value != "---";
        }

        public int GetTransactionWebVehicleDetailR0(ref GetTransactionWebVehicleDetailIP ip, ref GetTransactionWebVehicleDetailOP op)
        {
            Initialize(ip);
            TB_R0_VEHICLE tmpVehicle = new TB_R0_VEHICLE();
            whereCondition = " Where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {

                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var tmpSummary = JsonConvert.SerializeObject(tmpVehicle);
            op.vehicleDetail = JsonConvert.DeserializeObject<TB_R_VEHICLE>(tmpSummary);
            List<TB_M_LINE_MASTER> tmpLinediv = new List<TB_M_LINE_MASTER>();
            whereCondition = "WHERE PK_ID=" + ip.lineId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinediv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            decimal divid = ip.DivisionId == 0 ? tmpLinediv[0].PK_ID_DIVISION : ip.DivisionId;
            decimal Plantid = tmpLinediv[0].PK_ID_PLANT;

            if (tmpVehicle.PK_ID != 0)
            {
                List<TB_R0_VEH_DEFECT_H> allDefects = new List<TB_R0_VEH_DEFECT_H>();
                List<TB_R0_VEH_DEFECT_H> tmpDefects = new List<TB_R0_VEH_DEFECT_H>();
                whereCondition = " Where PK_ID_VEHICLE = '" + tmpVehicle.PK_ID + "' and PK_ID_DIVISION =" + divid + " and DECLARATION_TYPE IN (1,2,3,4,7,9)";
                rc = dbc.Select(ref errorMessage, whereCondition, ref allDefects);
                if (rc < 0)
                {

                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string joinDef = string.Join(",", allDefects.Where(x => x.IS_REOCCURED == false && x.IS_CLOSED == true).Select(x => x.PK_ID));

                decimal[] DefectsRegistered = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection, (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection, (int)Enumerators.VehicleInspection.DeclarationType.AddedDefect, (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriageDefect };
                decimal[] DeclarationRegistered = { (int)Enumerators.VehicleInspection.DeclarationType.DeclaredDefect, (int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration };
                decimal[] TotalDefects = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection, (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection, (int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration, (int)Enumerators.VehicleInspection.DeclarationType.AddedDefect, (int)Enumerators.VehicleInspection.DeclarationType.DeclaredDefect, (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriageDefect };

                List<decimal> notaDefectpkids = new List<decimal>();
                List<decimal> confirmedOkpkids = new List<decimal>();

                List<TB_R0_VEH_DEFECT_D> descions = new List<TB_R0_VEH_DEFECT_D>();
                if (joinDef != "")
                {
                    whereCondition = " Where PK_ID_VEH_DEFECT in (" + joinDef + ")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref descions);
                    if (rc < 0)
                    {

                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    // op.notaDefect = descions.Where(x => x.REINSPECTION_DECISION == "Not a Defect").Count();
                    //Defect confirmationpending count mismatch for R0 vehicles
                    op.notaDefect = descions.Where(x => x.REINSPECTION_DECISION == "Not a Defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                    notaDefectpkids = descions.Where(x => x.REINSPECTION_DECISION == "Not a Defect").ToList()
                                       .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    //op.confirmedOk = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").Count();
                    //confirmedOkpkids = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").ToList()
                    //                   .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    if (ip.isQIshopclicked || divid == 2)
                    {
                        op.confirmedOk = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                        confirmedOkpkids = descions.Where(x => x.REINSPECTION_DECISION == "Confirmed Ok").ToList()
                                           .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    }
                    else
                    {
                        op.confirmedOk = descions.Where(x => x.REINSPECTION_DECISION == "Repair Complete" || x.REINSPECTION_DECISION == "Repaired & Confirmed Ok").Select(x => x.PK_ID_VEH_DEFECT).Distinct().Count();
                        confirmedOkpkids = descions.Where(x => x.REINSPECTION_DECISION == "Repair Complete" || x.REINSPECTION_DECISION == "Repaired & Confirmed Ok").ToList()
                                           .Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
                    } 
                }

                tmpDefects = allDefects.Where(x => x.IS_REOCCURED == false).ToList();

                op.totalIssuesIdentified = allDefects.Count();
                op.reoccurDefects = allDefects.Where(x => x.IS_REOCCURED == true).Count();
                op.totalDefects = op.totalIssuesIdentified - op.notaDefect - op.reoccurDefects;
                op.ConfirmationPending = op.totalDefects - op.confirmedOk;

                if (op.notaDefect != 0)
                {
                    op.Defects = allDefects.Where(x => x.IS_REOCCURED != true && !notaDefectpkids.Contains(x.PK_ID)
                                                  && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DefectsRegistered.Contains(x.DECLARATION_TYPE)).Count();
                    op.Declare = allDefects.Where(x => x.IS_REOCCURED != true && !notaDefectpkids.Contains(x.PK_ID)
                                             && !confirmedOkpkids.Contains(x.PK_ID)
                                             && DeclarationRegistered.Contains(x.DECLARATION_TYPE)).Count();
                }
                else
                {
                    op.Defects = allDefects.Where(x => x.IS_REOCCURED != true && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DefectsRegistered.Contains(x.DECLARATION_TYPE)).Count();
                    op.Declare = allDefects.Where(x => x.IS_REOCCURED != true && !confirmedOkpkids.Contains(x.PK_ID)
                                                  && DeclarationRegistered.Contains(x.DECLARATION_TYPE)).Count();
                }

                List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
                whereCondition = "WHERE PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
                if (rc < 0)
                {

                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.defectRankMaster = tmpDefectRank;

                List<DEFECT_RANK> def = new List<DEFECT_RANK>();

                int dftreg = 0;
                int decreg = 0;
                int recpen = 0;

                List<TB_R0_VEH_DEFECT_H> tmpDefectsFINAL = new List<TB_R0_VEH_DEFECT_H>();
                foreach (var item in tmpDefects)
                {
                    var result = descions.Any(x => x.REINSPECTION_DECISION == "Not a Defect" && x.PK_ID_VEH_DEFECT == item.PK_ID);
                    if (!result)
                    {
                        tmpDefectsFINAL.Add(item);
                    }
                }

                for (int i = 0; i < tmpDefectRank.Count; i++)
                {
                    DEFECT_RANK tmp = new DEFECT_RANK();
                    List<TB_R0_VEH_DEFECT_H> tmpDefects1 = new List<TB_R0_VEH_DEFECT_H>();
                    List<TB_R0_VEH_DEFECT_H> tmpDefects2 = new List<TB_R0_VEH_DEFECT_H>();
                    tmp.rankname = tmpDefectRank[i].DEFECT_RANK_NAME;
                    tmpDefects1 = tmpDefectsFINAL.Where(X => X.DEFECT_RANK == tmp.rankname).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();


                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    def.Add(tmp);

                    dftreg = dftreg + tmp.defectsRegistered;
                    decreg = decreg + tmp.declarationRegistered;
                    recpen = recpen + tmp.reconfirmPending;

                }

                DEFECT_RANK tmpTotal = new DEFECT_RANK();
                tmpTotal.rankname = "TOTAL";
                tmpTotal.defectsRegistered = dftreg;
                tmpTotal.declarationRegistered = decreg;
                tmpTotal.reconfirmPending = recpen;
                tmpTotal.closed = dftreg + decreg - recpen;
                def.Add(tmpTotal);

                op.defectRankSummary = def;

                List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
                whereCondition = "WHERE PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<DEFECT_RESP> defResp = new List<DEFECT_RESP>();

                int dftregForResp = 0;
                int decregForResp = 0;
                int recpenForResp = 0;

                for (int i = 0; i < tmpDefectResp.Count; i++)
                {
                    DEFECT_RESP tmp = new DEFECT_RESP();
                    List<TB_R0_VEH_DEFECT_H> tmpDefects1 = new List<TB_R0_VEH_DEFECT_H>();
                    List<TB_R0_VEH_DEFECT_H> tmpDefects2 = new List<TB_R0_VEH_DEFECT_H>();
                    tmp.respname = tmpDefectResp[i].DEFECT_RESP_SHOP_NAME;
                    tmpDefects1 = tmpDefectsFINAL.Where(X => X.DEFECT_RESP_SHOP == tmp.respname).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();
                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    defResp.Add(tmp);

                    dftregForResp = dftregForResp + tmp.defectsRegistered;
                    decregForResp = decregForResp + tmp.declarationRegistered;
                    recpenForResp = recpenForResp + tmp.reconfirmPending;
                }

                DEFECT_RESP tmpTotalForResp = new DEFECT_RESP();
                tmpTotalForResp.respname = "TOTAL";
                tmpTotalForResp.defectsRegistered = dftregForResp;
                tmpTotalForResp.declarationRegistered = decregForResp;
                tmpTotalForResp.reconfirmPending = recpenForResp;
                tmpTotalForResp.closed = dftregForResp + decregForResp - recpenForResp;
                defResp.Add(tmpTotalForResp);

                op.defectRespSummary = defResp;

                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                whereCondition = " WHERE LINE_NAME NOT LIKE '%Manufacturing%' and PK_ID_PLANT=" + Plantid + " and PK_ID_DIVISION =" + divid + " order by DISPLAY_SEQUENCE";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
                if (rc < 0)
                {

                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                DataTable tmpDefectsForLine = new DataTable();
                string SqlQuery = @"SELECT VDH.PK_ID,ISNULL(VDH.PK_ID_CHEKITEM_GR_ABR_CON,0)PK_ID_CHEKITEM_GR_ABR_CON,ISNULL(VDH.PK_ID_SPEC_CHECK_ITEM_MAP,0)PK_ID_SPEC_CHECK_ITEM_MAP,
                                    ISNULL(VDH.PK_ID_SELECTED_SPEC_CON,0)PK_ID_SELECTED_SPEC_CON,ISNULL(VDH.PK_ID_VEHICLE,0)PK_ID_VEHICLE,
                                    ISNULL(VDH.PK_ID_PROCESS,0)PK_ID_PROCESS,ISNULL(PM.PROCESS_NAME,'')PROCESS_NAME,ISNULL(LM.LINE_NAME,'') LINE_NAME ,
                                    ISNULL(VDH.DEFECT_NO,'')DEFECT_NO,ISNULL(VDH.DECLARATION_TYPE,0)DECLARATION_TYPE,ISNULL(VDH.DEFECT_SOURCE,0)DEFECT_SOURCE,
                                    ISNULL(VDH.VEHICLE_AREA,'')VEHICLE_AREA,ISNULL(VDH.INSPECTION_CHECK_ITEM,'')INSPECTION_CHECK_ITEM,
                                    ISNULL(VDH.ABNORMILITY_CONDITION,'')ABNORMILITY_CONDITION,ISNULL(VDH.ACTUAL_VALUE,0)ACTUAL_VALUE,
                                    ISNULL(VDH.DEFECT_PHOTO_PATH,'')DEFECT_PHOTO_PATH,ISNULL(VDH.DEFECT_RANK,'')DEFECT_RANK,
                                    ISNULL(VDH.DEFECT_PROIRITY,'')DEFECT_PROIRITY,ISNULL(VDH.DEFECT_RESP_SHOP,'')DEFECT_RESP_SHOP,
                                    ISNULL(VDH.DEFECT_CATAGORY,'')DEFECT_CATAGORY,ISNULL(VDH.DEFECT_DESCRIPTION,'')DEFECT_DESCRIPTION,ISNULL(VDH.INSPECTION_DEPT,'')INSPECTION_DEPT,
                                    ISNULL(VDH.PROCESS_CD,'')PROCESS_CD,ISNULL(VDH.IS_CLOSED,0)IS_CLOSED,ISNULL(VDH.CREATED_BY,'')CREATED_BY,
                                    ISNULL(VDH.CREATED_DATE,'')CREATED_DATE,ISNULL(VDH.UPDATE_BY,'')UPDATE_BY,ISNULL(VDH.UPDATE_DATE,'')UPDATE_DATE,
                                    ISNULL(VDH.PK_ID_AREA,0)PK_ID_AREA,ISNULL(VDH.VEHICLE_ENTRY,0)VEHICLE_ENTRY,VDH.IS_REOCCURED,
                                    ISNULL(VDH.PK_ID_REASON,0)PK_ID_REASON,ISNULL(RQ.STANDARD_CONDITION,'')STANDARD_CONDITION FROM TB_R0_VEH_DEFECT_H VDH
                                    LEFT JOIN TB_M_REASON_QHOLD RQ ON VDH.PK_ID_QHOLD_NO = RQ.PK_ID
                                    LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                    LEFT JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE Where PK_ID_VEHICLE = '" + tmpVehicle.PK_ID + "' and IS_REOCCURED = 0" + " and VDH.PK_ID_DIVISION =" + divid;
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpDefectsForLine);
                if (rc < 0)
                {

                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                List<VEH_DEFECT> vehDefectList = new List<VEH_DEFECT>();

                if (tmpDefectsForLine.Rows != null && tmpDefectsForLine.Rows.Count > 0)
                {
                    foreach (DataRow row in tmpDefectsForLine.Rows)
                    {
                        VEH_DEFECT tmpkt = new VEH_DEFECT();
                        tmpkt.PK_ID = (decimal)row["PK_ID"];
                        tmpkt.PK_ID_CHEKITEM_GR_ABR_CON = (decimal)row["PK_ID_CHEKITEM_GR_ABR_CON"];
                        tmpkt.PK_ID_SPEC_CHECK_ITEM_MAP = (decimal)row["PK_ID_SPEC_CHECK_ITEM_MAP"];
                        tmpkt.PK_ID_SELECTED_SPEC_CON = (decimal)row["PK_ID_SELECTED_SPEC_CON"];
                        tmpkt.PK_ID_VEHICLE = (decimal)row["PK_ID_VEHICLE"];
                        tmpkt.PK_ID_PROCESS = (decimal)row["PK_ID_PROCESS"];
                        tmpkt.PROCESS_NAME = row["PROCESS_NAME"].ToString();
                        tmpkt.LINE_NAME = row["LINE_NAME"].ToString();
                        tmpkt.DEFECT_NO = row["DEFECT_NO"].ToString();
                        tmpkt.DECLARATION_TYPE = (decimal)row["DECLARATION_TYPE"];
                        tmpkt.DEFECT_SOURCE = (decimal)row["DEFECT_SOURCE"];
                        tmpkt.VEHICLE_AREA = row["VEHICLE_AREA"].ToString();
                        tmpkt.INSPECTION_CHECK_ITEM = row["INSPECTION_CHECK_ITEM"].ToString();
                        tmpkt.ABNORMILITY_CONDITION = row["ABNORMILITY_CONDITION"].ToString();
                        tmpkt.ACTUAL_VALUE = row["ACTUAL_VALUE"].ToString();
                        tmpkt.DEFECT_PHOTO_PATH = row["DEFECT_PHOTO_PATH"].ToString();
                        tmpkt.DEFECT_RANK = row["DEFECT_RANK"].ToString();
                        tmpkt.DEFECT_PROIRITY = row["DEFECT_PROIRITY"].ToString();
                        tmpkt.DEFECT_RESP_SHOP = row["DEFECT_RESP_SHOP"].ToString();
                        tmpkt.DEFECT_CATAGORY = row["DEFECT_CATAGORY"].ToString();
                        tmpkt.DEFECT_DESCRIPTION = row["DEFECT_DESCRIPTION"].ToString();
                        tmpkt.INSPECTION_DEPT = row["INSPECTION_DEPT"].ToString();
                        tmpkt.PROCESS_CD = row["PROCESS_CD"].ToString();
                        tmpkt.IS_CLOSED = (bool)row["IS_CLOSED"];
                        tmpkt.CREATED_BY = row["CREATED_BY"].ToString();
                        tmpkt.CREATED_DATE = Convert.ToDateTime(row["CREATED_DATE"]);
                        tmpkt.UPDATE_BY = row["UPDATE_BY"].ToString();
                        tmpkt.UPDATE_DATE = Convert.ToDateTime(row["UPDATE_DATE"]);
                        tmpkt.PK_ID_AREA = (decimal)row["PK_ID_AREA"];
                        tmpkt.VEHICLE_ENTRY = (decimal)row["VEHICLE_ENTRY"];
                        tmpkt.IS_REOCCURED = (bool)row["IS_REOCCURED"];
                        tmpkt.PK_ID_REASON = (decimal)row["PK_ID_REASON"];
                        vehDefectList.Add(tmpkt);
                    }
                }

                op.vehDefect = vehDefectList;

                List<VEH_DEFECT> tmpDefectsFINAL1 = new List<VEH_DEFECT>();
                foreach (var item in op.vehDefect)
                {
                    var result = descions.Any(x => x.REINSPECTION_DECISION == "Not a Defect" && x.PK_ID_VEH_DEFECT == item.PK_ID);
                    if (!result)
                    {
                        tmpDefectsFINAL1.Add(item);
                    }
                }

                List<LINE_MASTER> line = new List<LINE_MASTER>();

                int dftregForLine = 0;
                int decregForLine = 0;
                int recpenForLine = 0;

                for (int i = 0; i < tmpLine.Count; i++)
                {
                    LINE_MASTER tmp = new LINE_MASTER();
                    List<VEH_DEFECT> tmpDefects1 = new List<VEH_DEFECT>();
                    List<VEH_DEFECT> tmpDefects2 = new List<VEH_DEFECT>();
                    tmp.linename = tmpLine[i].LINE_NAME;
                    tmpDefects1 = tmpDefectsFINAL1.Where(X => X.LINE_NAME == tmp.linename).ToList();
                    tmpDefects2 = tmpDefects1.Where(x => TotalDefects.Contains(x.DECLARATION_TYPE)).ToList();
                    tmp.defectsRegistered = tmpDefects1.Count(x => DefectsRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.declarationRegistered = tmpDefects1.Count(x => DeclarationRegistered.Contains(x.DECLARATION_TYPE));
                    tmp.reconfirmPending = tmpDefects2.Count(x => x.IS_CLOSED == false);
                    line.Add(tmp);

                    dftregForLine = dftregForLine + tmp.defectsRegistered;
                    decregForLine = decregForLine + tmp.declarationRegistered;
                    recpenForLine = recpenForLine + tmp.reconfirmPending;
                }

                LINE_MASTER tmpTotalForLine = new LINE_MASTER();
                tmpTotalForLine.linename = "TOTAL";
                tmpTotalForLine.defectsRegistered = dftregForLine;
                tmpTotalForLine.declarationRegistered = decregForLine;
                tmpTotalForLine.reconfirmPending = recpenForLine;
                tmpTotalForLine.closed = dftregForLine + decregForLine - recpenForLine;
                line.Add(tmpTotalForLine);

                op.lineMasterSummary = line;

                //List<int> selectedLine = new List<int>(){ 7, 14, 6, 13, 10, 11, 15, 3, 12 };
                //List<int> selectedLine = new List<int>() { 7, 14, 19, 21, 10, 20, 23 };

                //List<int> selectedLine = new List<int>() { 7, 12, 6, 13, 10, 18, 3,19 };
                //List<int> selectedLine = new List<int>() { _trimInspectionValue, _repairOfflineId, _functionInspectionValue, _finalInspectionValue, _kakuInspectionValue, _miniInspectionValue, _csInspectionValue, _onlineInspectionValue };
                /* if (ip.isExportVehicle)
                 {
                     selectedLine.Insert(4, 17);
                 }*/

                //List<int> selectedLine = new List<int>();
                List<int> selectedLineQG = new List<int>();
                List<TB_M_LINE_MASTER> tmpLinedetails = new List<TB_M_LINE_MASTER>();
                whereCondition = ip.requiredLines != null && ip.requiredLines.Length > 0 ? "WHERE PK_ID>0 AND PK_ID_PLANT=" + Plantid + " AND PK_ID IN (" + string.Join(",", ip.requiredLines) + ")" : "WHERE PK_ID > 0 AND PK_ID_PLANT = " + Plantid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinedetails);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                //List<TB_M_LINE_MASTER> tmpLineheader = new List<TB_M_LINE_MASTER>();
                //whereCondition = ip.requiredLines != null && ip.requiredLines.Length > 0 && divid != ip.QIDivisionId ? "WHERE PK_ID_DIVISION= " + divid + " AND PK_ID_PLANT=" + Plantid + " AND PK_ID IN (" + string.Join(",", ip.requiredLines) + ") order by DISPLAY_SEQUENCE" :
                //                "WHERE PK_ID_DIVISION= " + divid + " AND PK_ID_PLANT=" + Plantid + " order by DISPLAY_SEQUENCE";
                //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineheader);
                //if (rc < 0)
                //{
                //    log.Error("Error: " + errorMessage);
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}
                selectedLineQG.AddRange(tmpLinedetails.Select(l => (int)l.PK_ID));
                //var headerIds = new HashSet<decimal>(tmpLineheader.Select(h => h.PK_ID));
                //var settingValues = ip.lineSettings.Values.Select(Convert.ToDecimal).ToList();

                //bool isQILine = settingValues.Any(val => headerIds.Contains(val));

                //if (isQILine)
                //{
                //    selectedLine.AddRange(ip.lineSettings.Values.Where(v => v != _ppoInspectionValue));

                //    if (ip.isExportVehicle)
                //        selectedLine.Insert(4, _ppoInspectionValue);
                //}
                //else
                //{
                //    selectedLine.AddRange(tmpLineheader.Select(l => (int)l.PK_ID));
                //}
                //List<COMPLETIONDATA> tmpprocessstatuslist = new List<COMPLETIONDATA>();
                for (var i = 0; i < selectedLineQG.Count; i++)
                {
                    //int Index = selectedLine.IndexOf(selectedLineQG[i]);
                    decimal Divid = tmpLinedetails.Where(x => x.PK_ID == (decimal)selectedLineQG[i]).Select(x => x.PK_ID_DIVISION).FirstOrDefault();
                    DataTable oData = new DataTable();
                    string strQuery = @"DECLARE @LINE_ENTERED VARCHAR(20)
                                        DECLARE @PENDING_PROCESS_COUNT VARCHAR(20)
                                        DECLARE @MANDATORY_PENDING_PROCESS_COUNT VARCHAR(20)
                                        DECLARE @NONMANDATORY_PENDING_PROCESS_COUNT VARCHAR(20)
                                        DECLARE @PENDING_DEFECT_COUNT VARCHAR(20)
                                        DECLARE @BYPASS_COUNT VARCHAR(20)
                                        DECLARE @ENTRY_STATUS VARCHAR(20)
                                        DECLARE @QGPENDING_PROCESS VARCHAR(20)
                                        DECLARE @VIN VARCHAR(20)
                                        DECLARE @LineId INT
                                        DECLARE @EntryCount numeric(18,0)
                                        DECLARE @PK_ID_VEHICLE numeric(18, 0)
                                        DECLARE @Divid INT                                        
										DECLARE @QGLINENDSCAN bit
                                        SET @VIN = '" + ip.vinNo + @"'
                                        SET @PENDING_PROCESS_COUNT = 0
                                        SET @LineId = " + selectedLineQG[i] + @"
                                        SET @Divid = " + Divid + @"
                                        
                                        select* into #TEMP_R0_VEHICLE FROM TB_R0_VEHICLE WHERE VIN = @VIN
                                        select TOP 1 @PK_ID_VEHICLE = PK_ID FROM #TEMP_R0_VEHICLE
                                        select *into #TEMP_R0_VEH_PR_SCAN_HIST FROM TB_R0_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE
                                        select* into #TEMP_R0_VEH_DEFECT_H FROM TB_R0_VEH_DEFECT_H WHERE PK_ID_VEHICLE = @PK_ID_VEHICLE

                                        SELECT TOP 1 @EntryCount = ENTRY_COUNT FROM TB_R0_VEH_ENTRY_COUNT WHERE PK_ID_VEHICLE in (select PK_ID FROM #TEMP_R0_VEHICLE WHERE VIN = @VIN) and PK_ID_LINE = @LineId
										SELECT @QGLINENDSCAN = 
										CASE 
											WHEN @Divid = 2 THEN 0 
											WHEN EXISTS (
												SELECT 1 
												FROM #TEMP_R0_VEH_PR_SCAN_HIST 
												WHERE PK_ID_LINE = @LineId 
												  AND PK_ID_PROCESS = 0 
												  AND SCAN_TYPE = 'LINE END'
											) 
											THEN 1 
											ELSE 0 
										END;
                                        IF  @Divid <> 2 AND @QGLINENDSCAN=0
										BEGIN
											SET @EntryCount=0
										END
                                        SET @PENDING_PROCESS_COUNT = '---'
                                        SET @PENDING_DEFECT_COUNT = '---'
                                        SET @BYPASS_COUNT = '---'

                                        DECLARE @LINEMAND INT
                                        SELECT @LINEMAND = IS_MANDATORY FROM TB_M_LINE_MASTER WHERE PK_ID = @LineId

                                        IF ISNULL(@EntryCount,0) > 0  --OR @Divid<>2
                                        BEGIN

                                        SELECT PM.PROCESS_NAME,VEH_DEFECT_STATUS.DEFECT_COUNT,
                                        CASE ISNULL(VEH_STATUS.ACTION_INITIATED,-1)WHEN -1 THEN -1 ELSE 0 END AS VEH_ENTRY_STATUS,
                                        CASE ISNULL(VEH_STATUS.ACTION_INITIATED,-1) WHEN -1 THEN -1 ELSE 
                                        CASE ISNULL(VEH_STATUS.PK_ID, -1) WHEN -1 THEN 0 ELSE -1 END
                                        END AS PROCESS_STATUS, BYPASS_STATUS.BypassCount INTO #TEMP
                                        FROM TB_M_PROCESS_MASTER PM
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 ACTION_INITIATED,VDH.PK_ID FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                        LEFT JOIN #TEMP_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 0
                                        where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                        ORDER BY SCANNED_DATE DESC
                                        )VEH_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 ACTION_INITIATED FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID 
                                        )VEH_ENTRY_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT COUNT(*) DEFECT_COUNT FROM #TEMP_R0_VEH_DEFECT_H VDH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                        JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
										WHERE PRM.PK_ID_LINE = @LineId
                                        AND RV.VIN = @VIN AND VDH.DECLARATION_TYPE in (1,2,3,4,7,9) AND VDH.PK_ID_PROCESS = PRM.PK_ID AND VDH.IS_REOCCURED = 0 AND VDH.IS_CLOSED = 0
                                        )VEH_DEFECT_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 UPDATE_ON FROM #TEMP_R0_VEHICLE WHERE VIN = @VIN
                                        )VEH_DETAILS
                                        OUTER APPLY(
                                        SELECT COUNT(*) AS BypassCount
                                        FROM TB_R0_VEH_DEFECT_D VDD
                                        JOIN TB_R0_VEH_DEFECT_H VDH ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                        JOIN TB_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'
                                        AND RV.VIN = @VIN
                                        AND VDH.PK_ID_PROCESS = PM.PK_ID
                                        AND VDH.DECLARATION_TYPE IN (5, 6)
                                        AND VDH.IS_CLOSED = 1
                                        )BYPASS_STATUS
                                        WHERE PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND IS_MANDATORY = 1 AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1
                                        
                                                                                --------------------------
										SELECT PM.PROCESS_NAME,VEH_DEFECT_STATUS.DEFECT_COUNT,
                                        CASE ISNULL(VEH_STATUS.ACTION_INITIATED,-1)WHEN -1 THEN -1 ELSE 0 END AS VEH_ENTRY_STATUS,
                                        CASE ISNULL(VEH_STATUS.ACTION_INITIATED,-1) WHEN -1 THEN -1 ELSE 
                                        CASE ISNULL(VEH_STATUS.PK_ID, -1) WHEN -1 THEN 0 ELSE -1 END
                                        END AS PROCESS_STATUS, BYPASS_STATUS.BypassCount INTO #TEMP1
                                        FROM TB_M_PROCESS_MASTER PM
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 ACTION_INITIATED,VDH.PK_ID FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                        LEFT JOIN #TEMP_R0_VEH_DEFECT_H VDH ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS AND VDH.PK_ID_VEHICLE = RV.PK_ID AND VDH.DECLARATION_TYPE IN (5,6) AND VDH.IS_CLOSED = 0
                                        where RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                        ORDER BY SCANNED_DATE DESC
                                        )VEH_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 ACTION_INITIATED FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE AND RV.VIN = @VIN AND VSH.PK_ID_PROCESS = PM.PK_ID 
                                        )VEH_ENTRY_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT COUNT(*) DEFECT_COUNT FROM #TEMP_R0_VEH_DEFECT_H VDH
                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                        JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
										WHERE PRM.PK_ID_LINE = @LineId
                                        AND RV.VIN = @VIN AND VDH.DECLARATION_TYPE in (1,2,3,4,7,9) AND VDH.PK_ID_PROCESS = PRM.PK_ID AND VDH.IS_REOCCURED = 0 AND VDH.IS_CLOSED = 0 
                                        )VEH_DEFECT_STATUS
                                        OUTER APPLY
                                        (
                                        SELECT TOP 1 UPDATE_ON FROM #TEMP_R0_VEHICLE WHERE VIN = @VIN
                                        )VEH_DETAILS
                                        OUTER APPLY (
                                        SELECT CASE 
                                        WHEN EXISTS (
                                        SELECT 1
                                        FROM TB_R0_VEH_DEFECT_D VDD
                                        JOIN TB_R0_VEH_DEFECT_H VDH ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                        JOIN TB_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)'and VDD.PK_ID_LINE = @LineId
                                        AND RV.VIN = @VIN                 
                                        AND VDH.DECLARATION_TYPE IN (5, 6)
                                        AND VDH.IS_CLOSED = 1 
                                        ) THEN 1
                                        ELSE 0
                                        END AS BypassCount
                                        )BYPASS_STATUS
                                        WHERE PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND IS_MANDATORY = 1 AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1

                                        SELECT PM.PROCESS_NAME,
                                                    VEH_DEFECT_STATUS.DEFECT_COUNT,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 0 
                                                    END AS VEH_ENTRY_STATUS,
                                                    CASE ISNULL(VEH_STATUS.ACTION_INITIATED, -1)
                                                        WHEN -1 THEN -1
                                                        ELSE 
                                                            CASE ISNULL(VEH_STATUS.PK_ID, -1) 
                                                                WHEN -1 THEN 0 
                                                                ELSE -1 
                                                            END
                                                    END AS PROCESS_STATUS, 
                                                    BYPASS_STATUS.BypassCount 
                                            INTO #TEMP2
                                            FROM TB_M_PROCESS_MASTER PM
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED, VDH.PK_ID 
                                                FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                                JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE  
                                                LEFT JOIN #TEMP_R0_VEH_DEFECT_H VDH 
                                                    ON VDH.PK_ID_PROCESS = VSH.PK_ID_PROCESS 
                                                    AND VDH.PK_ID_VEHICLE = RV.PK_ID 
                                                    AND VDH.DECLARATION_TYPE IN (5,6) 
                                                    AND VDH.IS_CLOSED = 0
                                                WHERE RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID 
                                                    AND ((@Divid=2 AND ACTION_INITIATED = 1) OR (@Divid<>2 AND ACTION_INITIATED IN (0,1)))
                                                ORDER BY SCANNED_DATE DESC
                                            ) VEH_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 ACTION_INITIATED 
                                                FROM #TEMP_R0_VEH_PR_SCAN_HIST VSH
                                                JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VSH.PK_ID_VEHICLE 
                                                    AND RV.VIN = @VIN 
                                                    AND VSH.PK_ID_PROCESS = PM.PK_ID													
                                            ) VEH_ENTRY_STATUS
                                            OUTER APPLY (
                                                SELECT COUNT(*) DEFECT_COUNT 
                                                FROM #TEMP_R0_VEH_DEFECT_H VDH
                                                JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE 
                                                JOIN TB_M_PROCESS_MASTER PRM ON PRM.PK_ID = VDH.PK_ID_PROCESS
												WHERE PRM.PK_ID_LINE = @LineId
                                                    AND RV.VIN = @VIN 
                                                    AND VDH.DECLARATION_TYPE IN (1,2,3,4,7,9) 
                                                    AND VDH.PK_ID_PROCESS = PRM.PK_ID 
                                                    AND VDH.IS_REOCCURED = 0 
                                                    AND VDH.IS_CLOSED = 0
                                            ) VEH_DEFECT_STATUS
                                            OUTER APPLY (
                                                SELECT TOP 1 UPDATE_ON 
                                                FROM #TEMP_R0_VEHICLE 
                                                WHERE VIN = @VIN
                                            ) VEH_DETAILS
                                            OUTER APPLY (
                                                SELECT CASE 
                                                    WHEN EXISTS (
                                                        SELECT 1
                                                        FROM TB_R0_VEH_DEFECT_D VDD
                                                        JOIN #TEMP_R0_VEH_DEFECT_H VDH 
                                                            ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                                        JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                                        WHERE VDD.REINSPECTION_DECISION = 'RE-INSPECTION COMPLETE (BYPASS)' 
                                                            AND VDD.PK_ID_LINE = @LineId
                                                            AND RV.VIN = @VIN                  
                                                            AND VDH.DECLARATION_TYPE IN (5, 6)
                                                            AND VDH.IS_CLOSED = 1
                                                    ) THEN 1
                                                    ELSE 0
                                                END AS BypassCount
                                            ) BYPASS_STATUS
                                            WHERE PK_ID_LINE = @LineId 
                                                AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) 
                                                AND IS_MANDATORY = 0 AND PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_ACTIVE=1
										--------------------------
                                        --DECLARE @QGPROCESSCOUNT INT =0
	                                       -- IF @Divid <>2
	                                       -- BEGIN
	                                       --     Select @QGPROCESSCOUNT=COUNT(*) FROM TB_M_PROCESS_MASTER PM
	                                       --     OUTER APPLY(
		                                      --  SELECT TOP 1 UPDATE_ON 
			                                     --   FROM TB_R0_VEHICLE 
			                                     --   WHERE VIN = @VIN
	                                       --     )VEH_DETAILS
	                                       --     WHERE PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND PM.PROCESS_CATEGORY <> 'Manufacturing Process'
	                                       -- END
                                        SET @PENDING_PROCESS_COUNT = '---'
                                        IF EXISTS(SELECT 1 FROM #TEMP WHERE VEH_ENTRY_STATUS = 0)
                                        BEGIN
                                        SET @PENDING_PROCESS_COUNT = 'O'
                                        IF EXISTS(SELECT 1 FROM #TEMP WHERE PROCESS_STATUS = -1)
                                        BEGIN
                                        --IF @QGPROCESSCOUNT=0 
			                            --BEGIN
				                            SELECT @PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
				                            FROM #TEMP 
				                            WHERE PROCESS_STATUS = -1
			                            --END
			                            --ELSE 
			                            --BEGIN
				                           -- SELECT @PENDING_PROCESS_COUNT = CAST((@QGPROCESSCOUNT-COUNT(*)) AS VARCHAR(20)) 
				                           -- FROM #TEMP 
				                           -- WHERE PROCESS_STATUS = 0
			                            --END
                                        END
                                        END

                                         --DECLARE @QGPROCESSMANDATORYCOUNT INT =0
	                                        --IF @Divid <>2
	                                        --BEGIN
	                                        --    Select @QGPROCESSMANDATORYCOUNT=COUNT(*) FROM TB_M_PROCESS_MASTER PM
	                                        --    OUTER APPLY(
		                                       -- SELECT TOP 1 UPDATE_ON 
			                                      --  FROM TB_R0_VEHICLE 
			                                      --  WHERE VIN = @VIN
	                                        --    )VEH_DETAILS
	                                        --    WHERE PM.PK_ID_LINE = @LineId AND PM.CREATED_DATE < ISNULL(VEH_DETAILS.UPDATE_ON , GETDATE()) AND PM.PROCESS_CATEGORY <> 'Manufacturing Process' AND PM.IS_MANDATORY=1
	                                        --END

                                        SET @MANDATORY_PENDING_PROCESS_COUNT = '---'
                                        IF EXISTS(SELECT 1 FROM #TEMP1 WHERE VEH_ENTRY_STATUS = 0)
                                        BEGIN
                                        SET @MANDATORY_PENDING_PROCESS_COUNT = 'O'
                                        IF EXISTS(SELECT 1 FROM #TEMP1 WHERE PROCESS_STATUS = -1)
                                        BEGIN
                                          --IF @QGPROCESSMANDATORYCOUNT=0 
			                                       -- BEGIN
				                                        SELECT @MANDATORY_PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
				                                        FROM #TEMP1
				                                        WHERE PROCESS_STATUS = -1
			                                        --END
			                                        --ELSE 
			                                        --BEGIN
				                                       -- SELECT @MANDATORY_PENDING_PROCESS_COUNT = CAST((@QGPROCESSMANDATORYCOUNT-COUNT(*)) AS VARCHAR(20)) 
				                                       -- FROM #TEMP1 
				                                       -- WHERE PROCESS_STATUS = 0
			                                        --END
                                        END
                                        END
                                        IF EXISTS(SELECT 1 FROM #TEMP2 WHERE PROCESS_STATUS = -1)
                                            BEGIN
                                                SELECT @NONMANDATORY_PENDING_PROCESS_COUNT = CAST(COUNT(*) AS VARCHAR(20)) 
                                                FROM #TEMP2 
                                                WHERE PROCESS_STATUS = -1
                                            END
                                            ELSE
                                            BEGIN
                                                SET @NONMANDATORY_PENDING_PROCESS_COUNT = '---'
                                            END
                                        IF @LINEMAND = 1 
                                        BEGIN
                                        SET @PENDING_DEFECT_COUNT = '---'
                                        IF EXISTS(SELECT 1 FROM #TEMP WHERE VEH_ENTRY_STATUS = 0)
                                        BEGIN
                                        SET @PENDING_DEFECT_COUNT = 'O'
                                        IF EXISTS(SELECT 1 FROM #TEMP WHERE DEFECT_COUNT > 0)
                                        BEGIN
                                        SELECT @PENDING_DEFECT_COUNT = CAST(DEFECT_COUNT AS VARCHAR(20)) FROM #TEMP WHERE DEFECT_COUNT > 0
                                        END
                                        END
                                        END
                                        ELSE 
                                        BEGIN
                                        SET @PENDING_DEFECT_COUNT = '---'
                                        IF EXISTS(SELECT 1 FROM #TEMP WHERE DEFECT_COUNT > 0)
                                        BEGIN
                                        SELECT @PENDING_DEFECT_COUNT = CAST(DEFECT_COUNT AS VARCHAR(20)) FROM #TEMP WHERE DEFECT_COUNT > 0
                                        END
                                        END

                                        IF EXISTS(SELECT 1 FROM #TEMP)
                                        BEGIN
                                        SELECT TOP 1 @BYPASS_COUNT = CAST(BypassCount AS VARCHAR(20)) FROM #TEMP
                                        END
                                        IF EXISTS (
                                            SELECT 1 FROM #TEMP_R0_VEH_DEFECT_H VDH
                                            JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                            JOIN #TEMP_R0_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                            WHERE VDH.IS_CLOSED = 0 AND VDH.DECLARATION_TYPE IN (8, 11) AND (VDH.IS_REOCCURED IS NULL OR VDH.IS_REOCCURED = 0) AND PM.PK_ID_LINE=@LineId AND RV.VIN = @VIN
                                        )
                                        BEGIN
                                            SET @QGPENDING_PROCESS = 'O';
                                        END
                                        ELSE
                                        BEGIN
                                            SET @QGPENDING_PROCESS = 'X';
                                        END                                            

                                        DROP TABLE #TEMP
                                        DROP TABLE #TEMP1
                                        DROP TABLE #TEMP2
                                        END

                                        DROP TABLE #TEMP_R0_VEHICLE
                                        DROP TABLE #TEMP_R0_VEH_PR_SCAN_HIST
                                        DROP TABLE #TEMP_R0_VEH_DEFECT_H
 
                                        SELECT @PENDING_PROCESS_COUNT PENDING_PROCESS_COUNT,@PENDING_DEFECT_COUNT PENDING_DEFECT_COUNT, @BYPASS_COUNT AS BYPASS_COUNT, @MANDATORY_PENDING_PROCESS_COUNT AS MANDATORY_PENDING_PROCESS_COUNT,@NONMANDATORY_PENDING_PROCESS_COUNT AS NONMANDATORY_PENDING_PROCESS_COUNT,@QGPENDING_PROCESS AS QGPENDING_PROCESS";
                    //if (Index != -1)
                    //{
                        rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnValue = rc;
                            op.returnMessage = errorMessage;
                            return rc;
                        }
                        if (oData.Rows != null && oData.Rows.Count > 0)
                        {
                            if (selectedLineQG[i] == 10)
                            {
                                COMPLETIONDATA tmpkt = new COMPLETIONDATA();
                                tmpkt.LINEID = selectedLineQG[i];
                                tmpkt.PENDING_PROCESS_COUNT = "O";
                                tmpkt.PENDING_DEFECT_COUNT = "O";
                                tmpkt.BYPASS_COUNT = "-";
                                //tmpprocessstatuslist.Add(tmpkt);
                                op.ProcessStatus.Add(tmpkt);
                            }
                            else
                            {
                                COMPLETIONDATA tmpkt = new COMPLETIONDATA();
                                tmpkt.LINEID = selectedLineQG[i];
                                tmpkt.PENDING_PROCESS_COUNT = oData.Rows[0]["PENDING_PROCESS_COUNT"].ToString();
                                tmpkt.PENDING_DEFECT_COUNT = oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString();
                                tmpkt.BYPASS_COUNT = oData.Rows[0]["BYPASS_COUNT"].ToString();
                                tmpkt.MANDATORY_PENDING_PROCESS_COUNT = oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString();
                                tmpkt.NONMANDATORY_PENDING_PROCESS_COUNT = oData.Rows[0]["NONMANDATORY_PENDING_PROCESS_COUNT"].ToString();
                                //tmpprocessstatuslist.Add(tmpkt);
                                op.ProcessStatus.Add(tmpkt);
                            }
                        }
                        DiviOpenDefectsData diviOpenDefectsData = new DiviOpenDefectsData();
                        diviOpenDefectsData.DivisionId = (int)Divid;
                        diviOpenDefectsData.IS_OPEN_DEFECTS =  Opendefects(oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString()) || Opendefects(oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString()) || oData.Rows[0]["QGPENDING_PROCESS"].ToString() == "O";
                        op.OPEN_DEFECTS.Add(diviOpenDefectsData);

                    //}
                    //else
                    //{
                    //    rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
                    //    if (rc < 0)
                    //    {
                    //        log.Error("Error: " + errorMessage);
                    //        op.returnValue = rc;
                    //        op.returnMessage = errorMessage;
                    //        return rc;
                    //    }
                    //    DiviOpenDefectsData diviOpenDefectsData = new DiviOpenDefectsData();
                    //    diviOpenDefectsData.DivisionId = (int)Divid;
                    //    diviOpenDefectsData.IS_OPEN_DEFECTS =  Opendefects(oData.Rows[0]["PENDING_DEFECT_COUNT"].ToString()) || Opendefects(oData.Rows[0]["MANDATORY_PENDING_PROCESS_COUNT"].ToString()) || oData.Rows[0]["QGPENDING_PROCESS"].ToString() == "O";
                    //    op.OPEN_DEFECTS.Add(diviOpenDefectsData);
                    //}
                }

                //foreach (var lineId in selectedLine)
                //{
                //    var data = tmpprocessstatuslist.FirstOrDefault(x => x.LINEID == lineId);
                //    if (data != null)
                //    {
                //        op.ProcessStatus.Add(data);
                //    }
                //}

            }

            return rc;
        }
    }
}
