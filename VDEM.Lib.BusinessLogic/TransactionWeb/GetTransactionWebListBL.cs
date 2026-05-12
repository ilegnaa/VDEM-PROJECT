using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Threading.Tasks;
using System.IO;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionWebListBL : BusinessLogicBC
    {
        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        public GetTransactionWebListBL(ref DBConnection dbco)
        {
            dbc = dbco;

        }
        public void Initialize(GetTransactionWebListIP ip)
        {
            _ppoInspectionValue = ip.PPOInspection;
            _finalInspectionValue = ip.FinalInspection;
        }
            /// <summary>
            /// Business logic to fetch TransactionWeb master data based on input
            /// </summary>
            /// <param name="ip"></param>
            /// <param name="op"></param>
            /// <returns>Object containing TransactionWeb master data</returns>
        public int GetTransactionWebList(ref GetTransactionWebListIP ip, ref GetTransactionWebListOP op)
        {
            Initialize(ip);
            if (ip.isVehicleR0)
            {
                int rc = GetTransactionWebListR0(ref ip, ref op);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId+ " AND PK_ID_DIVISION = " + ip.DivisionId;
            string secondCondition = " and PK_ID_VEHICLE = " + ip.vehiclePkId+ " AND PK_ID_DIVISION=" + ip.DivisionId;

            List<TB_R_VEH_PR_SCAN_HIST> tmpScan = new List<TB_R_VEH_PR_SCAN_HIST>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScan);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            /*if (ip.lineIdCheck == "17")*/
            if (ip.lineIdCheck == _ppoInspectionValue.ToString())
            {
                /*var scaneddate = tmpScan.OrderBy(x => x.SCANNED_DATE).FirstOrDefault(x => x.PK_ID_LINE == 17).SCANNED_DATE;*/
                var scaneddate = tmpScan.OrderBy(x => x.SCANNED_DATE).FirstOrDefault(x => x.PK_ID_LINE == _ppoInspectionValue)?.SCANNED_DATE;
                if (scaneddate != null)
                {
                    /*op.isFinalScanned = tmpScan.Any(x => x.PK_ID_LINE != 17 && x.SCANNED_DATE > scaneddate);*/
                    op.isFinalScanned = tmpScan.Any(x => x.PK_ID_LINE != _ppoInspectionValue && x.SCANNED_DATE > scaneddate);
                }
            }
            else 
            {
                op.isFinalScanned = tmpScan.Any(x => x.PK_ID_LINE == _finalInspectionValue);
            }

            if (ip.linePkId == "ALL")
            {
                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                var Condition = " Where PK_ID > 0 ";
                rc = dbc.Select(ref errorMessage, Condition, ref tmpLine);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string lineValues = string.Join(",", tmpLine.Select(b => b.PK_ID).ToArray());

                Condition = "where PK_ID_LINE in ( " + lineValues + " ) and IS_ACTIVE = 1";

                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string processValues = string.Join(",", tmpProcess.Select(b => b.PK_ID).ToArray());

                if (processValues != "")
                {
                    whereCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                    secondCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = 0";
                    secondCondition += " and PK_ID_PROCESS = 0";
                }
            }

            if (ip.linePkId != "ALL")
            {
                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                var Condition = " Where PK_ID_LINE = '" + ip.linePkId + "'";
                rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string values = string.Join(",", tmpProcess.Select(x => x.PK_ID).ToArray());

                if (values != "")
                {
                    whereCondition += " and PK_ID_PROCESS in ( " + values + " )";
                    secondCondition += " and PK_ID_PROCESS in ( " + values + " )";
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = 0";
                    secondCondition += " and PK_ID_PROCESS = 0";
                }
            }

            if (ip.rankName != "ALL")
            {
                whereCondition += " and DEFECT_RANK = '" + ip.rankName + "' ";
                secondCondition += " and DEFECT_RANK = '" + ip.rankName + "' ";
            }

            if (ip.respName != "ALL")
            {
                whereCondition += " and DEFECT_RESP_SHOP = '" + ip.respName + "' ";
                secondCondition += " and DEFECT_RESP_SHOP = '" + ip.respName + "' ";
            }

            if (ip.catName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.catName + "' ";
                secondCondition += " and DEFECT_CATAGORY = '" + ip.catName + "' ";
            }

            if (ip.decisionType == "Closed")
            {
                whereCondition += " and IS_CLOSED = 1";
            }

            if (ip.DefLineReg != "ALL")
            {
                whereCondition += " and DEFECT_NO like '%" + ip.DefLineReg + "%' ";
                secondCondition += " and DEFECT_NO like '%" + ip.DefLineReg + "%' ";
            }

            if (ip.declareType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE = " + ip.declareType;
                secondCondition += " and DECLARATION_TYPE = " + ip.declareType;
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,7,3,4,9) ";
                secondCondition += " and DECLARATION_TYPE in (1,2,7,3,4,9) ";
            }

            if (ip.vehicleEntry != "ALL")
            {
                whereCondition += " and VEHICLE_ENTRY = " + ip.vehicleEntry;
                secondCondition += " and VEHICLE_ENTRY = " + ip.vehicleEntry;
            }

            if (ip.vehicleEntry != "ALL" || ip.declareType != "ALL" || ip.DefLineReg != "ALL" || ip.decisionType != "ALL"
                || ip.respName != "ALL" || ip.rankName != "ALL" || ip.catName != "ALL") 
            {
                whereCondition += " and IS_REOCCURED = 0 ";
                secondCondition += " and IS_REOCCURED = 0 ";
            }

            if (ip.decisionType == "Pending")
            {
                whereCondition += " and IS_CLOSED = 0 or (IS_CLOSED = 1 AND UPDATE_DATE > DateADD(mi, -2, Current_TimeStamp) "+ secondCondition + ") ";
            }

            whereCondition += " ORDER BY CREATED_DATE ASC";

            
            List<TB_R_VEH_DEFECT_H> tmpDefectSummary = new List<TB_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            Parallel.ForEach(tmpDefectSummary, item =>
            {
                string filePath = item.DEFECT_PHOTO_PATH;
                if (filePath != "")
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (syncFile.Exists)
                    {
                        byte[] fileBytes = File.ReadAllBytes(filePath);
                        item.DEFECT_PHOTO_PATH = Convert.ToBase64String(fileBytes);
                    }
                }
            });
            op.defectSummary = tmpDefectSummary;


            string QGdefects = string.Join(",", tmpDefectSummary.Where(x=>x.PK_ID_DEFECT_REF!=0).Select(x => x.PK_ID_DEFECT_REF).ToArray());

            if (!string.IsNullOrEmpty(QGdefects))
            {
                List<TB_R_VEH_DEFECT_H> tmpConverteddefects = new List<TB_R_VEH_DEFECT_H>();
                string condition1 = "Where PK_ID in ("+QGdefects+")";
                rc = dbc.Select(ref errorMessage, condition1, ref tmpConverteddefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var defectSummaryMap = tmpDefectSummary.GroupBy(x => x.PK_ID_DEFECT_REF).ToDictionary(g => g.Key, g => g.First().PK_ID);
                List<TB_R_VEH_DEFECT_D> tmpdefectd = new List<TB_R_VEH_DEFECT_D>();
                whereCondition = "where PK_ID_VEH_DEFECT in ("+ QGdefects + ") ORDER BY PK_ID DESC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectd);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var defectRespShop = tmpdefectd
                .GroupBy(d => d.PK_ID_VEH_DEFECT)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(d => d.PK_ID).First().PK_ID_RESP_SHOP ?? 0  
                );
                List<ConvertedDefects> tmpdefects = new List<ConvertedDefects>();
                op.tmpConverteddefects = tmpConverteddefects
                .Where(item => defectSummaryMap.ContainsKey(item.PK_ID))
                .Select(item => new ConvertedDefects
                {
                    PK_ID = defectSummaryMap[item.PK_ID],  
                    PK_ID_DEFECT_REF = item.PK_ID,
                    CON_DEFECT_NO = item.DEFECT_NO,
                    PK_ID_RESP_SHOP = defectRespShop.ContainsKey(item.PK_ID) ? defectRespShop[item.PK_ID] : 0,
                    PK_ID_DIVISION = item.PK_ID_DIVISION
                })
                .ToList();
                QGdefects = "," + QGdefects;
            }

            string DefectSummaryPKid = string.Join(",", op.defectSummary.Select(x => x.PK_ID).ToList()) + QGdefects;
            List<decimal> SummaryPKid = op.defectSummary.Select(x => x.PK_ID).ToList();

            if (DefectSummaryPKid != "")
            {
                List<TB_R_VEH_DEFECT_D> tmp = new List<TB_R_VEH_DEFECT_D>();
                var tmpCondition = "where PK_ID_VEH_DEFECT in (" + DefectSummaryPKid + ") ORDER BY PK_ID ASC";
                rc = dbc.Select(ref errorMessage, tmpCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (ip.decisionType != "ALL" && ip.decisionType != "Pending" && ip.decisionType != "Closed")
                {
                    foreach (decimal item in SummaryPKid)
                    {
                        var sortedarr = tmp.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                        var lastItem = sortedarr.LastOrDefault(x => x.PK_ID_VEH_DEFECT == item);
                        if (lastItem != null)
                        {
                            if (lastItem.REINSPECTION_DECISION != ip.decisionType)
                            {
                                op.defectSummary.RemoveAll(x => x.PK_ID == item);
                            }
                            else
                            {
                                op.DefectsDetails.AddRange(sortedarr);
                            }
                        }
                        else 
                        {
                            op.defectSummary.RemoveAll(x => x.PK_ID == item);
                        }
                    }
                }
                else
                {
                    op.DefectsDetails = tmp;
                }
            }

            if(ip.isSearchList == true) 
            {
                var filtercheckitem = op.defectSummary.Where(x => x.DECLARATION_TYPE == 1).ToList();

                //Replacing single quotes with double single quotes
                foreach (var item in filtercheckitem)
                {
                    if (item.INSPECTION_CHECK_ITEM != null)
                    {
                        item.INSPECTION_CHECK_ITEM = item.INSPECTION_CHECK_ITEM.Replace("'", "''");
                    }
                }

                string checkitems = string.Join("','", filtercheckitem.Select(b => b.INSPECTION_CHECK_ITEM).Distinct().ToArray());

                List<TB_M_INSP_CHECKITEM> tmpCheckItem = new List<TB_M_INSP_CHECKITEM>();
                whereCondition = "where VEHICLE_INSPECTION_CHECK_ITEM in ( '" + checkitems + "' )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkItemMaster = tmpCheckItem;

                var filterspeCitem = op.defectSummary.Where(x => x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 6).ToList();

                //Replacing single quotes with double single quotes
                foreach (var item in filterspeCitem)
                {
                    if (item.INSPECTION_CHECK_ITEM != null)
                    {
                        item.INSPECTION_CHECK_ITEM = item.INSPECTION_CHECK_ITEM.Replace("'", "''");
                    }
                }

                string specitems = string.Join("','", filterspeCitem.Select(b => b.INSPECTION_CHECK_ITEM).Distinct().ToArray());

                List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                whereCondition = "where SPEC_CHECK_ITEM_NAME in ( '" + specitems + "' )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.specItemMaster = tmpSpecItem;
            }

            foreach (TB_R_VEH_DEFECT_H defect in op.defectSummary)
            {
                if (!string.IsNullOrWhiteSpace(defect.DEFECT_PHOTO_PATH))
                {
                    //System.IO.FileInfo syncFile = new System.IO.FileInfo(defect.DEFECT_PHOTO_PATH);
                    //if (syncFile.Exists)
                    //{
                        PhotoPresent tmpPhoto = new PhotoPresent();
                        tmpPhoto.pkId = defect.PK_ID;
                        tmpPhoto.isPresent = true;
                        op.PhotoPresent.Add(tmpPhoto);
                    //}
                }              
            }

            decimal[] StandardCheck = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection };
            decimal[] StandardSpeck = { (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection };
            decimal[] QholdDeclaration = { (int)Enumerators.VehicleInspection.DeclarationType.QholdDeclaration };

            var filteredArrayCheck = tmpDefectSummary.Where(a => StandardCheck.Contains(a.DECLARATION_TYPE)).ToList();
            var filteredArraySpeck = tmpDefectSummary.Where(a => StandardSpeck.Contains(a.DECLARATION_TYPE)).ToList();
            var filteredArrayQHold = tmpDefectSummary.Where(a => QholdDeclaration.Contains(a.DECLARATION_TYPE)).ToList();
            string filteredArrayCondtion = string.Join(",", tmpDefectSummary.Where(a => StandardSpeck.Contains(a.DECLARATION_TYPE)).ToList().Select(x => x.PK_ID_CONDITION).ToList()); 

            string AbnormalPkid = string.Join(",", filteredArrayCheck.Select(x => x.PK_ID_CHEKITEM_GR_ABR_CON).ToList());
            string SpeconPkid = string.Join(",", filteredArraySpeck.Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList());
            decimal QHoldPkid = filteredArrayQHold.Count>0?filteredArrayQHold[0].PK_ID_QHOLD_NO.Value:0;
            if (SpeconPkid != "")
            {
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                var whrCondition = "where PK_ID in (" + SpeconPkid + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpecMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string Specon = string.Join(",", tmpSpecMap.Select(x => x.PK_ID_STANDARD_SPEC).Distinct().ToList());

                List<TB_M_SPEC_CONDITION> tmpSpec = new List<TB_M_SPEC_CONDITION>();
                whrCondition = "where PK_ID in (" + Specon + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpec);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (filteredArrayCondtion != "") 
                {
                    List<TB_M_SPEC_CONDITION> tmpSpecAb = new List<TB_M_SPEC_CONDITION>();
                    whrCondition = "where PK_ID in (" + filteredArrayCondtion + ")";
                    rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpecAb);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.specAbConditions = tmpSpecAb;
                }

                for (int i = 0; i < tmpSpecMap.Count; i++)
                {
                    StandardCondition tmpstd = new StandardCondition();
                    tmpstd.specConId = tmpSpecMap[i].PK_ID;
                    tmpstd.specConName = tmpSpec.Single(x => x.PK_ID == tmpSpecMap[i].PK_ID_STANDARD_SPEC).SPEC_CONDITION;
                    tmpstd.specConPhoto = tmpSpec.Single(x => x.PK_ID == tmpSpecMap[i].PK_ID_STANDARD_SPEC).PHOTO_PATH;
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpstd.specConPhoto);
                    tmpstd.specConPhoto = Convert.ToBase64String(filebyteArr);
                    op.standardCondition.Add(tmpstd);
                }
            }

            if (AbnormalPkid != "")
            {
                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpabnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                var whrCondition = "where PK_ID in (" + AbnormalPkid + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpabnormal);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var selectedabnormal = tmpabnormal.Where(x => x.IS_QUANTIFY_STANDARD == true).ToList();

                string uomValues = string.Join(",", selectedabnormal.Select(x => x.PK_ID_UOM).Distinct().ToList());

                if (uomValues != "")
                {
                    List<TB_M_UOM_MASTER> tmpUom = new List<TB_M_UOM_MASTER>();
                    whrCondition = "where PK_ID in (" + uomValues + ")";
                    rc = dbc.Select(ref errorMessage, whrCondition, ref tmpUom);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    foreach (TB_M_CHKITEM_GR_ABNORML_CON_MAP item in tmpabnormal)
                    {
                        StandardCondition tmpstd = new StandardCondition();
                        tmpstd.abnormalID = item.PK_ID;
                        if (item.IS_QUANTIFY_STANDARD == true)
                        {
                            var UomName = tmpUom.Single(x => x.PK_ID == item.PK_ID_UOM).UOM_NAME;
                            tmpstd.minMaxValue = item.MIN_TOLERANCE_VALUE.ToString() + " - " + item.MAX_TOLERANCE_VALUE.ToString() + " " + UomName;
                        }
                        op.standardCondition.Add(tmpstd);
                    }
                }
            }

            
                if (QHoldPkid != 0)
                {
                    TB_M_REASON_QHOLD tmpQHold = new TB_M_REASON_QHOLD();
                    var whrCondition = "where PK_ID = " + QHoldPkid;
                    rc = dbc.Select(ref errorMessage, whrCondition, ref tmpQHold);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                        op.reasonQHold = tmpQHold;
                }

            List<TB_R_FAMILY_VEH_DEFECT_H> tmpDefectFamily = new List<TB_R_FAMILY_VEH_DEFECT_H>();
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.familyList = tmpDefectFamily;

            List<TB_M_SPECITEM_FAMILY> tmpSpecFamily = new List<TB_M_SPECITEM_FAMILY>();
            whereCondition = "where SUFFIX_NAME = '" + ip.manSfxCode + "' AND IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specFamilyList = tmpSpecFamily;

            return rc;
        }

        public int GetTransactionWebListR0(ref GetTransactionWebListIP ip, ref GetTransactionWebListOP op)
        {
            whereCondition = "where PK_ID_VEHICLE = " + ip.vehiclePkId+ "AND PK_ID_DIVISION = " + ip.DivisionId;
            string secondCondition = " and PK_ID_VEHICLE = " + ip.vehiclePkId + "AND PK_ID_DIVISION = " + ip.DivisionId;

            if (ip.linePkId == "ALL")
            {
                List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
                var Condition = " Where PK_ID > 0 ";
                rc = dbc.Select(ref errorMessage, Condition, ref tmpLine);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string lineValues = string.Join(",", tmpLine.Select(b => b.PK_ID).ToArray());

                Condition = "where PK_ID_LINE in ( " + lineValues + " ) and IS_ACTIVE = 1";

                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string processValues = string.Join(",", tmpProcess.Select(b => b.PK_ID).ToArray());

                if (processValues != "")
                {
                    whereCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                    secondCondition += " and PK_ID_PROCESS in ( " + processValues + " )";
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = 0";
                    secondCondition += " and PK_ID_PROCESS = 0";
                }
            }

            if (ip.linePkId != "ALL")
            {
                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                var Condition = " Where PK_ID_LINE = '" + ip.linePkId + "'";
                rc = dbc.Select(ref errorMessage, Condition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string values = string.Join(",", tmpProcess.Select(x => x.PK_ID).ToArray());

                if (values != "")
                {
                    whereCondition += " and PK_ID_PROCESS in ( " + values + " )";
                    secondCondition += " and PK_ID_PROCESS in ( " + values + " )";
                }
                else
                {
                    whereCondition += " and PK_ID_PROCESS = 0";
                    secondCondition += " and PK_ID_PROCESS = 0";
                }
            }

            if (ip.rankName != "ALL")
            {
                whereCondition += " and DEFECT_RANK = '" + ip.rankName + "' ";
                secondCondition += " and DEFECT_RANK = '" + ip.rankName + "' ";
            }

            if (ip.respName != "ALL")
            {
                whereCondition += " and DEFECT_RESP_SHOP = '" + ip.respName + "' ";
                secondCondition += " and DEFECT_RESP_SHOP = '" + ip.respName + "' ";
            }

            if (ip.catName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.catName + "' ";
                secondCondition += " and DEFECT_CATAGORY = '" + ip.catName + "' ";
            }

            if (ip.decisionType == "Closed")
            {
                whereCondition += " and IS_CLOSED = 1";
            }

            if (ip.DefLineReg != "ALL")
            {
                whereCondition += " and DEFECT_NO like '%" + ip.DefLineReg + "%' ";
                secondCondition += " and DEFECT_NO like '%" + ip.DefLineReg + "%' ";
            }

            if (ip.declareType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE = " + ip.declareType;
                secondCondition += " and DECLARATION_TYPE = " + ip.declareType;
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,7,3,4,9) ";
                secondCondition += " and DECLARATION_TYPE in (1,2,7,3,4,9) ";
            }

            if (ip.vehicleEntry != "ALL")
            {
                whereCondition += " and VEHICLE_ENTRY = " + ip.vehicleEntry;
                secondCondition += " and VEHICLE_ENTRY = " + ip.vehicleEntry;
            }

            if (ip.vehicleEntry != "ALL" || ip.declareType != "ALL" || ip.DefLineReg != "ALL" || ip.decisionType != "ALL"
                || ip.respName != "ALL" || ip.rankName != "ALL" || ip.catName != "ALL")
            {
                whereCondition += " and IS_REOCCURED = 0 ";
                secondCondition += " and IS_REOCCURED = 0 ";
            }

            if (ip.decisionType == "Pending")
            {
                whereCondition += " and IS_CLOSED = 0 or (IS_CLOSED = 1 AND UPDATE_DATE > DateADD(mi, -2, Current_TimeStamp) " + secondCondition + ") ";
            }

            whereCondition += " ORDER BY CREATED_DATE ASC";


            List<TB_R0_VEH_DEFECT_H> tmpDefectSummary = new List<TB_R0_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            Parallel.ForEach(tmpDefectSummary, item =>
            {
                string filePath = item.DEFECT_PHOTO_PATH;
                if (filePath != "")
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (syncFile.Exists)
                    {
                        byte[] fileBytes = File.ReadAllBytes(filePath);
                        item.DEFECT_PHOTO_PATH = Convert.ToBase64String(fileBytes);
                    }
                }
            });

            var tmpSummary = JsonConvert.SerializeObject(tmpDefectSummary);
            op.defectSummary = JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_H>>(tmpSummary);

            string QGdefects = string.Join(",", tmpDefectSummary.Where(x => x.PK_ID_DEFECT_REF != 0).Select(x => x.PK_ID_DEFECT_REF).ToArray());

            if (!string.IsNullOrEmpty(QGdefects))
            {
                List<TB_R0_VEH_DEFECT_H> tmpConverteddefects = new List<TB_R0_VEH_DEFECT_H>();
                string condition1 = "Where PK_ID in (" + QGdefects + ")";
                rc = dbc.Select(ref errorMessage, condition1, ref tmpConverteddefects);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var defectSummaryMap = tmpDefectSummary.GroupBy(x => x.PK_ID_DEFECT_REF).ToDictionary(g => g.Key, g => g.First().PK_ID);
                List<TB_R0_VEH_DEFECT_D> tmpdefectd = new List<TB_R0_VEH_DEFECT_D>();
                whereCondition = "where PK_ID_VEH_DEFECT in (" + QGdefects + ") ORDER BY PK_ID DESC";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdefectd);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var defectRespShop = tmpdefectd
                .GroupBy(d => d.PK_ID_VEH_DEFECT)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(d => d.PK_ID).First().PK_ID_RESP_SHOP ?? 0
                );
                List<ConvertedDefects> tmpdefects = new List<ConvertedDefects>();
                op.tmpConverteddefects = tmpConverteddefects
                .Where(item => defectSummaryMap.ContainsKey(item.PK_ID))
                .Select(item => new ConvertedDefects
                {
                    PK_ID = defectSummaryMap[item.PK_ID],
                    PK_ID_DEFECT_REF = item.PK_ID,
                    CON_DEFECT_NO = item.DEFECT_NO,
                    PK_ID_RESP_SHOP = defectRespShop.ContainsKey(item.PK_ID) ? defectRespShop[item.PK_ID] : 0,
                    PK_ID_DIVISION = item.PK_ID_DIVISION
                })
                .ToList();
                QGdefects = "," + QGdefects;
            }
            string DefectSummaryPKid = string.Join(",", op.defectSummary.Select(x => x.PK_ID).ToList()) + QGdefects; 
            List<decimal> SummaryPKid = op.defectSummary.Select(x => x.PK_ID).ToList();

            if (DefectSummaryPKid != "")
            {
                List<TB_R0_VEH_DEFECT_D> tmp = new List<TB_R0_VEH_DEFECT_D>();
                var tmpCondition = "where PK_ID_VEH_DEFECT in (" + DefectSummaryPKid + ") ORDER BY PK_ID ASC";
                rc = dbc.Select(ref errorMessage, tmpCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (ip.decisionType != "ALL" && ip.decisionType != "Pending" && ip.decisionType != "Closed")
                {
                    foreach (decimal item in SummaryPKid)
                    {
                        var sortedarr = tmp.Where(x => x.PK_ID_VEH_DEFECT == item).ToList();
                        var lastItem = sortedarr.LastOrDefault(x => x.PK_ID_VEH_DEFECT == item);
                        if (lastItem != null)
                        {
                            if (lastItem.REINSPECTION_DECISION != ip.decisionType)
                            {
                                op.defectSummary.RemoveAll(x => x.PK_ID == item);
                            }
                            else
                            {
                                var tmpSort = JsonConvert.SerializeObject(sortedarr);
                                op.DefectsDetails.AddRange( JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_D>>(tmpSort));
                            }
                        }
                        else
                        {
                            op.defectSummary.RemoveAll(x => x.PK_ID == item);
                        }
                    }
                }
                else
                {
                    var tmpSortdef = JsonConvert.SerializeObject(tmp);
                    op.DefectsDetails = JsonConvert.DeserializeObject<List<TB_R_VEH_DEFECT_D>>(tmpSortdef);
                }
            }

            if (ip.isSearchList == true)
            {
                var filtercheckitem = op.defectSummary.Where(x => x.DECLARATION_TYPE == 1).ToList();

                //Replacing single quotes with double single quotes
                foreach (var item in filtercheckitem)
                {
                    if (item.INSPECTION_CHECK_ITEM != null)
                    {
                        item.INSPECTION_CHECK_ITEM = item.INSPECTION_CHECK_ITEM.Replace("'", "''");
                    }
                }

                string checkitems = string.Join("','", filtercheckitem.Select(b => b.INSPECTION_CHECK_ITEM).Distinct().ToArray());

                List<TB_M_INSP_CHECKITEM> tmpCheckItem = new List<TB_M_INSP_CHECKITEM>();
                whereCondition = "where VEHICLE_INSPECTION_CHECK_ITEM in ( '" + checkitems + "' )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkItemMaster = tmpCheckItem;

                var filterspeCitem = op.defectSummary.Where(x => x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 6).ToList();

                //Replacing single quotes with double single quotes
                foreach (var item in filterspeCitem)
                {
                    if (item.INSPECTION_CHECK_ITEM != null)
                    {
                        item.INSPECTION_CHECK_ITEM = item.INSPECTION_CHECK_ITEM.Replace("'", "''");
                    }
                }

                string specitems = string.Join("','", filterspeCitem.Select(b => b.INSPECTION_CHECK_ITEM).Distinct().ToArray());

                List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                whereCondition = "where SPEC_CHECK_ITEM_NAME in ( '" + specitems + "' )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.specItemMaster = tmpSpecItem;
            }

            foreach (var defect in op.defectSummary)
            {
                if (!string.IsNullOrWhiteSpace(defect.DEFECT_PHOTO_PATH))
                {
                    //System.IO.FileInfo syncFile = new System.IO.FileInfo(defect.DEFECT_PHOTO_PATH);
                    //if (syncFile.Exists)
                    //{
                    PhotoPresent tmpPhoto = new PhotoPresent();
                    tmpPhoto.pkId = defect.PK_ID;
                    tmpPhoto.isPresent = true;
                    op.PhotoPresent.Add(tmpPhoto);
                    //}
                }
            }

            decimal[] StandardCheck = { (int)Enumerators.VehicleInspection.DeclarationType.AreaInspection };
            decimal[] StandardSpeck = { (int)Enumerators.VehicleInspection.DeclarationType.SpecInspection };

            var filteredArrayCheck = tmpDefectSummary.Where(a => StandardCheck.Contains(a.DECLARATION_TYPE)).ToList();
            var filteredArraySpeck = tmpDefectSummary.Where(a => StandardSpeck.Contains(a.DECLARATION_TYPE)).ToList();
            string filteredArrayCondtion = string.Join(",", tmpDefectSummary.Where(a => StandardSpeck.Contains(a.DECLARATION_TYPE)).ToList().Select(x => x.PK_ID_CONDITION).ToList());

            string AbnormalPkid = string.Join(",", filteredArrayCheck.Select(x => x.PK_ID_CHEKITEM_GR_ABR_CON).ToList());
            string SpeconPkid = string.Join(",", filteredArraySpeck.Select(x => x.PK_ID_SPEC_CHECK_ITEM_MAP).ToList());

            if (SpeconPkid != "")
            {
                List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
                var whrCondition = "where PK_ID in (" + SpeconPkid + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpecMap);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string Specon = string.Join(",", tmpSpecMap.Select(x => x.PK_ID_STANDARD_SPEC).Distinct().ToList());

                List<TB_M_SPEC_CONDITION> tmpSpec = new List<TB_M_SPEC_CONDITION>();
                whrCondition = "where PK_ID in (" + Specon + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpec);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (filteredArrayCondtion != "")
                {
                    List<TB_M_SPEC_CONDITION> tmpSpecAb = new List<TB_M_SPEC_CONDITION>();
                    whrCondition = "where PK_ID in (" + filteredArrayCondtion + ")";
                    rc = dbc.Select(ref errorMessage, whrCondition, ref tmpSpecAb);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.specAbConditions = tmpSpecAb;
                }

                for (int i = 0; i < tmpSpecMap.Count; i++)
                {
                    StandardCondition tmpstd = new StandardCondition();
                    tmpstd.specConId = tmpSpecMap[i].PK_ID;
                    tmpstd.specConName = tmpSpec.Single(x => x.PK_ID == tmpSpecMap[i].PK_ID_STANDARD_SPEC).SPEC_CONDITION;
                    tmpstd.specConPhoto = tmpSpec.Single(x => x.PK_ID == tmpSpecMap[i].PK_ID_STANDARD_SPEC).PHOTO_PATH;
                    byte[] filebyteArr = System.IO.File.ReadAllBytes(tmpstd.specConPhoto);
                    tmpstd.specConPhoto = Convert.ToBase64String(filebyteArr);
                    op.standardCondition.Add(tmpstd);
                }
            }

            if (AbnormalPkid != "")
            {
                List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpabnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                var whrCondition = "where PK_ID in (" + AbnormalPkid + ")";
                rc = dbc.Select(ref errorMessage, whrCondition, ref tmpabnormal);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var selectedabnormal = tmpabnormal.Where(x => x.IS_QUANTIFY_STANDARD == true).ToList();

                string uomValues = string.Join(",", selectedabnormal.Select(x => x.PK_ID_UOM).Distinct().ToList());

                if (uomValues != "")
                {
                    List<TB_M_UOM_MASTER> tmpUom = new List<TB_M_UOM_MASTER>();
                    whrCondition = "where PK_ID in (" + uomValues + ")";
                    rc = dbc.Select(ref errorMessage, whrCondition, ref tmpUom);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    foreach (TB_M_CHKITEM_GR_ABNORML_CON_MAP item in tmpabnormal)
                    {
                        StandardCondition tmpstd = new StandardCondition();
                        tmpstd.abnormalID = item.PK_ID;
                        if (item.IS_QUANTIFY_STANDARD == true)
                        {
                            var UomName = tmpUom.Single(x => x.PK_ID == item.PK_ID_UOM).UOM_NAME;
                            tmpstd.minMaxValue = item.MIN_TOLERANCE_VALUE.ToString() + " - " + item.MAX_TOLERANCE_VALUE.ToString() + " " + UomName;
                        }
                        op.standardCondition.Add(tmpstd);
                    }
                }
            }
            return rc;
        }

        public int GetCheckLineEnd(ref GetTransactionWebListIP ip, ref GetTransactionWebListOP op)
        {
            whereCondition = "where VIN = '" + ip.VIN + "'";
            List<VW_R_VEHICLE> tmpVeh = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVeh);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVeh.Count == 0)
            {
                op.returnMessage = "No vehicle found for the given VIN.";
                op.returnValue = 5; 
                return op.returnValue;
            }
            if (ip.isQIshopclicked== true)
            {
                decimal VehPKID = tmpVeh[0].PK_ID;
                int LineID = ip.LineID;
                whereCondition = "WHERE PK_ID_LINE = " + LineID + " AND IS_MANDATORY = 1";
                List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmpProcess.Count > 0)
                {
                    whereCondition = "WHERE PK_ID_VEHICLE = " + VehPKID + " AND PK_ID_LINE = " + LineID  + " AND ACTION_INITIATED = 1 ";
                    List<VW_R_VEH_PR_SCAN_HIST> tmpScan = new List<VW_R_VEH_PR_SCAN_HIST>();
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScan);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    HashSet<decimal?> scannedProcessIds = tmpScan.Select(scan => scan.PK_ID_PROCESS).ToHashSet();
                    bool hasEntry = tmpProcess.Any(proc => scannedProcessIds.Contains(proc.PK_ID));
                    if (!hasEntry)
                    {
                        rc = 6;
                        op.returnMessage = "Please Complete Vehicle Inspection and then Scan Line End";
                        op.returnValue = rc;
                        return rc;
                    }
                }

            }
            return rc;
        }
    }
}
