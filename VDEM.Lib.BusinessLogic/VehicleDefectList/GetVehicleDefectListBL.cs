using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleDefectList;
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
using static VDEM.Lib.Interface.VehicleDefectList.GetVehicleDefectListIP;

namespace VDEM.Lib.BusinessLogic.VehicleDefectList
{
    public class GetVehicleDefectListBL : BusinessLogicBC
    {

        private int _ppoInspectionValue;
        private int _finalInspectionValue;
        private int _repairOfflineId;
        private int _kakuInspectionValue;
        private int _CSInspection;
        private string _startTime;
        private string _endTime;

        public GetVehicleDefectListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetVehicleDefectListIP ip)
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
        public int GetVehicleDefectList(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);

            if (ip.lineId == "EX" || ip.lineId == "PP")
            {
                rc = GetVehicleDefectListExport(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            if (ip.isVin || ip.isBody)
            {
                rc = GetVehicleDefectListVINBody(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            if (!ip.ReportType)
            {
                rc = GetVehicleDefectListDWise(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            //var FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
            //var TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss");

            List<DateTime> Dates1 = getDates(ip.Date, "2", "5");
            var shiftone = Dates1[0];
            var shifttwo = Dates1[1];

            string FROM_DATE = string.Empty;
            string TO_DATE = string.Empty;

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

            List<VW_R_VEH_PR_SCAN_HIST> tmpHistory1 = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "Where SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpHistory1.Count == 0)
            {

                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehiclePkId1 = string.Join(",", tmpHistory1.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());

            whereCondition = !string.IsNullOrEmpty(VehiclePkId1) ? "WHERE PK_ID in ( " + VehiclePkId1 + " )" : "PK_ID<>0";
            if (ip.suffix != "ALL")
            {
                whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
                whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            }

            if (ip.color != "ALL")
            {
                whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            }
            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var vehicle in tmpVehicle) 
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            if (ip.modelID != "ALL")
            {
 				string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);

                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                tmpVehicle = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
              //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();           
                 }
            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            //List<VW_R_VEH_PR_SCAN_HIST> tmpHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            //whereCondition = VehPkIds.Length != 0 ? "Where PK_ID_VEHICLE IN  ( " + VehPkIds + " ) AND SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' " :
            //"Where  SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' ";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //if (ip.lineId != "ALL")
            //{
            //    string code = ip.lineId;
            //    var lineValue = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE.ToLower() == code.ToLower()).PK_ID;
            //    tmpHistory = tmpHistory.Where(x => x.PK_ID_LINE == lineValue).ToList();
            //}

            string VehiclePkId = string.Join(",", tmpHistory1.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());
            //int InspectedVehCount = tmpHistory.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();

            if (VehiclePkId == "")
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehiclePkId + " ) AND PK_ID_DIVISION="+ip.DivisionId+" ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpScanHis.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            //whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";
            string tmpCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";

            //if (ip.suffix != "ALL")
            //{
            //    whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
            //    whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            //}

            //if (ip.color != "ALL")
            //{
            //    whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            //}


            List<VW_R_VEHICLE> AllVehicles = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, tmpCondition, ref AllVehicles);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_ENGINE_TYPE> tmpEngine = new List<TB_M_ENGINE_TYPE>();
            whereCondition = "WHERE IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if(Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki) && tv.ENG_PREFIX.Trim().Contains(engineName))).ToList();
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color != "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }                
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }

            if (ip.suffix != "ALL" && (ip.color == "ALL" || ip.color != "ALL") && tmpVehicle.Count > 0)
            {
                var sfxid = ip.suffix;
                var colorid = ip.color;
                tmpVehicle = ip.color != "ALL" ? tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD) && colorid.Contains(t.COLOR_CD)).ToList() : tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }

            int InspectedVehCount = tmpHistory1.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            //string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION=" + ip.DivisionId;

            //whereCondition = "WHERE PK_ID_VEHICLE <> 0 ";
            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }

            if (ip.PlantCode=="PLANT 2")
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }
            else
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }



            //List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary1 = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> defsumpkid = VehPkIds.Split(',').Select(decimal.Parse).ToList();
            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = tmpDefectSummary1.Where(x => defsumpkid.Contains(x.PK_ID_VEHICLE)).ToList();
            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }


            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //List<VW_R_VEH_DEFECT_D> tmpDefects1 = new List<VW_R_VEH_DEFECT_D>();
            //whereCondition = "Where PK_ID_VEH_DEFECT <> 0 order by CREATED_DATE ASC";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects1);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            //List<decimal> defDPkIds = defPkId.Split(',').Select(decimal.Parse).ToList();

            //List<VW_R_VEH_DEFECT_D> tmpDefects = tmpDefects1.Where(x => defDPkIds.Contains(x.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var isMandatory = ip.lineMaster.SingleOrDefault(x => x.PK_ID == (processMaster.SingleOrDefault(x => x.PK_ID == item.PK_ID_PROCESS).PK_ID_LINE));

                if (isMandatory.IS_MANDATORY == true)
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_LINE == isMandatory.PK_ID
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                    if (result == false && item.DECLARATION_TYPE !=7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
                else
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE
                                                && x.SCANNED_DATE > item.CREATED_DATE);
                    if (result == false && item.DECLARATION_TYPE != 7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            var forDokDefects = tmpDefectSummary;
            tmpDefectSummary = tmpDefectSummary.Where(x => x.CREATED_DATE >= Convert.ToDateTime(FROM_DATE) && x.CREATED_DATE <= Convert.ToDateTime(TO_DATE)).ToList();

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", forDokDefects.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " )";// AND PK_ID_DIVISION=" + ip.DivisionId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();


            decimal shiftyear = decimal.Parse(ip.year.ToString());


            var frontDates = tmpDefectSummary.Select(x => x.CREATED_DATE?.ToString("dd/MM/yyyy")).Distinct().ToList();
            List<string> frDates;

            var IpDate = ip.Date.Replace('-', '/');

            if (frontDates.Contains(IpDate))
            {
                frDates = frontDates;
            }
            else
            {
                frDates = new List<string> { IpDate };
            }

            var ResultTimings = getShiftTimings(frDates);
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                /*var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == 13);*/
                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                if (result != null)
                {
                    //nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != 13);
                    nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue);
                    if (nextScan == null)
                    {
                        nextScan = new VW_R_VEH_PR_SCAN_HIST();
                        nextScan.SCANNED_DATE = DateTime.Now;
                        //nextScan.PK_ID_LINE = 10;
                        nextScan.PK_ID_LINE = _kakuInspectionValue;
                    }

                    //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                    kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                    if (kakuScan == null)
                    {
                        kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                        kakuScan.SCANNED_DATE = DateTime.Now;
                    }
                }
                //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE)?.shift;
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.DATE = item.CREATED_DATE;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                //var brandsfx = ip.linkSfx.Where(x => x.SuffixCd == selVehicle.SUFFIX_CD).ToList();
                //var brandsfx1 = ip.linkSfx.Where(x => ((x.Katashiki.Contains("-") ? x.Katashiki.Replace("-", "").Trim() : x.Katashiki.Trim()) == modelkat)).ToList();
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->")? item.DEFECT_DESCRIPTION.Split(':'):item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->")? defectdesc[1]: item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false?item.DEFECT_DESCRIPTION + " (" + abrValue + ")": item.DEFECT_DESCRIPTION+" (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }

                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;

                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.AREA_MAIN = (item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3 || item.DECLARATION_TYPE == 4) ? item.VEHICLE_AREA : string.Empty;
                defect.KAKU = selVehicle.KAKU_STATUS;

                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;

                op.defectSummary.Add(defect);
            }

            var allDefectsTemp = forDokDefects.Select(x => x.PK_ID).ToList();
            var tempDefects = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            var diff = allDefectsTemp.Except(tempDefects).ToList();
            var diffList = forDokDefects.Where(x => diff.Contains(x.PK_ID)).ToList();
            List<DefectsList> AllDefectsOnOff = new List<DefectsList>();
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in diffList)
            {
                DefectsList defect = new DefectsList();

                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                if (result != null)
                {
                    nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue);

                    if (nextScan == null)
                    {
                        nextScan = new VW_R_VEH_PR_SCAN_HIST();
                        nextScan.SCANNED_DATE = DateTime.Now;
                        //nextScan.PK_ID_LINE = 10;
                        nextScan.PK_ID_LINE = _kakuInspectionValue;
                    }

                    //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                    kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                    if (kakuScan == null)
                    {
                        kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                        kakuScan.SCANNED_DATE = DateTime.Now;
                    }
                }
                //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.DATE = item.CREATED_DATE;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                //var brandsfx = ip.linkSfx.Where(x => x.SuffixCd == selVehicle.SUFFIX_CD).ToList();
                //var brandsfx1 = ip.linkSfx.Where(x => ((x.Katashiki.Contains("-") ? x.Katashiki.Replace("-", "").Trim() : x.Katashiki.Trim()) == modelkat)).ToList();
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.KAKU = selVehicle.KAKU_STATUS;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                AllDefectsOnOff.Add(defect);
            }

            AllDefectsOnOff.AddRange(op.defectSummary);

            if (ip.dokType == "NONE" && ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.dokType == "NONE" && ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            op.defectSummary = op.defectSummary.OrderBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();
            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");
            op.respWiseCount.dokValues.Add("DOK");
            op.respWiseCount.offlineVehicles.Add("OFFLINE_VEHICLES");

            var reslt = tmpScanHis.GroupBy(x => x.PK_ID_VEHICLE).ToList();

            //var countitem = reslt.Select(T => new { item = tmpScanHis.FirstOrDefault(x => x.PK_ID_PROCESS == 0 && x.PK_ID_VEHICLE == T.Key && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == 13) }).ToList();
            var countitem = reslt.Select(T => new { item = tmpScanHis.FirstOrDefault(x => x.PK_ID_PROCESS == 0 && x.PK_ID_VEHICLE == T.Key && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue) }).ToList();

            countitem.RemoveAll(x => x.item == null);

            var DokTotalVehciles = countitem.Where(x => x.item.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && x.item.SCANNED_DATE <= Convert.ToDateTime(TO_DATE)).Count();

            var dpvType = ip.DpvType;

            if (!ip.format)
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                            online = Math.Round((online / InspectedVehCount), 2);
                            op.respWiseCount.Onlinevalue.Add(online.ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                            Offline = Math.Round((Offline / InspectedVehCount), 2);
                            op.respWiseCount.Offlinevalue.Add(Offline.ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                        online = Math.Round((online / InspectedVehCount), 2);
                        op.respWiseCount.Onlinevalue.Add(online.ToString());

                        decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                        Offline = Math.Round((Offline / InspectedVehCount), 2);
                        op.respWiseCount.Offlinevalue.Add(Offline.ToString());

                    }
                }
            }
            else
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
            }

            decimal plantOnlineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOfflineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOverallDpv1 = plantOnlineDpvForInsp + plantOfflineDpvForInsp;

            decimal plantOnlineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOfflineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOverallDpv2 = plantOnlineDpvForDec + plantOfflineDpvForDec;

            if (!ip.format)
            {
                plantOnlineDpvForInsp = Math.Round((plantOnlineDpvForInsp / InspectedVehCount), 2);
                plantOfflineDpvForInsp = Math.Round((plantOfflineDpvForInsp / InspectedVehCount), 2);
                plantOverallDpv1 = Math.Round((plantOverallDpv1 / InspectedVehCount), 2);

                plantOnlineDpvForDec = Math.Round((plantOnlineDpvForDec / InspectedVehCount), 2);
                plantOfflineDpvForDec = Math.Round((plantOfflineDpvForDec / InspectedVehCount), 2);
                plantOverallDpv2 = Math.Round((plantOverallDpv2 / InspectedVehCount), 2);
            }

            op.plantValues.Add("Inspection_Dpv");
            op.plantValues.Add(plantOverallDpv1.ToString());
            op.plantValues.Add(plantOnlineDpvForInsp.ToString());
            op.plantValues.Add(plantOfflineDpvForInsp.ToString());

            op.plantValues1.Add("Declaration_Dpv");
            op.plantValues1.Add(plantOverallDpv2.ToString());
            op.plantValues1.Add(plantOnlineDpvForDec.ToString());
            op.plantValues1.Add(plantOfflineDpvForDec.ToString());

            List<decimal> DokPids = tmpScanHis.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();

            List<decimal> dokVehicles = new List<decimal>();
            List<decimal> firstFinalVeh = new List<decimal>();
            List<tupleDateandVeh> tupleVeh = new List<tupleDateandVeh>();

            foreach (var item in DokPids)
            {
                //var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == 13);
                //var offline = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_LINE == 12 && x.SCANNED_DATE < result?.SCANNED_DATE);
                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                var offline = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_LINE == _repairOfflineId && x.SCANNED_DATE < result?.SCANNED_DATE);
                if (result != null && result.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && result.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                {
                    firstFinalVeh.Add(item);

                    var nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue && x.PK_ID_LINE != 3);

                    if (ip.dokType != "NONE")
                    {
                        tupleDateandVeh tmpTuple = new tupleDateandVeh();
                        tmpTuple.PK_ID_VEH = item;
                        tmpTuple.DOK_DATE = result.SCANNED_DATE;
                        tupleVeh.Add(tmpTuple);
                    }

                    if (nextScan != null)
                    {
                        //if (nextScan.PK_ID_LINE == 10 || nextScan.PK_ID_LINE == 17)
                        if (nextScan.PK_ID_LINE == _kakuInspectionValue || nextScan.PK_ID_LINE == _ppoInspectionValue)
                        {
                            //var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10 && x.PK_ID_LINE != 3 && x.PK_ID_LINE != 17);
                            var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue && x.PK_ID_LINE != _CSInspection && x.PK_ID_LINE != _ppoInspectionValue);
                            var kakuDetails = AllVehicles.SingleOrDefault(x => x.PK_ID == item);

                            bool? isKakuDone = false;

                            if (kakuScan == null)
                            {
                                if (kakuDetails.EXPORT_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                                else if (kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }
                            else
                            {
                                if (kakuScan.SCANNED_DATE > kakuDetails.EXPORT_UPDATE && kakuDetails.EXPORT_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                                else if (kakuScan.SCANNED_DATE > kakuDetails.UPDATE_ON && kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }

                            if (isKakuDone == true && offline == null)
                            {
                                dokVehicles.Add(kakuDetails.PK_ID);
                                op.defectSummary.Where(x => x.PK_ID_VEHICLE == kakuDetails.PK_ID).ToList().ForEach(c => c.DOK_Status = "YES");
                            }
                        }
                    }
                }
            }

            if (ip.dokType != "NONE")
            {
                List<decimal> defectVehicles = op.defectSummary.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();
                List<decimal> AdditionList = dokVehicles.Except(defectVehicles).ToList();

                List<decimal> newList = new List<decimal>();
                defectVehicles.AddRange(AdditionList);
                newList.AddRange(defectVehicles);

                List<decimal> secList = firstFinalVeh.Except(newList).ToList();
                foreach (var katcode in ip.linkSfx)
                {
                    if (katcode.Katashiki.Contains("-"))
                    {
                        katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                    }
                }
                foreach (var item in AdditionList)
                {
                    DefectsList defect = new DefectsList();

                    var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item);
                    defect.VIN = selVehicle.VIN;
                    defect.PK_ID_VEHICLE = selVehicle.PK_ID;
                    defect.BODY_NO = selVehicle.BODY_NO;
                    defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                    defect.COLOR = selVehicle.COLOR_CD;
                    defect.MODEL = selVehicle.MODEL_CD;
                    var modelkat = selVehicle.MODEL_CD;
                    if (selVehicle.MODEL_CD.Contains("-"))
                    {
                        modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                    }
                    defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                    defect.KAKU = selVehicle.KAKU_STATUS;
                    defect.ONLINE = "0";
                    defect.OFFLINE = "0";
                    defect.DOK_Status = "YES";
                    defect.DeclarationType = 0;
                    op.defectSummary.Add(defect);
                }
                foreach (var katcode in ip.linkSfx)
                {
                    if (katcode.Katashiki.Contains("-"))
                    {
                        katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                    }
                }
                foreach (var item in secList)
                {
                    DefectsList defect = new DefectsList();

                    var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item);
                    defect.VIN = selVehicle.VIN;
                    defect.PK_ID_VEHICLE = selVehicle.PK_ID;
                    defect.BODY_NO = selVehicle.BODY_NO;
                    defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                    defect.COLOR = selVehicle.COLOR_CD;
                    defect.MODEL = selVehicle.MODEL_CD;
                    var modelkat = selVehicle.MODEL_CD;
                    if (selVehicle.MODEL_CD.Contains("-"))
                    {
                        modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                    }
                    defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                    defect.KAKU = selVehicle.KAKU_STATUS;
                    defect.ONLINE = "0";
                    defect.OFFLINE = "0";
                    defect.DOK_Status = "NO";
                    defect.DeclarationType = 0;
                    op.defectSummary.Add(defect);
                }

                op.showDok = true;

                op.defectSummary = op.defectSummary.Where(t => firstFinalVeh.Contains(t.PK_ID_VEHICLE)).ToList();
            }

            op.plantValues.Add(InspectedVehCount.ToString());

            if (!ip.format)
            {
                var DokPercentage = DokTotalVehciles == 0 ? 0 : Math.Round((100 * Convert.ToDecimal(dokVehicles.Count()) / DokTotalVehciles), 1);
                op.plantValues.Add(DokPercentage.ToString() + "%");
            }
            else
            {
                op.plantValues.Add(dokVehicles.Count().ToString());
            }

            op.plantValues.Add(firstFinalVeh.Count().ToString());

            if (firstFinalVeh.Count > 0)
            {
                var tmpdefectsDok = AllDefectsOnOff.Where(t => firstFinalVeh.Contains(t.PK_ID_VEHICLE)).ToList();
                var defcount = new List<DefectsList>();

                foreach (var item in firstFinalVeh)
                {
                    var scanedDate = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                    if (scanedDate != null && scanedDate.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && scanedDate.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                    {
                        var deflist = tmpdefectsDok.Where(x => x.PK_ID_VEHICLE == item && x.OFFLINE == "1").ToList();
                        defcount.AddRange(deflist);
                    }
                }

                foreach (var item in defcount)
                {
                    var shopId = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID_DEFECT).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID_RESP_SHOP;
                    item.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == shopId).DEFECT_RESP_SHOP_NAME.ToString();
                }

                foreach (var item in ip.respMaster)
                {
                    var disVehCount = defcount.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
                    var dok = Math.Round((100 * Convert.ToDecimal((firstFinalVeh.Count - disVehCount)) / firstFinalVeh.Count), 1);
                    op.respWiseCount.dokValues.Add(dok.ToString());
                    op.respWiseCount.offlineVehicles.Add(disVehCount.ToString());
                }

                if (ip.dokType != "NONE")
                {
                    if (defcount.Count > 0)
                    {
                        List<decimal> allDefects = defcount.Select(x => x.PK_ID_DEFECT).ToList();
                        List<decimal> sumDefects = op.defectSummary.Select(x => x.PK_ID_DEFECT).ToList();
                        List<decimal> exceptList = allDefects.Except(sumDefects).ToList();
                        var obtainedDefects = defcount.Where(t => exceptList.Contains(t.PK_ID_DEFECT)).ToList();

                        foreach (var item in obtainedDefects)
                        {
                            var temporDef = op.defectSummary.Where(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0).ToList();
                            op.defectSummary.RemoveAll(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0);
                            if (temporDef.Count > 0)
                            {
                                item.DOK_Status = temporDef.FirstOrDefault().DOK_Status;
                            }
                            op.defectSummary.Add(item);
                        }
                    }

                    foreach (var vehicle in firstFinalVeh)
                    {
                        var TmpResult = tupleVeh.Find(x => x.PK_ID_VEH == vehicle)?.DOK_DATE;
                        op.defectSummary.Where(x => x.PK_ID_VEHICLE == vehicle).ToList()
                            .ForEach(x => {
                                x.DATE = TmpResult;
                                x.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= TmpResult && x.timeTwo >= TmpResult).shift;
                            });
                    }

                }
            }

            op.defectSummary = op.defectSummary.OrderByDescending(x => x.DATE).ThenBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();

            if (ip.dokType != "NONE" && ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.dokType != "NONE" && ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            if (ip.dokType != "NONE" && ip.DpvType == "ALL")
            {
                if (ip.isDesc || ip.area != "ALL" || ip.zone != "ALL" || ip.categoryName != "ALL"
                    || ip.rankName != "ALL" || ip.resp != "ALL" || ip.decisionType != "ALL" || ip.lineId != "ALL")
                {
                    op.defectSummary.RemoveAll(x => x.ONLINE == "0" && x.OFFLINE == "0");
                }
            }

            if (ip.dokType != "NONE" && ip.dokType != "BOTH")
            {
                if (ip.dokType == "DOK")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.DOK_Status == "YES").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.DOK_Status == "NO").ToList();
                    var testres = op.defectSummary.GroupBy(x => new { x.PK_ID_VEHICLE }).ToList();
                    op.defectSummary.Clear();

                    foreach (var groupItem in testres)
                    {
                        bool groupResult = groupItem.Any(x => x.ONLINE == "1");
                        bool groupResult1 = groupItem.Any(x => x.OFFLINE == "1");
                        if (groupResult && groupResult1)
                        {
                            op.defectSummary.AddRange(groupItem.Where(x => x.ONLINE != "1").ToList());
                        }
                        else
                        {
                            op.defectSummary.AddRange(groupItem);
                        }
                    }
                }
            }

            if (ip.DpvType != "ALL")
            {
                if (ip.DpvType == "Online")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.ONLINE == "1").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.OFFLINE == "1").ToList();
                }
            }

            DefectsList newitem = new DefectsList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.ONLINE = op.defectSummary.Where(x => x.ONLINE == "1").Count().ToString();
            newitem.OFFLINE = op.defectSummary.Where(x => x.OFFLINE == "1").Count().ToString();
            newitem.DOK_Status = "";
            newitem.KAKU = null;
            op.defectSummary.Add(newitem);

            return rc;
        }

        public int GetVehicleDefectListVINBody(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            if (ip.isVin)
            {
                whereCondition = "WHERE VIN = '" + ip.Vin + "'";
            }
            else if (ip.isBody)
            {
                whereCondition = "WHERE BODY_NO = '" + ip.BodyNo + "'";
            }

            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            foreach (var vehicle in tmpVehicle)
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            if (ip.modelID != "ALL")
            {
                string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);
                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                tmpVehicle = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();
            }

            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());
            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION="+ip.DivisionId+" ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION=" + ip.DivisionId;

            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }
            if (ip.PlantCode == "PLANT 2")
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }
            else
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var isMandatory = ip.lineMaster.SingleOrDefault(x => x.PK_ID == (processMaster.SingleOrDefault(x => x.PK_ID == item.PK_ID_PROCESS).PK_ID_LINE));

                if (isMandatory.IS_MANDATORY == true)
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_LINE == isMandatory.PK_ID
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                    if (result == false && item.DECLARATION_TYPE != 7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
                else
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE
                                                && x.SCANNED_DATE > item.CREATED_DATE);
                    if (result == false && item.DECLARATION_TYPE != 7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", tmpDefectSummary.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " )"; // AND PK_ID_DIVISION=" + ip.DivisionId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();

            var frontDates = tmpDefectSummary.Select(x => x.CREATED_DATE?.ToString("dd/MM/yyyy")).Distinct().ToList();
            List<string> frDates;

            var IpDate = ip.Date.Replace('-', '/');

            if (frontDates.Contains(IpDate))
            {
                frDates = frontDates;
            }
            else
            {
                frDates = new List<string> { IpDate };
            }

            var ResultTimings = getShiftTimings(frDates);
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                if (result != null)
                {
                    nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue);

                    if (nextScan == null)
                    {
                        nextScan = new VW_R_VEH_PR_SCAN_HIST();
                        nextScan.SCANNED_DATE = DateTime.Now;
                        //nextScan.PK_ID_LINE = 10;
                        nextScan.PK_ID_LINE = _kakuInspectionValue;
                    }

                    //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                    kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                    if (kakuScan == null)
                    {
                        kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                        kakuScan.SCANNED_DATE = DateTime.Now;
                    }
                }

                //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                var selVehicle = tmpVehicle.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.DATE = item.CREATED_DATE;
                defect.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE)?.shift;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                    defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.AREA_MAIN = (item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3 || item.DECLARATION_TYPE == 4) ? item.VEHICLE_AREA : string.Empty;
                defect.KAKU = selVehicle.KAKU_STATUS;

                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }

                op.defectSummary.Add(defect);
            }

            if (ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            op.defectSummary = op.defectSummary.OrderBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();
            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");

            var dpvType = ip.DpvType;

            foreach (var item in ip.respMaster)
            {
                if (dpvType != "ALL")
                {
                    if (dpvType == "Online")
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(0.ToString());
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(0.ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
                else
                {
                    op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                    op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                    op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                }
            }

            if (ip.DpvType != "ALL")
            {
                if (ip.DpvType == "Online")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.ONLINE == "1").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.OFFLINE == "1").ToList();
                }
            }

            op.defectSummary = op.defectSummary.OrderByDescending(x => x.DATE).ThenBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();

            DefectsList newitem = new DefectsList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.ONLINE = op.defectSummary.Where(x => x.ONLINE == "1").Count().ToString();
            newitem.OFFLINE = op.defectSummary.Where(x => x.OFFLINE == "1").Count().ToString();
            newitem.DOK_Status = "";
            newitem.KAKU = null;
            op.defectSummary.Add(newitem);

            return rc;
        }

        public int GetVehicleDefectListDWise(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            string FROM_DATE = string.Empty;
            string TO_DATE = string.Empty;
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

            //if (ip.lineId != "ALL")
            //{
            //    string code = ip.lineId;
            //    var lineValue = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE.ToLower() == code.ToLower()).PK_ID;
            //    tmpHistory = tmpHistory.Where(x => x.PK_ID_LINE == lineValue).ToList();
            //}


            List<VW_R_VEH_PR_SCAN_HIST> tmpHistory1 = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "Where SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' AND PK_ID_DIVISION="+ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpHistory1.Count == 0)
            {

                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehiclePkId1 = string.Join(",", tmpHistory1.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());

            whereCondition = !string.IsNullOrEmpty(VehiclePkId1) ? "WHERE PK_ID in ( " + VehiclePkId1 + " )" : "PK_ID<>0";
            if (ip.suffix != "ALL")
            {
                whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
                whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            }

            if (ip.color != "ALL")
            {
                whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            }
            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            foreach (var vehicle in tmpVehicle) 
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            if (ip.modelID != "ALL")
            {
                string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);

                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                tmpVehicle = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();
            }
            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());
            //List<VW_R_VEH_PR_SCAN_HIST> tmpHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            //whereCondition = VehPkIds.Length != 0 ? "Where PK_ID_VEHICLE IN  ( " + VehPkIds + " ) AND SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' " :
            //"Where  SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' ";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            string VehiclePkId = string.Join(",", tmpHistory1.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());
            //int InspectedVehCount = tmpHistory.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();

            if (VehiclePkId == "")
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehiclePkId + " ) AND PK_ID_DIVISION=" + ip.DivisionId + " ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpScanHis.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            //whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";
            string tmpCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";

            //if (ip.suffix != "ALL")
            //{
            //    whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
            //    whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            //}

            //if (ip.color != "ALL")
            //{
            //    whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            //}


            List<VW_R_VEHICLE> AllVehicles = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, tmpCondition, ref AllVehicles);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            List<TB_M_ENGINE_TYPE> tmpEngine = new List<TB_M_ENGINE_TYPE>();
            whereCondition = "WHERE IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color != "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                     SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                     SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                     SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                     SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if (ip.suffix != "ALL" && (ip.color == "ALL" || ip.color != "ALL") && tmpVehicle.Count > 0)
            {
                var sfxid = ip.suffix;
                var colorid = ip.color;
                tmpVehicle = ip.color != "ALL" ? tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD) && colorid.Contains(t.COLOR_CD)).ToList() : tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory1 = tmpHistory1.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            List<decimal> defsumpkid = VehPkIds.Split(',').Select(decimal.Parse).ToList();
            int InspectedVehCount = tmpHistory1.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
            int InspectedVehCountLineWise = 0;
            if (ip.lineId != "ALL")
            {
                var inputLineCOde = ip.lineId;
                decimal pkIDLine = ip.lineMaster.FirstOrDefault(X => X.LINE_CODE == inputLineCOde).PK_ID;
                InspectedVehCountLineWise = tmpHistory1.Where(x => x.ACTION_INITIATED != 0 && x.PK_ID_LINE == pkIDLine && defsumpkid.Contains(x.PK_ID_VEHICLE))
                .Select(x => x.PK_ID_VEHICLE)
                .Distinct()
                .Count();
            }
            
            //if (ip.modelID != "ALL")
            //{
            //    var modelId = Convert.ToInt32(ip.modelID);
            //    var modelSuffixCodes = ip.suffixMaster
            //             .Where(x => x.PK_ID_MODEL == modelId)
            //             .Select(x => x.VEHICLE_SUFFIX_CODE)
            //             .Distinct()
            //             .ToList();
            //    tmpVehicle = tmpVehicle.Where(tv => modelSuffixCodes.Contains(tv.SUFFIX_CD)).ToList();
            //    //var modelSuffixCodes = ip.suffixMaster.Where(x => x.PK_ID_MODEL == modelId).ToList();
            //    //List<string> vehtable1 = ip.suffixMaster.Select(x => x.VEHICLE_SUFFIX_CODE).ToList();
            //    //tmpVehicle = tmpVehicle.Where(tv => vehtable1.Contains(tv.SUFFIX_CD)).ToList();
            //}



            //string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION = "+ip.DivisionId;
            //whereCondition = "WHERE PK_ID_VEHICLE <> 0 ";
            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }
            if (ip.PlantCode == "PLANT 2")
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%EX%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }
            else
            {
                if (ip.lineId == "CS")
                {
                    whereCondition += " AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
                else
                {
                    whereCondition += " AND DEFECT_NO not like '%CS%' AND DEFECT_NO not like '%PP%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";
                }
            }

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary1 = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            //List<decimal> defsumpkid = VehPkIds.Split(',').Select(decimal.Parse).ToList();
            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = tmpDefectSummary1.Where(x => defsumpkid.Contains(x.PK_ID_VEHICLE)).ToList();

            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            //List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}



            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }



            //string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            //List<VW_R_VEH_DEFECT_D> tmpDefects1 = new List<VW_R_VEH_DEFECT_D>();
            //whereCondition = "Where PK_ID_VEH_DEFECT <> 0 order by CREATED_DATE ASC";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects1);
            //if (rc < 0)
            //{
            //    log.Error("Error: " + errorMessage);
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            //List<decimal> defDPkIds = defPkId.Split(',').Select(decimal.Parse).ToList();

            //List<VW_R_VEH_DEFECT_D> tmpDefects = tmpDefects1.Where(x => defDPkIds.Contains(x.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var isMandatory = ip.lineMaster.SingleOrDefault(x => x.PK_ID == (processMaster.SingleOrDefault(x => x.PK_ID == item.PK_ID_PROCESS).PK_ID_LINE));

                if (isMandatory.IS_MANDATORY == true)
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_LINE == isMandatory.PK_ID
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                    if (result == false && item.DECLARATION_TYPE != 7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
                else
                {
                    var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                                && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE
                                                && x.SCANNED_DATE > item.CREATED_DATE);
                    if (result == false && item.DECLARATION_TYPE != 7)
                    {
                        DefectEmptyPKIDS.Add(item.PK_ID);
                    }
                }
            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            var forDokDefects = tmpDefectSummary;
            tmpDefectSummary = tmpDefectSummary.Where(x => x.CREATED_DATE >= Convert.ToDateTime(FROM_DATE) && x.CREATED_DATE <= Convert.ToDateTime(TO_DATE)).ToList();

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", forDokDefects.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " )";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                if (result != null)
                {
                    nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue);

                    if (nextScan == null)
                    {
                        nextScan = new VW_R_VEH_PR_SCAN_HIST();
                        nextScan.SCANNED_DATE = DateTime.Now;
                        //nextScan.PK_ID_LINE = 10;
                        nextScan.PK_ID_LINE = _kakuInspectionValue;
                    }

                    kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);

                    if (kakuScan == null)
                    {
                        kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                        kakuScan.SCANNED_DATE = DateTime.Now;
                    }
                }
                //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);

                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                //var brandsfx = ip.linkSfx.Where(x => x.SuffixCd == selVehicle.SUFFIX_CD).ToList();
                //var brandsfx1 = ip.linkSfx.Where(x => ((x.Katashiki.Contains("-") ? x.Katashiki.Replace("-", "").Trim() : x.Katashiki.Trim()) == modelkat)).ToList();
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.KAKU = selVehicle.KAKU_STATUS;
                // defect.SHIFT =  ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE).shift;
                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                string defectregline = defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }

                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                }
                else
                {
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop.FirstOrDefault().PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RANK)).DEFECT_RANK_NAME;
                }
                defect.DeclarationType = item.DECLARATION_TYPE;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;

                if (item.IS_CLOSED == true)
                {
                    defect.isClosed = true;

                    if (offlinescan != null || defectregline == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                op.defectSummary.Add(defect);
            }

            var allDefectsTemp = forDokDefects.Select(x => x.PK_ID).ToList();
            var tempDefects = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            var diff = allDefectsTemp.Except(tempDefects).ToList();
            var diffList = forDokDefects.Where(x => diff.Contains(x.PK_ID)).ToList();
            List<DefectsList> AllDefectsOnOff = new List<DefectsList>();
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in diffList)
            {
                DefectsList defect = new DefectsList();

                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                if (result != null)
                {
                    nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue);

                    if (nextScan == null)
                    {
                        nextScan = new VW_R_VEH_PR_SCAN_HIST();
                        nextScan.SCANNED_DATE = DateTime.Now;
                        //nextScan.PK_ID_LINE = 10;
                        nextScan.PK_ID_LINE = _kakuInspectionValue;
                    }

                    //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                    kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                    if (kakuScan == null)
                    {
                        kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                        kakuScan.SCANNED_DATE = DateTime.Now;
                    }
                }

                //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                //var brandsfx = ip.linkSfx.Where(x => x.SuffixCd == selVehicle.SUFFIX_CD).ToList();
                //var brandsfx1 = ip.linkSfx.Where(x => ((x.Katashiki.Contains("-") ? x.Katashiki.Replace("-", "").Trim() : x.Katashiki.Trim()) == modelkat)).ToList();
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.KAKU = selVehicle.KAKU_STATUS;
                //defect.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE).shift;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                string defectregline = defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                    abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                    partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                    ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                    defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                }
                else
                {
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop.FirstOrDefault().PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RANK)).DEFECT_RANK_NAME;
                }
                defect.DeclarationType = item.DECLARATION_TYPE;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;

                if (item.IS_CLOSED == true)
                {
                    defect.isClosed = true;

                    if (offlinescan != null || defectregline == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                AllDefectsOnOff.Add(defect);
            }

            AllDefectsOnOff.AddRange(op.defectSummary);

            if (ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            var dpvType = ip.DpvType;

            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");
            op.respWiseCount.dokValues.Add("DOK");
            op.respWiseCount.offlineVehicles.Add("OFFLINE_VEHICLES");

            var reslt = tmpScanHis.GroupBy(x => x.PK_ID_VEHICLE).ToList();

            var countitem = reslt.Select(T => new { item = tmpScanHis.FirstOrDefault(x => x.PK_ID_PROCESS == 0 && x.PK_ID_VEHICLE == T.Key && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue) }).ToList();

            countitem.RemoveAll(x => x.item == null);

            var DokTotalVehciles = countitem.Where(x => x.item.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && x.item.SCANNED_DATE <= Convert.ToDateTime(TO_DATE)).Count();

            if (!ip.format)
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                            if(ip.lineId != "ALL")
                            online = Math.Round((online / InspectedVehCountLineWise), 2);
                            else
                                online = Math.Round((online / InspectedVehCount), 2);
                            op.respWiseCount.Onlinevalue.Add(online.ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                            if (ip.lineId != "ALL")
                                Offline = Math.Round((Offline / InspectedVehCountLineWise), 2);
                            else
                                Offline = Math.Round((Offline / InspectedVehCount), 2);
                            op.respWiseCount.Offlinevalue.Add(Offline.ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                        if (ip.lineId != "ALL")
                            online = Math.Round((online / InspectedVehCountLineWise), 2);
                        else
                            online = Math.Round((online / InspectedVehCount), 2);
                        op.respWiseCount.Onlinevalue.Add(online.ToString());

                        decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                        if (ip.lineId != "ALL")
                            Offline = Math.Round((Offline / InspectedVehCountLineWise), 2);
                        else
                            Offline = Math.Round((Offline / InspectedVehCount), 2);
                        op.respWiseCount.Offlinevalue.Add(Offline.ToString());

                    }
                }
            }
            else
            {
                foreach (var item in ip.respMaster)
                {

                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
            }

            decimal plantOnlineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOfflineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOverallDpv1 = plantOnlineDpvForInsp + plantOfflineDpvForInsp;

            decimal plantOnlineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOfflineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOverallDpv2 = plantOnlineDpvForDec + plantOfflineDpvForDec;

            var onlinedefects = string.Join(",", op.defectSummary.Where(a => a.ONLINE == "1").Select(x => x.PK_ID_DEFECT).ToArray());

            if (!ip.format)
            {
                plantOnlineDpvForInsp = Math.Round((plantOnlineDpvForInsp / InspectedVehCount), 2);
                plantOfflineDpvForInsp = Math.Round((plantOfflineDpvForInsp / InspectedVehCount), 2);
                plantOverallDpv1 = Math.Round((plantOverallDpv1 / InspectedVehCount), 2);

                plantOnlineDpvForDec = Math.Round((plantOnlineDpvForDec / InspectedVehCount), 2);
                plantOfflineDpvForDec = Math.Round((plantOfflineDpvForDec / InspectedVehCount), 2);
                plantOverallDpv2 = Math.Round((plantOverallDpv2 / InspectedVehCount), 2);
            }

            op.plantValues.Add("Inspection_Dpv");
            op.plantValues.Add(plantOverallDpv1.ToString());
            op.plantValues.Add(plantOnlineDpvForInsp.ToString());
            op.plantValues.Add(plantOfflineDpvForInsp.ToString());

            op.plantValues1.Add("Declaration_Dpv");
            op.plantValues1.Add(plantOverallDpv2.ToString());
            op.plantValues1.Add(plantOnlineDpvForDec.ToString());
            op.plantValues1.Add(plantOfflineDpvForDec.ToString());

            List<decimal> DokPids = tmpScanHis.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();

            int VehCountPlantDok = 0;
            List<decimal> firstFinalVeh = new List<decimal>();
            List<decimal> dokVehicles = new List<decimal>();

            foreach (var item in DokPids)
            {
                //var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == 13);
                //var offline = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_LINE == 12 && x.SCANNED_DATE < result?.SCANNED_DATE);
                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                var offline = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_LINE == _repairOfflineId && x.SCANNED_DATE < result?.SCANNED_DATE);
                if (result != null && result.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && result.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                {
                    firstFinalVeh.Add(item);

                    var nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _finalInspectionValue && x.PK_ID_LINE != _CSInspection);

                    if (nextScan != null)
                    {
                        //if (nextScan.PK_ID_LINE == 10 || nextScan.PK_ID_LINE == 17)
                        if (nextScan.PK_ID_LINE == _kakuInspectionValue || nextScan.PK_ID_LINE == _ppoInspectionValue)
                        {
                            var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue && x.PK_ID_LINE != _CSInspection && x.PK_ID_LINE != _ppoInspectionValue);

                            var kakuDetails = AllVehicles.SingleOrDefault(x => x.PK_ID == item);

                            bool? isKakuDone = false;

                            if (kakuScan == null)
                            {
                                if (kakuDetails.EXPORT_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                                else if (kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }
                            else
                            {
                                if (kakuScan.SCANNED_DATE > kakuDetails.EXPORT_UPDATE && kakuDetails.EXPORT_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                                else if (kakuScan.SCANNED_DATE > kakuDetails.UPDATE_ON && kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }

                            if (isKakuDone == true && offline == null)
                            {
                                dokVehicles.Add(kakuDetails.PK_ID);
                                VehCountPlantDok += 1;
                            }
                        }
                    }
                }
            }

            op.plantValues.Add(InspectedVehCount.ToString());

            if (!ip.format)
            {
                var DokPercentage = DokTotalVehciles == 0 ? 0 : Math.Round((100 * Convert.ToDecimal(VehCountPlantDok) / DokTotalVehciles), 1);
                op.plantValues.Add(DokPercentage.ToString() + "%");
            }
            else
            {
                op.plantValues.Add(VehCountPlantDok.ToString());
            }

            op.plantValues.Add(firstFinalVeh.Count().ToString());

            if (firstFinalVeh.Count > 0)
            {
                var tmpdefectsDok = AllDefectsOnOff.Where(t => firstFinalVeh.Contains(t.PK_ID_VEHICLE)).ToList();
                var defcount = new List<DefectsList>();

                foreach (var item in firstFinalVeh)
                {
                    var scanedDate = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _finalInspectionValue);
                    if (scanedDate != null && scanedDate.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && scanedDate.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                    {
                        var deflist = tmpdefectsDok.Where(x => x.PK_ID_VEHICLE == item && x.OFFLINE == "1").ToList();
                        defcount.AddRange(deflist);
                    }
                }

                foreach (var item in defcount)
                {
                    var shopId = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID_DEFECT).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID_RESP_SHOP;
                    item.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == shopId).DEFECT_RESP_SHOP_NAME.ToString();
                }

                foreach (var item in ip.respMaster)
                {
                    var disVehCount = defcount.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
                    var dok = Math.Round((100 * Convert.ToDecimal((firstFinalVeh.Count - disVehCount)) / firstFinalVeh.Count), 1);
                    op.respWiseCount.dokValues.Add(dok.ToString());
                    op.respWiseCount.offlineVehicles.Add(disVehCount.ToString());
                }

                if (defcount.Count > 0 && ip.dokType != "NONE")
                {
                    List<decimal> allDefects = defcount.Select(x => x.PK_ID_DEFECT).ToList();
                    List<decimal> sumDefects = op.defectSummary.Select(x => x.PK_ID_DEFECT).ToList();
                    List<decimal> exceptList = allDefects.Except(sumDefects).ToList();
                    var obtainedDefects = defcount.Where(t => exceptList.Contains(t.PK_ID_DEFECT)).ToList();

                    foreach (var item in obtainedDefects)
                    {
                        var temporDef = op.defectSummary.Where(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0).ToList();
                        op.defectSummary.RemoveAll(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0);
                        if (temporDef.Count > 0)
                        {
                            item.DOK_Status = temporDef.FirstOrDefault().DOK_Status;
                        }
                        op.defectSummary.Add(item);
                    }
                }
            }

            if (ip.dokType != "NONE")
            {
                op.defectSummary = op.defectSummary.Where(t => firstFinalVeh.Contains(t.PK_ID_VEHICLE)).ToList();

                op.defectSummary.RemoveAll(t => dokVehicles.Contains(t.PK_ID_VEHICLE));

                if (ip.resp != "ALL")
                {
                    var respName = ip.resp;
                    op.defectSummary = op.defectSummary.Where(x => x.SHOP == respName).ToList();
                }

                if (ip.rankName != "ALL")
                {
                    var rankName = ip.rankName;
                    op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
                }

                var testres = op.defectSummary.GroupBy(x => new { x.PK_ID_VEHICLE }).ToList();
                op.defectSummary.Clear();

                foreach (var groupItem in testres)
                {
                    bool groupResult = groupItem.Any(x => x.ONLINE == "1");
                    bool groupResult1 = groupItem.Any(x => x.OFFLINE == "1");
                    if (groupResult && groupResult1)
                    {
                        op.defectSummary.AddRange(groupItem.Where(x => x.ONLINE != "1").ToList());
                    }
                    else
                    {
                        op.defectSummary.AddRange(groupItem);
                    }
                }
            }

            var res = op.defectSummary.GroupBy(x => new { x.DEFECT_REG_LINE, x.INSP_CHECK_ITEM, x.ABNORMAL_CONDITION, x.SHOP, x.RANK, x.BRAND, x.SHIFT ,x.AREA_MAIN,x.DECLARATION_TYPE,x.PK_ID_CHECKITEM}).ToList();

            if (ip.isManager)
            {
                op.DefectWiseList = res.Select(c => new DefectsWiseList()
                {
                    DEFECT_REG_LINE = c.Key.DEFECT_REG_LINE,
                    ISSUE_REG_TYPE = c.FirstOrDefault().ISSUE_REG_TYPE,
                    INSP_CHECK_ITEM = c.Key.INSP_CHECK_ITEM,
                    ABNORMAL_CONDITION = c.Key.ABNORMAL_CONDITION,
                    SHOP = c.Key.SHOP,
                    RANK = c.Key.RANK,
                    ZONE = c.FirstOrDefault().Zone,
                    BRAND = c.Key.BRAND,
                    SHIFT = c.Key.SHIFT,
                    AREA_MAIN=c.Key.AREA_MAIN,
                    DECLARATION_TYPE=c.Key.DECLARATION_TYPE,
                    PK_ID_CHECKITEM=c.Key.PK_ID_CHECKITEM,
                    DEFECT_CATEGORY = c.FirstOrDefault().DEFECT_CATEGORY,
                    ONLINE_DPV = dpvType == "ALL" ? c.Where(x => x.ONLINE == "1").Count() : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : 0,
                    OFFLINE_DPV = dpvType == "ALL" ? c.Where(x => x.OFFLINE == "1").Count() : dpvType != "ALL" && dpvType != "Online" ? c.Where(x => x.OFFLINE == "1").Count() : 0,
                    TOTAL_DPV = dpvType == "ALL" ? (c.Where(x => x.ONLINE == "1").Count() + c.Where(x => x.OFFLINE == "1").Count()) : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : c.Where(x => x.OFFLINE == "1").Count(),
                    PK_ID_DEFECT_D = c.Where(x => x.KAKU == false || x.isManager == false).Select(x => x.PK_ID_DEFECT_D).ToList(),
                }).ToList();
            }
            else
            {
                op.DefectWiseList = res.Select(c => new DefectsWiseList()
                {
                    DEFECT_REG_LINE = c.Key.DEFECT_REG_LINE,
                    ISSUE_REG_TYPE = c.FirstOrDefault().ISSUE_REG_TYPE,
                    INSP_CHECK_ITEM = c.Key.INSP_CHECK_ITEM,
                    ABNORMAL_CONDITION = c.Key.ABNORMAL_CONDITION,
                    SHOP = c.Key.SHOP,
                    RANK = c.Key.RANK,
                    ZONE = c.FirstOrDefault().Zone,
                    BRAND = c.Key.BRAND,
                    SHIFT = c.Key.SHIFT,
                    AREA_MAIN = c.Key.AREA_MAIN,
                    DECLARATION_TYPE = c.Key.DECLARATION_TYPE,
                    PK_ID_CHECKITEM = c.Key.PK_ID_CHECKITEM,
                    DEFECT_CATEGORY = c.FirstOrDefault().DEFECT_CATEGORY,
                    ONLINE_DPV = dpvType == "ALL" ? c.Where(x => x.ONLINE == "1").Count() : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : 0,
                    OFFLINE_DPV = dpvType == "ALL" ? c.Where(x => x.OFFLINE == "1").Count() : dpvType != "ALL" && dpvType != "Online" ? c.Where(x => x.OFFLINE == "1").Count() : 0,
                    TOTAL_DPV = dpvType == "ALL" ? (c.Where(x => x.ONLINE == "1").Count() + c.Where(x => x.OFFLINE == "1").Count()) : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : c.Where(x => x.OFFLINE == "1").Count(),
                    PK_ID_DEFECT_D = c.Where(x => x.KAKU == false).Select(x => x.PK_ID_DEFECT_D).ToList(),
                }).ToList();
            }

            op.DefectWiseList = op.DefectWiseList.OrderByDescending(x => x.TOTAL_DPV).ToList();

            if (ip.dokType != "NONE")
            {
                op.showDok = true;
                op.DefectWiseList.ForEach(x => x.DOK_Status = "NO");
            }

            DefectsWiseList newitem = new DefectsWiseList();
            newitem.BRAND = "Total";
            newitem.ONLINE_DPV = op.DefectWiseList.Sum(x => x.ONLINE_DPV);
            newitem.OFFLINE_DPV = op.DefectWiseList.Sum(x => x.OFFLINE_DPV);
            newitem.TOTAL_DPV = op.DefectWiseList.Sum(x => x.TOTAL_DPV);
            op.DefectWiseList.Add(newitem);

            op.DefectWiseList.RemoveAll(x => x.TOTAL_DPV == 0 && x.ONLINE_DPV == 0 && x.OFFLINE_DPV == 0);

            op.defectSummary = new List<DefectsList>();

            return rc;
        }

        public int GetDateWiseRangeReport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            if (!ip.ReportType)
            {
                rc = GetMonthWiseRangeReport(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            //DateTime F_DATE = DateTime.ParseExact(ip.Date + " 05:45:00", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //DateTime T_DATE = DateTime.ParseExact(ip.toDate + " 05:44:59", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);

            DateTime F_DATE = DateTime.ParseExact(ip.Date + " " + _startTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            DateTime T_DATE = DateTime.ParseExact(ip.toDate + " " + _endTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);

            string FROM_DATE = F_DATE.ToString("yyyy-MM-dd HH:mm:ss");
            string TO_DATE = T_DATE.ToString("yyyy-MM-dd HH:mm:ss");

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
                    defect.MODEL_CD = row["MODEL_CD"].ToString();
                    op.defectSummary.Add(defect);
                }

                if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL")
                {
                    var sfxcds = ip.SuffixIDS;
                    var brandName = ip.brand;
                    op.defectSummary = op.defectSummary.Where(t => t.BRAND == brandName).ToList();
                }
                if (ip.modelID != "ALL")
                {
 				string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);
                var tmpVehicle = op.defectSummary;
                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                 op.defectSummary = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                 //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();
                }
            }
            string shift = ip.Shift;
            var rangeDates = op.rangeDates;

            if (shift != "ALL")
            {
                op.defectSummary = op.defectSummary.Where(x => rangeDates.Any(date => date.shift == shift && x.DATE >= date.timeOne && x.DATE <= date.timeTwo)).ToList();
            }

            var res = op.defectSummary.GroupBy(x => new { x.INSP_CHECK_ITEM, x.ABNORMAL_CONDITION, x.DEFECT_CATEGORY, x.RANK, x.Zone, x.SHOP, x.BRAND }).ToList();

            //op.defectSummary.Clear();

            List<InputDates> calShift = new List<InputDates>();
            calShift = op.rangeDates;

            foreach (var item in res)
            {
                RangeWiseList listItem = new RangeWiseList();
                listItem.INSP_CHECK_ITEM = item.Key.INSP_CHECK_ITEM;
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

        public int GetMonthWiseRangeReport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            getWeekWiseDates(ip.Date, ref op);

            foreach (var item in op.WeekOutput)
            {
                ip.ipDates.AddRange(item.WeekDays);
            }

            int tr = getBewteenDates(ip.ipDates, ref op);
            int shiftcount = 0;
            string year = ip.Date.Substring(0, 4);
            string month = ip.Date.Substring(5, 2);
            string dupMonth = month.ToString().Length == 2 ? month.ToString() : "0" + month.ToString();
            string startingDate = "01-" + dupMonth + "-" + year;
            string endingDate = ip.ipDates[ip.ipDates.Count - 1].Replace(@"/", "-");

            //DateTime F_DATE = DateTime.ParseExact(startingDate + " 05:45:00", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //DateTime T_DATE = DateTime.ParseExact(endingDate + " 05:44:59", "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);


            DateTime F_DATE = DateTime.ParseExact(startingDate + " " + _startTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            DateTime T_DATE = DateTime.ParseExact(endingDate + " " + _endTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);

            string FROM_DATE = F_DATE.ToString("yyyy-MM-dd HH:mm:ss");
            string TO_DATE = T_DATE.ToString("yyyy-MM-dd HH:mm:ss");

            string countQuery = "SELECT COUNT(DISTINCT PK_ID) FROM TB_M_SHIFT_TIMING_MASTER WHERE SHIFT_YEAR = "+ year +@"";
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
                    defect.MODEL_CD = row["MODEL_CD"].ToString();
                    op.defectSummary.Add(defect);
                }

                string shift = ip.Shift;
                var rangeDates = op.rangeDates;

                if (shift != "ALL")
                {
                    op.defectSummary = op.defectSummary
                        .Where(x => rangeDates.Any(date => date.shift == shift && x.DATE >= date.timeOne && x.DATE <= date.timeTwo))
                        .ToList();
                }

                if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL")
                {
                    var sfxcds = ip.SuffixIDS;
                    var brandName = ip.brand;
                    op.defectSummary = op.defectSummary.Where(t => t.BRAND == brandName).ToList();
                }
                if (ip.modelID != "ALL")
                {
                    string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                    List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                    rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    var modelId = Convert.ToInt32(ip.modelID);
                    var tmpVehicle = op.defectSummary;
                    foreach (var item in tmpkat)
                    {
                        if (item.KATASHIKI_CD.Contains("-"))
                        {
                            item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                        }
                    }
                    foreach (var vehicle in tmpVehicle)
                    {
                        if (vehicle.MODEL_CD.Contains("-"))
                        {
                            vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                        }
                    }
                    var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                    var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                    op.defectSummary = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                }
            }

            var res = op.defectSummary.GroupBy(x => new { x.INSP_CHECK_ITEM, x.ABNORMAL_CONDITION, x.DEFECT_CATEGORY, x.RANK, x.Zone, x.SHOP, x.BRAND }).ToList();

            op.defectSummary.Clear();

            List<InputDates> calShift = new List<InputDates>();
            calShift = op.rangeDates;

            List<WeekDaysList> WeekNo = new List<WeekDaysList>();
            WeekNo = op.WeekOutput;

            foreach (var item in res)
            {
                RangeWiseList listItem = new RangeWiseList();
                listItem.INSP_CHECK_ITEM = item.Key.INSP_CHECK_ITEM;
                listItem.ABNORMAL_CONDITION = item.Key.ABNORMAL_CONDITION;
                listItem.DEFECT_CATEGORY = item.Key.DEFECT_CATEGORY;
                listItem.RANK = item.Key.RANK;
                listItem.ZONE = item.Key.Zone;
                listItem.SHOP = item.Key.SHOP;
                listItem.BRAND = item.Key.BRAND;

                item.ToList().ForEach(z => z.DOK_Status = calShift.SingleOrDefault(x => x.timeOne <= z.DATE && x.timeTwo >= z.DATE)?.shift);

                if (WeekNo.Count > 0 && WeekNo[0].WeekStart.Substring(2, 1) == "/")
                {
                    item.ToList().ForEach(z => z.PhotoPath = WeekNo.SingleOrDefault(x => DateTime.ParseExact(x.WeekStart, "dd/MM/yyyy", CultureInfo.InvariantCulture).Date
                <= (z.DATE ?? DateTime.Now).Date && DateTime.ParseExact(x.WeekEnd, "dd/MM/yyyy", CultureInfo.InvariantCulture).Date >= (z.DATE ?? DateTime.Now).Date).WeekNo);
                }
                if (WeekNo.Count > 0 && WeekNo[0].WeekStart.Substring(2, 1) == "-")
                {
                    item.ToList().ForEach(z => z.PhotoPath = WeekNo.SingleOrDefault(x => DateTime.ParseExact(x.WeekStart, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date
                <= (z.DATE ?? DateTime.Now).Date && DateTime.ParseExact(x.WeekEnd, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date >= (z.DATE ?? DateTime.Now).Date).WeekNo);
                }

                //foreach (var Week in op.WeekOutput)
                //{
                //    listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "W").Count());
                //    listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "Y").Count());
                //    listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "O").Count());
                //}
                if (shiftcount > 2)
                {
                    foreach (var Week in op.WeekOutput)
                    {
                        switch (ip.Shift)
                        {
                            case "ALL":
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "W").Count());
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "Y").Count());
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "O").Count());
                                break;
                            case "W":
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "W").Count());
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                break;
                            case "Y":
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "Y").Count());
                                listItem.defCount.Add(0);
                                break;
                            case "O":
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(0);
                                listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "O").Count());
                                break;
                            default:
                                throw new ArgumentException("Invalid shift code");
                        }
                    }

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
                    if (WeekNo.Count > 0 && WeekNo[0].WeekStart.Substring(2, 1) == "/")
                    {
                        item.ToList().ForEach(z => z.PhotoPath = WeekNo.SingleOrDefault(x => DateTime.ParseExact(x.WeekStart, "dd/MM/yyyy", CultureInfo.InvariantCulture).Date
                    <= (z.DATE ?? DateTime.Now).Date && DateTime.ParseExact(x.WeekEnd, "dd/MM/yyyy", CultureInfo.InvariantCulture).Date >= (z.DATE ?? DateTime.Now).Date).WeekNo);
                    }
                    if (WeekNo.Count > 0 && WeekNo[0].WeekStart.Substring(2, 1) == "-")
                    {
                        item.ToList().ForEach(z => z.PhotoPath = WeekNo.SingleOrDefault(x => DateTime.ParseExact(x.WeekStart, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date
                    <= (z.DATE ?? DateTime.Now).Date && DateTime.ParseExact(x.WeekEnd, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date >= (z.DATE ?? DateTime.Now).Date).WeekNo);
                    }
                    foreach (var Week in op.WeekOutput)
                    {
                        listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "W").Count());
                        listItem.defCount.Add(item.Where(x => x.PhotoPath == Week.WeekNo && x.DOK_Status == "Y").Count());
                    }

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

            op.rangeOutput.Add(list);
            return rc;
        }

        ///Export
        public int GetVehicleDefectListExport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            if (ip.isVin || ip.isBody)
            {
                rc = GetVehicleDefectListVINBodyExport(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            if (!ip.ReportType)
            {
                rc = GetVehicleDefectListDWiseExport(ref ip, ref op);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                return rc;
            }

            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            var FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
            var TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss") + ".999";

            List<DateTime> Dates1 = getDates(ip.Date, "2", "5");
            var shiftone = Dates1[0];
            var shifttwo = Dates1[1];

            List<VW_R_VEH_PR_SCAN_HIST> tmpHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "Where SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            tmpHistory = tmpHistory.Where(x => x.PK_ID_LINE == _ppoInspectionValue).ToList();

            string VehiclePkId = string.Join(",", tmpHistory.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());

            if (VehiclePkId == "")
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehiclePkId + " ) AND PK_ID_DIVISION="+ip.DivisionId+" ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpScanHis.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";
            string tmpCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";

            if (ip.suffix != "ALL")
            {
                whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
                whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            }

            if (ip.color != "ALL")
            {
                whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            }
            //if (ip.modelID != "ALL")
            //{
            //    whereCondition += " and MODEL_CD = '" + ip.modelID + "' ";
            //}

            List<VW_R_VEHICLE> AllVehicles = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, tmpCondition, ref AllVehicles);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var vehicle in tmpVehicle)
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            List<TB_M_ENGINE_TYPE> tmpEngine = new List<TB_M_ENGINE_TYPE>();
            whereCondition = "WHERE IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki) )).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color != "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki) )).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if (ip.suffix != "ALL" && (ip.color == "ALL" || ip.color != "ALL") && tmpVehicle.Count > 0)
            {
                var sfxid = ip.suffix;
                var colorid = ip.color;
                tmpVehicle = ip.color != "ALL" ? tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD) && colorid.Contains(t.COLOR_CD)).ToList() : tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            int InspectedVehCount = tmpHistory.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
            ///tocheck
            if (ip.isVin)
            {
                string vinNo = ip.Vin;
                tmpVehicle = tmpVehicle.Where(x => x.VIN == vinNo).ToList();
            }
            else if (ip.isBody)
            {
                string bodyNo = ip.BodyNo;
                tmpVehicle = tmpVehicle.Where(x => x.BODY_NO == bodyNo).ToList();
            }

            if (ip.modelID != "ALL")
            {
                string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);

                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                tmpVehicle = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();
            }

            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION=" + ip.DivisionId;

            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }

            whereCondition += " AND DEFECT_NO not like '%CS%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE DESC";

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                            && x.PK_ID_LINE == _ppoInspectionValue
                                            && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                if (result == false)
                {
                    DefectEmptyPKIDS.Add(item.PK_ID);
                }
            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            var forDokDefects = tmpDefectSummary;
            tmpDefectSummary = tmpDefectSummary.Where(x => x.CREATED_DATE >= Convert.ToDateTime(FROM_DATE) && x.CREATED_DATE <= Convert.ToDateTime(TO_DATE)).ToList();

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", forDokDefects.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " )";// AND PK_ID_DIVISION=" + ip.DivisionId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();

            decimal shiftyear = decimal.Parse(ip.year.ToString());

            var frontDates = tmpDefectSummary.Select(x => x.CREATED_DATE?.ToString("dd/MM/yyyy")).Distinct().ToList();
            List<string> frDates;

            var IpDate = ip.Date.Replace('-', '/');

            if (frontDates.Contains(IpDate))
            {
                frDates = frontDates;
            }
            else
            {
                frDates = new List<string> { IpDate };
            }

            var ResultTimings = getShiftTimings(frDates);
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE)?.shift;
                defect.DATE = item.CREATED_DATE;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.AREA_MAIN = (item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3 || item.DECLARATION_TYPE == 4) ? item.VEHICLE_AREA : string.Empty;
                defect.KAKU = selVehicle.KAKU_STATUS;
                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                    if (result != null)
                    {
                        nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue);

                        if (nextScan == null)
                        {
                            nextScan = new VW_R_VEH_PR_SCAN_HIST();
                            nextScan.SCANNED_DATE = DateTime.Now;
                            //nextScan.PK_ID_LINE = 10;
                            nextScan.PK_ID_LINE = _kakuInspectionValue;
                        }

                        //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                        kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                        if (kakuScan == null)
                        {
                            kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                            kakuScan.SCANNED_DATE = DateTime.Now;
                        }
                    }

                    //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                    offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                op.defectSummary.Add(defect);
            }

            var allDefectsTemp = forDokDefects.Select(x => x.PK_ID).ToList();
            var tempDefects = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            var diff = allDefectsTemp.Except(tempDefects).ToList();
            var diffList = forDokDefects.Where(x => diff.Contains(x.PK_ID)).ToList();
            List<DefectsList> AllDefectsOnOff = new List<DefectsList>();
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in diffList)
            {
                DefectsList defect = new DefectsList();

                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.DATE = item.CREATED_DATE;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.KAKU = selVehicle.KAKU_STATUS;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                    if (result != null)
                    {
                        nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue);

                        if (nextScan == null)
                        {
                            nextScan = new VW_R_VEH_PR_SCAN_HIST();
                            nextScan.SCANNED_DATE = DateTime.Now;
                            //nextScan.PK_ID_LINE = 10;
                            nextScan.PK_ID_LINE = _kakuInspectionValue;
                        }

                        //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);

                        kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                        if (kakuScan == null)
                        {
                            kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                            kakuScan.SCANNED_DATE = DateTime.Now;
                        }
                    }

                    //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                    offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                AllDefectsOnOff.Add(defect);
            }

            AllDefectsOnOff.AddRange(op.defectSummary);

            if (ip.dokType == "NONE" && ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.dokType == "NONE" && ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            op.defectSummary = op.defectSummary.OrderBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();
            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");
            op.respWiseCount.dokValues.Add("DOK");
            op.respWiseCount.offlineVehicles.Add("OFFLINE_VEHICLES");

            var reslt = tmpScanHis.GroupBy(x => x.PK_ID_VEHICLE).ToList();

            var countitem = reslt.Select(T => new { item = tmpScanHis.FirstOrDefault(x => x.PK_ID_PROCESS == 0 && x.PK_ID_VEHICLE == T.Key && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue) }).ToList();

            countitem.RemoveAll(x => x.item == null);

            var DokTotalVehciles = countitem.Where(x => x.item.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && x.item.SCANNED_DATE <= Convert.ToDateTime(TO_DATE)).Count();

            var dpvType = ip.DpvType;

            if (!ip.format)
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                            online = Math.Round((online / InspectedVehCount), 2);
                            op.respWiseCount.Onlinevalue.Add(online.ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                            Offline = Math.Round((Offline / InspectedVehCount), 2);
                            op.respWiseCount.Offlinevalue.Add(Offline.ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                        online = Math.Round((online / InspectedVehCount), 2);
                        op.respWiseCount.Onlinevalue.Add(online.ToString());

                        decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                        Offline = Math.Round((Offline / InspectedVehCount), 2);
                        op.respWiseCount.Offlinevalue.Add(Offline.ToString());

                    }
                }
            }
            else
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
            }

            decimal plantOnlineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOfflineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOverallDpv1 = plantOnlineDpvForInsp + plantOfflineDpvForInsp;

            decimal plantOnlineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOfflineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOverallDpv2 = plantOnlineDpvForDec + plantOfflineDpvForDec;

            if (!ip.format)
            {
                plantOnlineDpvForInsp = Math.Round((plantOnlineDpvForInsp / InspectedVehCount), 2);
                plantOfflineDpvForInsp = Math.Round((plantOfflineDpvForInsp / InspectedVehCount), 2);
                plantOverallDpv1 = Math.Round((plantOverallDpv1 / InspectedVehCount), 2);

                plantOnlineDpvForDec = Math.Round((plantOnlineDpvForDec / InspectedVehCount), 2);
                plantOfflineDpvForDec = Math.Round((plantOfflineDpvForDec / InspectedVehCount), 2);
                plantOverallDpv2 = Math.Round((plantOverallDpv2 / InspectedVehCount), 2);
            }

            op.plantValues.Add("Inspection_Dpv");
            op.plantValues.Add(plantOverallDpv1.ToString());
            op.plantValues.Add(plantOnlineDpvForInsp.ToString());
            op.plantValues.Add(plantOfflineDpvForInsp.ToString());

            op.plantValues1.Add("Declaration_Dpv");
            op.plantValues1.Add(plantOverallDpv2.ToString());
            op.plantValues1.Add(plantOnlineDpvForDec.ToString());
            op.plantValues1.Add(plantOfflineDpvForDec.ToString());

            List<decimal> DokPids = tmpScanHis.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();

            List<decimal> dokVehicles = new List<decimal>();
            List<decimal> firstExportVeh = new List<decimal>();
            List<tupleDateandVeh> tupleVeh = new List<tupleDateandVeh>();

            foreach (var item in DokPids)
            {
                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);

                if (result != null && result.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && result.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                {
                    firstExportVeh.Add(item);

                    var nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue && x.PK_ID_LINE != 3);

                    if (ip.dokType != "NONE")
                    {
                        tupleDateandVeh tmpTuple = new tupleDateandVeh();
                        tmpTuple.PK_ID_VEH = item;
                        tmpTuple.DOK_DATE = result.SCANNED_DATE;
                        tupleVeh.Add(tmpTuple);
                    }

                    if (nextScan != null)
                    {
                        //if (nextScan.PK_ID_LINE == 10)
                        if (nextScan.PK_ID_LINE == _kakuInspectionValue)
                        {
                            //var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10 && x.PK_ID_LINE != 3);
                            var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue && x.PK_ID_LINE != 3);
                            var kakuDetails = AllVehicles.SingleOrDefault(x => x.PK_ID == item);

                            bool? isKakuDone = false;

                            if (kakuScan == null)
                            {
                                if (kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }
                            else
                            {
                                if (kakuScan.SCANNED_DATE > kakuDetails.UPDATE_ON && kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }

                            if (isKakuDone == true)
                            {
                                dokVehicles.Add(kakuDetails.PK_ID);
                                op.defectSummary.Where(x => x.PK_ID_VEHICLE == kakuDetails.PK_ID).ToList().ForEach(c => c.DOK_Status = "YES");
                            }
                        }
                    }
                }
            }

            if (ip.dokType != "NONE")
            {
                List<decimal> defectVehicles = op.defectSummary.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();
                List<decimal> AdditionList = dokVehicles.Except(defectVehicles).ToList();

                List<decimal> newList = new List<decimal>();
                defectVehicles.AddRange(AdditionList);
                newList.AddRange(defectVehicles);

                List<decimal> secList = firstExportVeh.Except(newList).ToList();
                foreach (var katcode in ip.linkSfx)
                {
                    if (katcode.Katashiki.Contains("-"))
                    {
                        katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                    }
                }
                foreach (var item in AdditionList)
                {
                    DefectsList defect = new DefectsList();

                    var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item);
                    defect.VIN = selVehicle.VIN;
                    defect.PK_ID_VEHICLE = selVehicle.PK_ID;
                    defect.BODY_NO = selVehicle.BODY_NO;
                    defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                    defect.COLOR = selVehicle.COLOR_CD;
                    defect.MODEL = selVehicle.MODEL_CD;
                    var modelkat = selVehicle.MODEL_CD;
                    if (selVehicle.MODEL_CD.Contains("-"))
                    {
                        modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                    }
                    defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                    defect.KAKU = selVehicle.KAKU_STATUS;
                    defect.ONLINE = "0";
                    defect.OFFLINE = "0";
                    defect.DOK_Status = "YES";
                    defect.DeclarationType = 0;
                    op.defectSummary.Add(defect);
                }
                foreach (var katcode in ip.linkSfx)
                {
                    if (katcode.Katashiki.Contains("-"))
                    {
                        katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                    }
                }
                foreach (var item in secList)
                {
                    DefectsList defect = new DefectsList();

                    var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item);
                    defect.VIN = selVehicle.VIN;
                    defect.PK_ID_VEHICLE = selVehicle.PK_ID;
                    defect.BODY_NO = selVehicle.BODY_NO;
                    defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                    defect.COLOR = selVehicle.COLOR_CD;
                    defect.MODEL = selVehicle.MODEL_CD;
                    var modelkat = selVehicle.MODEL_CD;
                    if (selVehicle.MODEL_CD.Contains("-"))
                    {
                        modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                    }
                    defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                    defect.KAKU = selVehicle.KAKU_STATUS;
                    defect.ONLINE = "0";
                    defect.OFFLINE = "0";
                    defect.DOK_Status = "NO";
                    defect.DeclarationType = 0;
                    op.defectSummary.Add(defect);
                }

                op.showDok = true;

                op.defectSummary = op.defectSummary.Where(t => firstExportVeh.Contains(t.PK_ID_VEHICLE)).ToList();
            }

            op.plantValues.Add(InspectedVehCount.ToString());

            if (!ip.format)
            {
                var DokPercentage = DokTotalVehciles == 0 ? 0 : Math.Round((100 * Convert.ToDecimal(dokVehicles.Count()) / DokTotalVehciles), 1);
                op.plantValues.Add(DokPercentage.ToString() + "%");
            }
            else
            {
                op.plantValues.Add(dokVehicles.Count().ToString());
            }

            op.plantValues.Add(firstExportVeh.Count().ToString());

            if (firstExportVeh.Count > 0)
            {
                var tmpdefectsDok = AllDefectsOnOff.Where(t => firstExportVeh.Contains(t.PK_ID_VEHICLE)).ToList();
                var defcount = new List<DefectsList>();

                foreach (var item in firstExportVeh)
                {
                    var scanedDate = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    if (scanedDate != null && scanedDate.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && scanedDate.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                    {
                        var deflist = tmpdefectsDok.Where(x => x.PK_ID_VEHICLE == item && x.OFFLINE == "1").ToList();
                        defcount.AddRange(deflist);
                    }
                }

                foreach (var item in defcount)
                {
                    var shopId = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID_DEFECT).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID_RESP_SHOP;
                    item.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == shopId).DEFECT_RESP_SHOP_NAME.ToString();
                }

                foreach (var item in ip.respMaster)
                {
                    var disVehCount = defcount.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
                    var dok = Math.Round((100 * Convert.ToDecimal((firstExportVeh.Count - disVehCount)) / firstExportVeh.Count), 1);
                    op.respWiseCount.dokValues.Add(dok.ToString());
                    op.respWiseCount.offlineVehicles.Add(disVehCount.ToString());
                }

                if (ip.dokType != "NONE")
                {
                    if (defcount.Count > 0)
                    {
                        List<decimal> allDefects = defcount.Select(x => x.PK_ID_DEFECT).ToList();
                        List<decimal> sumDefects = op.defectSummary.Select(x => x.PK_ID_DEFECT).ToList();
                        List<decimal> exceptList = allDefects.Except(sumDefects).ToList();
                        var obtainedDefects = defcount.Where(t => exceptList.Contains(t.PK_ID_DEFECT)).ToList();

                        foreach (var item in obtainedDefects)
                        {
                            var temporDef = op.defectSummary.Where(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0).ToList();
                            op.defectSummary.RemoveAll(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0);
                            if (temporDef.Count > 0)
                            {
                                item.DOK_Status = temporDef.FirstOrDefault().DOK_Status;
                            }
                            op.defectSummary.Add(item);
                        }
                    }

                    foreach (var vehicle in firstExportVeh)
                    {
                        var TmpResult = tupleVeh.Find(x => x.PK_ID_VEH == vehicle)?.DOK_DATE;
                        op.defectSummary.Where(x => x.PK_ID_VEHICLE == vehicle).ToList()
                            .ForEach(x => { x.DATE = TmpResult;
                                x.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= TmpResult && x.timeTwo >= TmpResult).shift; });
                    }
                }
            }

            op.defectSummary = op.defectSummary.OrderByDescending(x => x.DATE).ThenBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();

            if (ip.dokType != "NONE" && ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.dokType != "NONE" && ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            if (ip.dokType != "NONE" && ip.DpvType == "ALL")
            {
                if (ip.isDesc || ip.area != "ALL" || ip.zone != "ALL" || ip.categoryName != "ALL"
                    || ip.rankName != "ALL" || ip.resp != "ALL" || ip.decisionType != "ALL")
                {
                    op.defectSummary.RemoveAll(x => x.ONLINE == "0" && x.OFFLINE == "0");
                }
            }

            if (ip.dokType != "NONE" && ip.dokType != "BOTH")
            {
                if (ip.dokType == "DOK")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.DOK_Status == "YES").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.DOK_Status == "NO").ToList();
                    var testres = op.defectSummary.GroupBy(x => new { x.PK_ID_VEHICLE }).ToList();
                    op.defectSummary.Clear();

                    foreach (var groupItem in testres)
                    {
                        bool groupResult = groupItem.Any(x => x.ONLINE == "1");
                        bool groupResult1 = groupItem.Any(x => x.OFFLINE == "1");
                        if (groupResult && groupResult1)
                        {
                            op.defectSummary.AddRange(groupItem.Where(x => x.ONLINE != "1").ToList());
                        }
                        else
                        {
                            op.defectSummary.AddRange(groupItem);
                        }
                    }
                }
            }

            if (ip.DpvType != "ALL")
            {
                if (ip.DpvType == "Online")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.ONLINE == "1").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.OFFLINE == "1").ToList();
                }
            }

            DefectsList newitem = new DefectsList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.ONLINE = op.defectSummary.Where(x => x.ONLINE == "1").Count().ToString();
            newitem.OFFLINE = op.defectSummary.Where(x => x.OFFLINE == "1").Count().ToString();
            newitem.DOK_Status = "";
            newitem.KAKU = null;
            op.defectSummary.Add(newitem);

            return rc;
        }

        public int GetVehicleDefectListVINBodyExport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            if (ip.isVin)
            {
                whereCondition = "WHERE VIN = '" + ip.Vin + "'";
            }
            else if (ip.isBody)
            {
                whereCondition = "WHERE BODY_NO = '" + ip.BodyNo + "'";
            }

            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }
            foreach (var vehicle in tmpVehicle) 
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION="+ip.DivisionId+" ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION=" + ip.DivisionId;

            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }

            whereCondition += " AND DEFECT_NO NOT like '%CS%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE DESC";

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                            && x.PK_ID_LINE == _ppoInspectionValue
                                            && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                if (result == false)
                {
                    DefectEmptyPKIDS.Add(item.PK_ID);
                }

            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", tmpDefectSummary.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " ) AND PK_ID_DIVISION=" + ip.DivisionId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();

            var frontDates = tmpDefectSummary.Select(x => x.CREATED_DATE?.ToString("dd/MM/yyyy")).Distinct().ToList();

            List<string> frDates;

            var IpDate = ip.Date.Replace('-', '/');

            if (frontDates.Contains(IpDate))
            {
                frDates = frontDates;
            }
            else
            {
                frDates = new List<string> { IpDate };
            }

            var ResultTimings = getShiftTimings(frDates);
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                var selVehicle = tmpVehicle.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.DATE = item.CREATED_DATE;
                defect.SHIFT = ResultTimings.SingleOrDefault(x => x.timeOne <= item.CREATED_DATE && x.timeTwo >= item.CREATED_DATE)?.shift;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.VIN = selVehicle.VIN;
                defect.BODY_NO = selVehicle.BODY_NO;
                defect.SUFFIX = selVehicle.MANUAL_CD == "#" ? selVehicle.SUFFIX_CD : selVehicle.SUFFIX_CD + selVehicle.MANUAL_CD;
                defect.COLOR = selVehicle.COLOR_CD;
                defect.MODEL = selVehicle.MODEL_CD;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.lineNumber = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).DISPLAY_SEQUENCE;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                    defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                defect.ACTUAL_VALUE = item.ACTUAL_VALUE == null ? "" : item.ACTUAL_VALUE;
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                    defect.rankNumber = ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE;
                }
                else
                {
                    var tmpAct = itemshop.FirstOrDefault(x => x.ACTUAL_VALUE != null && x.ACTUAL_VALUE.Trim() != "");
                    if (tmpAct != null)
                    {
                        defect.ACTUAL_VALUE = tmpAct.ACTUAL_VALUE;
                    }
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop[0].PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DEFECT_RANK_NAME;
                    defect.rankNumber = itemshop[0].PK_ID_RANK == null ? ip.rankMaster.SingleOrDefault(x => x.DEFECT_RANK_NAME == item.DEFECT_RANK).DISPLAY_SEQUENCE : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop[0].PK_ID_RANK)).DISPLAY_SEQUENCE;
                }
                defect.AREA_MAIN = (item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3 || item.DECLARATION_TYPE == 4) ? item.VEHICLE_AREA : string.Empty;
                defect.KAKU = selVehicle.KAKU_STATUS;

                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;
                defect.DeclarationType = item.DECLARATION_TYPE;

                if (!string.IsNullOrEmpty(item.DEFECT_PHOTO_PATH))
                {
                    System.IO.FileInfo syncFile = new System.IO.FileInfo(item.DEFECT_PHOTO_PATH);
                    if (!syncFile.Exists)
                    {
                        item.DEFECT_PHOTO_PATH = "";
                    }
                }

                defect.PhotoPath = (item.DEFECT_PHOTO_PATH == null || item.DEFECT_PHOTO_PATH.Trim() == "") ? string.Empty : item.DEFECT_PHOTO_PATH;

                if (item.IS_CLOSED == true)
                {
                    var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                    if (result != null)
                    {
                        nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue);

                        if (nextScan == null)
                        {
                            nextScan = new VW_R_VEH_PR_SCAN_HIST();
                            nextScan.SCANNED_DATE = DateTime.Now;
                            //nextScan.PK_ID_LINE = 10;
                            nextScan.PK_ID_LINE = _kakuInspectionValue;
                        }

                        //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                        kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                        if (kakuScan == null)
                        {
                            kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                            kakuScan.SCANNED_DATE = DateTime.Now;
                        }
                    }

                    //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                    offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }

                op.defectSummary.Add(defect);
            }

            if (ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            op.defectSummary = op.defectSummary.OrderBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();
            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");

            var dpvType = ip.DpvType;

            foreach (var item in ip.respMaster)
            {
                if (dpvType != "ALL")
                {
                    if (dpvType == "Online")
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(0.ToString());
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(0.ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
                else
                {
                    op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                    op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                    op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                }
            }

            if (ip.DpvType != "ALL")
            {
                if (ip.DpvType == "Online")
                {
                    op.defectSummary = op.defectSummary.Where(x => x.ONLINE == "1").ToList();
                }
                else
                {
                    op.defectSummary = op.defectSummary.Where(x => x.OFFLINE == "1").ToList();
                }
            }

            op.defectSummary = op.defectSummary.OrderByDescending(x => x.DATE).ThenBy(x => x.BODY_NO).ThenBy(x => x.lineNumber).ThenBy(x => x.rankNumber).ToList();

            DefectsList newitem = new DefectsList();
            newitem.BRAND = "Total";
            newitem.DATE = null;
            newitem.ONLINE = op.defectSummary.Where(x => x.ONLINE == "1").Count().ToString();
            newitem.OFFLINE = op.defectSummary.Where(x => x.OFFLINE == "1").Count().ToString();
            newitem.DOK_Status = "";
            newitem.KAKU = null;
            op.defectSummary.Add(newitem);

            return rc;
        }

        public int GetVehicleDefectListDWiseExport(ref GetVehicleDefectListIP ip, ref GetVehicleDefectListOP op)
        {
            Initialize(ip);
            List<DateTime> Dates = getDates(ip.Date, ip.Shift, ip.qtrId);
            var FROM_DATE = Dates[0].ToString("yyyy-MM-dd HH:mm:ss");
            var TO_DATE = Dates[1].ToString("yyyy-MM-dd HH:mm:ss") + ".999";

            List<VW_R_VEH_PR_SCAN_HIST> tmpHistory = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "Where SCANNED_DATE >= '" + FROM_DATE + "' and SCANNED_DATE <= '" + TO_DATE + "' AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHistory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            tmpHistory = tmpHistory.Where(x => x.PK_ID_LINE == _ppoInspectionValue).ToList();

            string VehiclePkId = string.Join(",", tmpHistory.Select(x => x.PK_ID_VEHICLE).Distinct().ToArray());

            if (VehiclePkId == "")
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<VW_R_VEH_PR_SCAN_HIST> tmpScanHis = new List<VW_R_VEH_PR_SCAN_HIST>();
            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehiclePkId + " ) AND PK_ID_DIVISION="+ip.DivisionId+" ORDER BY SCANNED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpScanHis);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpScanHis.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            whereCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";
            string tmpCondition = "WHERE PK_ID in ( " + VehiclePkId + " ) ";

            if (ip.suffix != "ALL")
            {
                whereCondition += " and SUFFIX_CD = '" + ip.suffix + "' ";
                whereCondition += " and MANUAL_CD = '" + ip.manual + "' ";
            }

            if (ip.color != "ALL")
            {
                whereCondition += " and COLOR_CD = '" + ip.color + "' ";
            }

            //if (ip.modelID != "ALL")
            //{
            //    whereCondition += " and MODEL_CD = '" + ip.modelID + "' ";
            //}

            List<VW_R_VEHICLE> AllVehicles = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, tmpCondition, ref AllVehicles);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            foreach (var vehicle in tmpVehicle) 
            {
                if (vehicle.MODEL_CD.Contains("-"))
                {
                    vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                }
            }
            if (ip.modelID != "ALL")
            {
                string whereCondition1 = "WHERE PK_ID > 0 and IS_ACTIVE=1 AND PK_ID_MODEL = " + ip.modelID + " ";
                List<TB_M_KATASHIKI_MASTER> tmpkat = new List<TB_M_KATASHIKI_MASTER>();
                rc = dbc.Select(ref errorMessage, whereCondition1, ref tmpkat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var modelId = Convert.ToInt32(ip.modelID);

                foreach (var item in tmpkat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                foreach (var vehicle in tmpVehicle)
                {
                    if (vehicle.MODEL_CD.Contains("-"))
                    {
                        vehicle.MODEL_CD = vehicle.MODEL_CD.Replace("-", "");
                    }
                }

                var katashikiCodes = tmpkat.Select(k => k.KATASHIKI_CD).Distinct().ToList();
                var katashikiCodes1 = tmpVehicle.Select(k => k.MODEL_CD).Distinct().ToList();
                tmpVehicle = tmpVehicle.Where(tv => !string.IsNullOrEmpty(tv.MODEL_CD) && katashikiCodes.Any(kc => kc == tv.MODEL_CD.Trim())).ToList();
                //tmpVehicle = tmpVehicle.Where(tv => katashikiCodes.Contains(tv.MODEL_CD)).ToList();
            }

            List<TB_M_ENGINE_TYPE> tmpEngine = new List<TB_M_ENGINE_TYPE>();
            whereCondition = "WHERE IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color == "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if ((ip.brand != "ALL" || ip.Engine != "ALL") && ip.suffix == "ALL" && ip.color != "ALL" && tmpVehicle.Count > 0)
            {
                var sfxcds = ip.SuffixIDS;
                var brandName = ip.brand;
                string Engine = ip.Engine;
                List<LinkSufBrd> SufKat;
                if (brandName != "ALL")
                {
                    SufKat = ip.linkSfx.Where(l => l.BrandName == brandName).ToList();
                }
                else
                {
                    SufKat = ip.linkSfx.Where(l => sfxcds.Contains(l.SuffixCd)).ToList();
                }
                if (Engine != "ALL")
                {
                    var engineName = tmpEngine.FirstOrDefault(l => l.PK_ID == Convert.ToDecimal(Engine))?.ENGINE_NAME.Trim();
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki) )).ToList();
                    if (!string.IsNullOrWhiteSpace(engineName) && tmpVehicle != null) { tmpVehicle = tmpVehicle.Where(l => !string.IsNullOrWhiteSpace(l.ENG_PREFIX) && l.ENG_PREFIX.Trim().Contains(engineName)).ToList(); }
                }
                else
                {
                    tmpVehicle = tmpVehicle.Where(tv => SufKat.Any(sk => tv.SUFFIX_CD.Contains(sk.SuffixCd) && tv.MODEL_CD.Contains(sk.Katashiki))).ToList();
                }
                //tmpVehicle = tmpVehicle.Where(t => sfxcds.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }
            if (ip.suffix != "ALL" && (ip.color == "ALL" || ip.color != "ALL") && tmpVehicle.Count > 0)
            {
                var sfxid = ip.suffix;
                var colorid = ip.color;
                tmpVehicle = ip.color != "ALL" ? tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD) && colorid.Contains(t.COLOR_CD)).ToList() : tmpVehicle.Where(t => sfxid.Contains(t.SUFFIX_CD)).ToList();
                List<decimal> vehtable = tmpVehicle.Select(x => x.PK_ID).ToList();
                tmpScanHis = tmpScanHis.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
                tmpHistory = tmpHistory.Where(x => vehtable.Contains(x.PK_ID_VEHICLE)).ToList();
            }

            //int InspectedVehCount = tmpHistory.Where(x => x.ACTION_INITIATED != 0 && x.PK_ID_PROCESS == 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
            int InspectedVehCount = tmpHistory.Where(x => x.ACTION_INITIATED != 0).Select(x => x.PK_ID_VEHICLE).Distinct().Count();

            if (tmpVehicle.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string VehPkIds = string.Join(",", tmpVehicle.Select(x => x.PK_ID).ToArray());

            whereCondition = "WHERE PK_ID_VEHICLE in ( " + VehPkIds + " ) AND PK_ID_DIVISION=" + ip.DivisionId;

            if (ip.zone != "ALL")
            {
                whereCondition += " and VEHICLE_ZONE = '" + ip.zone + "' ";
            }

            if (ip.categoryName != "ALL")
            {
                whereCondition += " and DEFECT_CATAGORY = '" + ip.categoryName + "' ";
            }

            if (ip.decisionType != "ALL")
            {
                whereCondition += " and DECLARATION_TYPE in (" + ip.decisionType + ") ";
            }
            else
            {
                whereCondition += " and DECLARATION_TYPE in (1,2,3,4,7,9) ";
            }

            if (ip.lineId != "ALL")
            {
                whereCondition += " AND DEFECT_NO like '%" + ip.lineId + "%'";
            }

            if (ip.Description != "")
            {
                whereCondition += " AND (DEFECT_DESCRIPTION like '%" + ip.Description + "%' or INSPECTION_CHECK_ITEM like '%" + ip.Description + "%')";
            }

            whereCondition += " AND DEFECT_NO not like '%CS%' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC";

            List<VW_R_VEH_DEFECT_H> tmpDefectSummary = new List<VW_R_VEH_DEFECT_H>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (ip.area != "ALL")
            {
                var areaName = ip.area;
                tmpDefectSummary.RemoveAll(x => x.DECLARATION_TYPE != 1 && x.VEHICLE_AREA != areaName);

                var areaID = Convert.ToInt32(ip.areaPKId);
                List<string> areaNames = ip.areaMaster.Where(x => x.PK_ID_AREA_MAIN == areaID).Select(x => x.AREA_NAME).ToList();
                tmpDefectSummary.RemoveAll(t => !areaNames.Contains(t.VEHICLE_AREA) && t.DECLARATION_TYPE == 1);
            }

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string defPkId = string.Join(",", tmpDefectSummary.Select(b => b.PK_ID).ToArray());

            List<VW_R_VEH_DEFECT_D> tmpDefects = new List<VW_R_VEH_DEFECT_D>();
            whereCondition = "Where PK_ID_VEH_DEFECT in ( " + defPkId + " ) order by CREATED_DATE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefects);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<decimal> DefectPKIDS = tmpDefects.Where(x => x.REINSPECTION_DECISION.ToLower() == "not a defect").Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            tmpDefectSummary = tmpDefectSummary.Where(t => !DefectPKIDS.Contains(t.PK_ID)).ToList();
            tmpDefects = tmpDefects.Where(t => !DefectPKIDS.Contains(t.PK_ID_VEH_DEFECT)).ToList();

            List<decimal> DefectEmptyPKIDS = new List<decimal>();
            List<TB_M_PROCESS_MASTER> processMaster = ip.processMaster;

            List<decimal> DefPkids = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            List<decimal> DtablePkids = tmpDefects.Select(x => x.PK_ID_VEH_DEFECT).Distinct().ToList();
            List<decimal> DeletionList = DefPkids.Except(DtablePkids).ToList();
            DefectEmptyPKIDS.AddRange(DeletionList);

            foreach (var item in tmpDefectSummary)
            {
                var result = tmpScanHis.Any(x => x.PK_ID_PROCESS == 0
                                            && x.PK_ID_LINE == _ppoInspectionValue
                                            && x.PK_ID_VEHICLE == item.PK_ID_VEHICLE);
                if (result == false)
                {
                    DefectEmptyPKIDS.Add(item.PK_ID);
                }
            }

            DefectEmptyPKIDS = DefectEmptyPKIDS.Distinct().ToList();

            if (DefectEmptyPKIDS.Count > 0)
            {
                tmpDefectSummary.RemoveAll(x => DefectEmptyPKIDS.Contains(x.PK_ID));
            }

            var forDokDefects = tmpDefectSummary;
            tmpDefectSummary = tmpDefectSummary.Where(x => x.CREATED_DATE >= Convert.ToDateTime(FROM_DATE) && x.CREATED_DATE <= Convert.ToDateTime(TO_DATE)).ToList();

            if (tmpDefectSummary.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            string abPkId = string.Join(",", forDokDefects.Where(x => x.DECLARATION_TYPE == 2).Select(b => b.PK_ID_CONDITION).Distinct().ToArray());
            List<TB_M_SPEC_CONDITION> tmpSpecCon = new List<TB_M_SPEC_CONDITION>();
            if (abPkId != "")
            {
                whereCondition = "Where PK_ID in ( " + abPkId + " ) ";// AND PK_ID_DIVISION=" + ip.DivisionId;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCon);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }
            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = "where PK_ID>0 and PART_SCAN_FLAG=1 AND PK_ID_DIVISION=" + ip.DivisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecList);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<decimal> SCMPkids = tmpSpecList.Select(x => x.PK_ID).ToList();
            string abrValue;
            decimal partscanPkid;
            bool ISGRPVALITEM;
            string[] defectdesc;
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in tmpDefectSummary)
            {
                DefectsList defect = new DefectsList();

                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.KAKU = selVehicle.KAKU_STATUS;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                if (ip.isManager)
                {
                    if (selVehicle.KAKU_STATUS == true)
                    {
                        if (selVehicle.UPDATE_ON != null)
                        {
                            if ((DateTime.Now - selVehicle.UPDATE_ON)?.TotalDays > 9)
                            {
                                defect.isManager = true;
                            }
                        }
                    }
                }
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                }
                else
                {
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop.FirstOrDefault().PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RANK)).DEFECT_RANK_NAME;
                }
                defect.DeclarationType = item.DECLARATION_TYPE;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;

                if (item.IS_CLOSED == true)
                {
                    var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                    if (result != null)
                    {
                        nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue);

                        if (nextScan == null)
                        {
                            nextScan = new VW_R_VEH_PR_SCAN_HIST();
                            nextScan.SCANNED_DATE = DateTime.Now;
                            //nextScan.PK_ID_LINE = 10;
                            nextScan.PK_ID_LINE = _kakuInspectionValue;
                        }

                        //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                        kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                        if (kakuScan == null)
                        {
                            kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                            kakuScan.SCANNED_DATE = DateTime.Now;
                        }
                    }

                    //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                    offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                op.defectSummary.Add(defect);
            }

            var allDefectsTemp = forDokDefects.Select(x => x.PK_ID).ToList();
            var tempDefects = tmpDefectSummary.Select(x => x.PK_ID).ToList();
            var diff = allDefectsTemp.Except(tempDefects).ToList();
            var diffList = forDokDefects.Where(x => diff.Contains(x.PK_ID)).ToList();
            List<DefectsList> AllDefectsOnOff = new List<DefectsList>();
            foreach (var katcode in ip.linkSfx)
            {
                if (katcode.Katashiki.Contains("-"))
                {
                    katcode.Katashiki = katcode.Katashiki.Replace("-", "");
                }
            }
            foreach (var item in diffList)
            {
                DefectsList defect = new DefectsList();

                var selVehicle = AllVehicles.SingleOrDefault(x => x.PK_ID == item.PK_ID_VEHICLE);
                defect.PK_ID_VEHICLE = item.PK_ID_VEHICLE;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.KAKU = selVehicle.KAKU_STATUS;
                var modelkat = selVehicle.MODEL_CD;
                if (selVehicle.MODEL_CD.Contains("-"))
                {
                    modelkat = selVehicle.MODEL_CD.Replace("-", "").Trim();
                }
                defect.BRAND = ip.linkSfx.SingleOrDefault(x => x.SuffixCd == selVehicle.SUFFIX_CD && x.Katashiki.Trim() == modelkat.Trim())?.BrandName;
                defect.PK_ID_DEFECT = item.PK_ID;
                defect.PK_ID_DEFECT_D = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID;
                defect.DEFECT_REG_LINE = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE == item.DEFECT_NO.ToUpper().Substring(0, 2)).LINE_NAME;
                defect.ISSUE_REG_TYPE = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2 || item.DECLARATION_TYPE == 3) ? "Inspection Dpv" : "Declaration Dpv";
                defect.INSP_CHECK_ITEM = (item.DECLARATION_TYPE == 1 || item.DECLARATION_TYPE == 2) ? item.INSPECTION_CHECK_ITEM : item.DEFECT_DESCRIPTION;
                if (item.DECLARATION_TYPE == 2)
                {
                     abrValue = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).AB_CONDITION;
                     partscanPkid = tmpSpecCon.FirstOrDefault(x => x.PK_ID == item.PK_ID_CONDITION).PK_ID_SPEC_CHECKITEM;
                     ISGRPVALITEM = item.DEFECT_DESCRIPTION.Contains("Group Validation") ? true : false;
                     defectdesc = item.DEFECT_DESCRIPTION.Contains("->") ? item.DEFECT_DESCRIPTION.Split(':') : item.DEFECT_DESCRIPTION.Split(',');
                    item.DEFECT_DESCRIPTION = item.DEFECT_DESCRIPTION.Contains(',') ? defectdesc[0] : item.DEFECT_DESCRIPTION.Contains("->") ? defectdesc[1] : item.DEFECT_DESCRIPTION;
                    if (SCMPkids.Contains(partscanPkid))
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.DEFECT_DESCRIPTION : ISGRPVALITEM == false ? item.DEFECT_DESCRIPTION + " (" + abrValue + ")" : item.DEFECT_DESCRIPTION + " (GRP. VAL Mismatch)";

                    }
                    else
                    {
                        defect.ABNORMAL_CONDITION = abrValue == null ? item.ABNORMILITY_CONDITION : item.ABNORMILITY_CONDITION + " (" + abrValue + ")";

                    }
                }
                else
                {
                    defect.ABNORMAL_CONDITION = item.ABNORMILITY_CONDITION;
                }
                var itemshop = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID).OrderByDescending(x => x.PK_ID).ToList();
                if (itemshop.Count == 0)
                {
                    defect.SHOP = item.DEFECT_RESP_SHOP;
                    defect.RANK = item.DEFECT_RANK;
                }
                else
                {
                    defect.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RESP_SHOP)).DEFECT_RESP_SHOP_NAME;
                    defect.RANK = itemshop.FirstOrDefault().PK_ID_RANK == null ? item.DEFECT_RANK : ip.rankMaster.SingleOrDefault(x => x.PK_ID == (itemshop.FirstOrDefault().PK_ID_RANK)).DEFECT_RANK_NAME;
                }
                defect.DeclarationType = item.DECLARATION_TYPE;
                defect.Zone = item.VEHICLE_ZONE;
                defect.DEFECT_CATEGORY = item.DEFECT_CATAGORY;

                if (item.IS_CLOSED == true)
                {
                    var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    VW_R_VEH_PR_SCAN_HIST nextScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                    VW_R_VEH_PR_SCAN_HIST offlinescan = new VW_R_VEH_PR_SCAN_HIST();

                    if (result != null)
                    {
                        nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue);

                        if (nextScan == null)
                        {
                            nextScan = new VW_R_VEH_PR_SCAN_HIST();
                            nextScan.SCANNED_DATE = DateTime.Now;
                            //nextScan.PK_ID_LINE = 10;
                            nextScan.PK_ID_LINE = _kakuInspectionValue;
                        }

                        //kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10);
                        kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue);
                        if (kakuScan == null)
                        {
                            kakuScan = new VW_R_VEH_PR_SCAN_HIST();
                            kakuScan.SCANNED_DATE = DateTime.Now;
                        }
                    }

                    //offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == 12);
                    offlinescan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.SCANNED_DATE > item.CREATED_DATE && x.SCANNED_DATE < item.UPDATE_DATE && x.PK_ID_LINE == _repairOfflineId);
                    defect.isClosed = true;

                    if (offlinescan != null || defect.DEFECT_REG_LINE == "Offline Inspection")
                    {
                        defect.ONLINE = string.Empty;
                        defect.OFFLINE = "1";
                    }
                    else
                    {
                        if (item.UPDATE_DATE != null && result != null)
                        {
                            if (item.UPDATE_DATE < result.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else if (item.UPDATE_DATE < nextScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            //else if (nextScan.PK_ID_LINE == 10 && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            else if (nextScan.PK_ID_LINE == _kakuInspectionValue && item.UPDATE_DATE < kakuScan.SCANNED_DATE)
                            {
                                defect.ONLINE = "1";
                                defect.OFFLINE = string.Empty;
                            }
                            else
                            {
                                defect.ONLINE = string.Empty;
                                defect.OFFLINE = "1";
                            }
                        }
                        else
                        {
                            defect.ONLINE = "1";
                            defect.OFFLINE = string.Empty;
                        }
                    }
                }
                else
                {
                    defect.ONLINE = string.Empty;
                    defect.OFFLINE = "1";
                }
                defect.PK_ID_CHECKITEM = item.PK_ID_CHECKITEM;
                defect.DECLARATION_TYPE = item.DECLARATION_TYPE;
                AllDefectsOnOff.Add(defect);
            }

            AllDefectsOnOff.AddRange(op.defectSummary);

            if (ip.resp != "ALL")
            {
                var shopName = ip.resp;
                op.defectSummary = op.defectSummary.Where(x => x.SHOP == shopName).ToList();
            }

            if (ip.rankName != "ALL")
            {
                var rankName = ip.rankName;
                op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
            }

            var dpvType = ip.DpvType;

            ip.respMaster = ip.respMaster.OrderBy(x => x.DISPLAY_SEQUENCE).ToList();
            op.respWiseCount.shopName.Add(string.Empty);
            op.respWiseCount.Onlinevalue.Add("ONLINE_DPV");
            op.respWiseCount.Offlinevalue.Add("OFFLINE_DPV");
            op.respWiseCount.dokValues.Add("DOK");
            op.respWiseCount.offlineVehicles.Add("OFFLINE_VEHICLES");

            var reslt = tmpScanHis.GroupBy(x => x.PK_ID_VEHICLE).ToList();

            var countitem = reslt.Select(T => new { item = tmpScanHis.FirstOrDefault(x => x.PK_ID_PROCESS == 0 && x.PK_ID_VEHICLE == T.Key && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue) }).ToList();

            countitem.RemoveAll(x => x.item == null);

            var DokTotalVehciles = countitem.Where(x => x.item.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && x.item.SCANNED_DATE <= Convert.ToDateTime(TO_DATE)).Count();

            if (!ip.format)
            {
                foreach (var item in ip.respMaster)
                {
                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                            online = Math.Round((online / InspectedVehCount), 2);
                            op.respWiseCount.Onlinevalue.Add(online.ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                            Offline = Math.Round((Offline / InspectedVehCount), 2);
                            op.respWiseCount.Offlinevalue.Add(Offline.ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        decimal online = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count();
                        online = Math.Round((online / InspectedVehCount), 2);
                        op.respWiseCount.Onlinevalue.Add(online.ToString());

                        decimal Offline = op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count();
                        Offline = Math.Round((Offline / InspectedVehCount), 2);
                        op.respWiseCount.Offlinevalue.Add(Offline.ToString());

                    }
                }
            }
            else
            {
                foreach (var item in ip.respMaster)
                {

                    if (dpvType != "ALL")
                    {
                        if (dpvType == "Online")
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                            op.respWiseCount.Offlinevalue.Add(0.ToString());
                        }
                        else
                        {
                            op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                            op.respWiseCount.Onlinevalue.Add(0.ToString());
                            op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                        }
                    }
                    else
                    {
                        op.respWiseCount.shopName.Add(item.DEFECT_RESP_SHOP_NAME);
                        op.respWiseCount.Onlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.ONLINE == "1").Count().ToString());
                        op.respWiseCount.Offlinevalue.Add(op.defectSummary.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME && x.OFFLINE == "1").Count().ToString());
                    }
                }
            }

            decimal plantOnlineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOfflineDpvForInsp = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && (x.DeclarationType == 1 || x.DeclarationType == 2 || x.DeclarationType == 3)).Count() : 0;
            decimal plantOverallDpv1 = plantOnlineDpvForInsp + plantOfflineDpvForInsp;

            decimal plantOnlineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType == "Online" ? op.defectSummary.Where(x => x.ONLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOfflineDpvForDec = dpvType == "ALL" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : dpvType != "ALL" && dpvType != "Online" ? op.defectSummary.Where(x => x.OFFLINE == "1" && x.DeclarationType == 4).Count() : 0;
            decimal plantOverallDpv2 = plantOnlineDpvForDec + plantOfflineDpvForDec;

            var onlinedefects = string.Join(",", op.defectSummary.Where(a => a.ONLINE == "1").Select(x => x.PK_ID_DEFECT).ToArray());

            if (!ip.format)
            {
                plantOnlineDpvForInsp = Math.Round((plantOnlineDpvForInsp / InspectedVehCount), 2);
                plantOfflineDpvForInsp = Math.Round((plantOfflineDpvForInsp / InspectedVehCount), 2);
                plantOverallDpv1 = Math.Round((plantOverallDpv1 / InspectedVehCount), 2);

                plantOnlineDpvForDec = Math.Round((plantOnlineDpvForDec / InspectedVehCount), 2);
                plantOfflineDpvForDec = Math.Round((plantOfflineDpvForDec / InspectedVehCount), 2);
                plantOverallDpv2 = Math.Round((plantOverallDpv2 / InspectedVehCount), 2);
            }

            op.plantValues.Add("Inspection_Dpv");
            op.plantValues.Add(plantOverallDpv1.ToString());
            op.plantValues.Add(plantOnlineDpvForInsp.ToString());
            op.plantValues.Add(plantOfflineDpvForInsp.ToString());

            op.plantValues1.Add("Declaration_Dpv");
            op.plantValues1.Add(plantOverallDpv2.ToString());
            op.plantValues1.Add(plantOnlineDpvForDec.ToString());
            op.plantValues1.Add(plantOfflineDpvForDec.ToString());

            List<decimal> DokPids = tmpScanHis.Select(x => x.PK_ID_VEHICLE).Distinct().ToList();

            int VehCountPlantDok = 0;
            List<decimal> firstExportVeh = new List<decimal>();
            List<decimal> dokVehicles = new List<decimal>();

            foreach (var item in DokPids)
            {
                var result = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);

                if (result != null && result.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && result.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                {
                    firstExportVeh.Add(item);

                    var nextScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > result.SCANNED_DATE && x.PK_ID_LINE != _ppoInspectionValue && x.PK_ID_LINE != _CSInspection);

                    if (nextScan != null)
                    {
                        //if (nextScan.PK_ID_LINE == 10)
                        if (nextScan.PK_ID_LINE == _kakuInspectionValue)
                        {
                            //var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != 10 && x.PK_ID_LINE != 3);
                            var kakuScan = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.SCANNED_DATE > nextScan.SCANNED_DATE && x.PK_ID_LINE != _kakuInspectionValue && x.PK_ID_LINE != 3);
                            var kakuDetails = AllVehicles.SingleOrDefault(x => x.PK_ID == item);

                            bool? isKakuDone = false;

                            if (kakuScan == null)
                            {
                                if (kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }
                            else
                            {
                                if (kakuScan.SCANNED_DATE > kakuDetails.UPDATE_ON && kakuDetails.KAKU_STATUS == true)
                                {
                                    isKakuDone = true;
                                }
                            }

                            if (isKakuDone == true)
                            {
                                dokVehicles.Add(kakuDetails.PK_ID);
                                VehCountPlantDok += 1;
                            }
                        }
                    }
                }
            }

            op.plantValues.Add(InspectedVehCount.ToString());

            if (!ip.format)
            {
                var DokPercentage = DokTotalVehciles == 0 ? 0 : Math.Round((100 * Convert.ToDecimal(VehCountPlantDok) / DokTotalVehciles), 1);
                op.plantValues.Add(DokPercentage.ToString() + "%");
            }
            else
            {
                op.plantValues.Add(VehCountPlantDok.ToString());
            }

            op.plantValues.Add(firstExportVeh.Count().ToString());

            if (firstExportVeh.Count > 0)
            {
                var tmpdefectsDok = AllDefectsOnOff.Where(t => firstExportVeh.Contains(t.PK_ID_VEHICLE)).ToList();
                var defcount = new List<DefectsList>();

                foreach (var item in firstExportVeh)
                {
                    var scanedDate = tmpScanHis.FirstOrDefault(x => x.PK_ID_VEHICLE == item && x.PK_ID_PROCESS == 0 && x.VEHICLE_ENTRY == 1 && x.PK_ID_LINE == _ppoInspectionValue);
                    if (scanedDate != null && scanedDate.SCANNED_DATE >= Convert.ToDateTime(FROM_DATE) && scanedDate.SCANNED_DATE <= Convert.ToDateTime(TO_DATE))
                    {
                        var deflist = tmpdefectsDok.Where(x => x.PK_ID_VEHICLE == item && x.OFFLINE == "1").ToList();
                        defcount.AddRange(deflist);
                    }
                }

                foreach (var item in defcount)
                {
                    var shopId = tmpDefects.Where(x => x.PK_ID_VEH_DEFECT == item.PK_ID_DEFECT).OrderByDescending(x => x.PK_ID).FirstOrDefault().PK_ID_RESP_SHOP;
                    item.SHOP = ip.respMaster.SingleOrDefault(x => x.PK_ID == shopId).DEFECT_RESP_SHOP_NAME.ToString();
                }

                foreach (var item in ip.respMaster)
                {
                    var disVehCount = defcount.Where(x => x.SHOP == item.DEFECT_RESP_SHOP_NAME).Select(x => x.PK_ID_VEHICLE).Distinct().Count();
                    var dok = Math.Round((100 * Convert.ToDecimal((firstExportVeh.Count - disVehCount)) / firstExportVeh.Count), 1);
                    op.respWiseCount.dokValues.Add(dok.ToString());
                    op.respWiseCount.offlineVehicles.Add(disVehCount.ToString());
                }

                if (defcount.Count > 0 && ip.dokType != "NONE")
                {
                    List<decimal> allDefects = defcount.Select(x => x.PK_ID_DEFECT).ToList();
                    List<decimal> sumDefects = op.defectSummary.Select(x => x.PK_ID_DEFECT).ToList();
                    List<decimal> exceptList = allDefects.Except(sumDefects).ToList();
                    var obtainedDefects = defcount.Where(t => exceptList.Contains(t.PK_ID_DEFECT)).ToList();

                    foreach (var item in obtainedDefects)
                    {
                        var temporDef = op.defectSummary.Where(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0).ToList();
                        op.defectSummary.RemoveAll(x => x.PK_ID_VEHICLE == item.PK_ID_VEHICLE && x.DeclarationType == 0);
                        if (temporDef.Count > 0)
                        {
                            item.DOK_Status = temporDef.FirstOrDefault().DOK_Status;
                        }
                        op.defectSummary.Add(item);
                    }
                }
            }

            if (ip.dokType != "NONE")
            {
                op.defectSummary = op.defectSummary.Where(t => firstExportVeh.Contains(t.PK_ID_VEHICLE)).ToList();

                op.defectSummary.RemoveAll(t => dokVehicles.Contains(t.PK_ID_VEHICLE));

                if (ip.resp != "ALL")
                {
                    var respName = ip.resp;
                    op.defectSummary = op.defectSummary.Where(x => x.SHOP == respName).ToList();
                }

                if (ip.rankName != "ALL")
                {
                    var rankName = ip.rankName;
                    op.defectSummary = op.defectSummary.Where(x => x.RANK == rankName).ToList();
                }

                var testres = op.defectSummary.GroupBy(x => new { x.PK_ID_VEHICLE }).ToList();
                op.defectSummary.Clear();

                foreach (var groupItem in testres)
                {
                    bool groupResult = groupItem.Any(x => x.ONLINE == "1");
                    bool groupResult1 = groupItem.Any(x => x.OFFLINE == "1");
                    if (groupResult && groupResult1)
                    {
                        op.defectSummary.AddRange(groupItem.Where(x => x.ONLINE != "1").ToList());
                    }
                    else
                    {
                        op.defectSummary.AddRange(groupItem);
                    }
                }
            }

            var res = op.defectSummary.GroupBy(x => new { x.DEFECT_REG_LINE, x.INSP_CHECK_ITEM, x.ABNORMAL_CONDITION, x.SHOP, x.RANK, x.BRAND,x.PK_ID_CHECKITEM,x.DECLARATION_TYPE }).ToList();

            if (ip.isManager)
            {
                op.DefectWiseList = res.Select(c => new DefectsWiseList()
                {
                    DEFECT_REG_LINE = c.Key.DEFECT_REG_LINE,
                    ISSUE_REG_TYPE = c.FirstOrDefault().ISSUE_REG_TYPE,
                    INSP_CHECK_ITEM = c.Key.INSP_CHECK_ITEM,
                    ABNORMAL_CONDITION = c.Key.ABNORMAL_CONDITION,
                    SHOP = c.Key.SHOP,
                    RANK = c.Key.RANK,
                    ZONE = c.FirstOrDefault().Zone,
                    BRAND = c.Key.BRAND,
                    PK_ID_CHECKITEM=c.Key.PK_ID_CHECKITEM,
                    DECLARATION_TYPE=c.Key.DECLARATION_TYPE,
                    DEFECT_CATEGORY = c.FirstOrDefault().DEFECT_CATEGORY,
                    ONLINE_DPV = dpvType == "ALL" ? c.Where(x => x.ONLINE == "1").Count() : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : 0,
                    OFFLINE_DPV = dpvType == "ALL" ? c.Where(x => x.OFFLINE == "1").Count() : dpvType != "ALL" && dpvType != "Online" ? c.Where(x => x.OFFLINE == "1").Count() : 0,
                    TOTAL_DPV = dpvType == "ALL" ? (c.Where(x => x.ONLINE == "1").Count() + c.Where(x => x.OFFLINE == "1").Count()) : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : c.Where(x => x.OFFLINE == "1").Count(),
                    PK_ID_DEFECT_D = c.Where(x => x.KAKU == false || x.isManager == false).Select(x => x.PK_ID_DEFECT_D).ToList(),
                }).ToList();
            }
            else
            {
                op.DefectWiseList = res.Select(c => new DefectsWiseList()
                {
                    DEFECT_REG_LINE = c.Key.DEFECT_REG_LINE,
                    ISSUE_REG_TYPE = c.FirstOrDefault().ISSUE_REG_TYPE,
                    INSP_CHECK_ITEM = c.Key.INSP_CHECK_ITEM,
                    ABNORMAL_CONDITION = c.Key.ABNORMAL_CONDITION,
                    SHOP = c.Key.SHOP,
                    RANK = c.Key.RANK,
                    ZONE = c.FirstOrDefault().Zone,
                    BRAND = c.Key.BRAND,
                    PK_ID_CHECKITEM = c.Key.PK_ID_CHECKITEM,
                    DECLARATION_TYPE = c.Key.DECLARATION_TYPE,
                    DEFECT_CATEGORY = c.FirstOrDefault().DEFECT_CATEGORY,
                    ONLINE_DPV = dpvType == "ALL" ? c.Where(x => x.ONLINE == "1").Count() : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : 0,
                    OFFLINE_DPV = dpvType == "ALL" ? c.Where(x => x.OFFLINE == "1").Count() : dpvType != "ALL" && dpvType != "Online" ? c.Where(x => x.OFFLINE == "1").Count() : 0,
                    TOTAL_DPV = dpvType == "ALL" ? (c.Where(x => x.ONLINE == "1").Count() + c.Where(x => x.OFFLINE == "1").Count()) : dpvType != "ALL" && dpvType == "Online" ? c.Where(x => x.ONLINE == "1").Count() : c.Where(x => x.OFFLINE == "1").Count(),
                    PK_ID_DEFECT_D = c.Where(x => x.KAKU == false).Select(x => x.PK_ID_DEFECT_D).ToList(),
                }).ToList();
            }

            op.DefectWiseList = op.DefectWiseList.OrderByDescending(x => x.TOTAL_DPV).ToList();

            if (ip.dokType != "NONE")
            {
                op.showDok = true;
                op.DefectWiseList.ForEach(x => x.DOK_Status = "NO");
            }

            DefectsWiseList newitem = new DefectsWiseList();
            newitem.BRAND = "Total";
            newitem.ONLINE_DPV = op.DefectWiseList.Sum(x => x.ONLINE_DPV);
            newitem.OFFLINE_DPV = op.DefectWiseList.Sum(x => x.OFFLINE_DPV);
            newitem.TOTAL_DPV = op.DefectWiseList.Sum(x => x.TOTAL_DPV);
            op.DefectWiseList.Add(newitem);

            op.DefectWiseList.RemoveAll(x => x.TOTAL_DPV == 0 && x.ONLINE_DPV == 0 && x.OFFLINE_DPV == 0);

            op.defectSummary = new List<DefectsList>();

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

        private int getBewteenDates(List<string> frontDates, ref GetVehicleDefectListOP op)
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
                            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture);
                        }
                        if (format == "/")
                        {
                            newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture);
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
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[0].TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture);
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
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture).AddDays(1);
                            }
                            if (format == "/")
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd/MM/yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture).AddDays(1);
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
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME + ".999", "dd-MM-yyyy HH:mm:ss.fff" , CultureInfo.InvariantCulture).AddDays(1);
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

        private void getWeekWiseDates(string input, ref GetVehicleDefectListOP op)
        {
            int year = int.Parse(input.Substring(0, 4));
            int month = int.Parse(input.Substring(5, 2));

            List<(DateTime start, DateTime end, List<DateTime> days)> weeks = GetWeeksInMonth(year, month);
            int count = 0;
            int lastWeek = weeks.Count();
            foreach ((DateTime start, DateTime end, List<DateTime> days) week in weeks)
            {
                count += 1;
                string dupMonth = month.ToString().Length == 2 ? month.ToString() : "0" + month.ToString();
                WeekDaysList newItem = new WeekDaysList();
                newItem.WeekStart = count == 1 ? "01/" + dupMonth + "/" + year.ToString() : week.start.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                newItem.WeekEnd = count == lastWeek ? week.end.AddDays(1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : week.end.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                newItem.WeekNo = "Week " + count.ToString();

                foreach (DateTime day in week.days)
                {
                    newItem.WeekDays.Add(day.ToString("dd/MM/yyyy"));
                }
                op.WeekOutput.Add(newItem);
            }

            DateTime dateCompare = new DateTime(year, month, 1);

            foreach (var item in op.WeekOutput)
            {
                item.WeekDays.RemoveAll(x => DateTime.ParseExact(x, "dd/MM/yyyy", CultureInfo.InvariantCulture).Month != dateCompare.Month);
            }
        }

        private List<(DateTime start, DateTime end, List<DateTime> days)> GetWeeksInMonth(int year, int month)
        {
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            DateTime lastDayOfMonth = new DateTime(year, month, DateTime.DaysInMonth(year, month));

            int firstMonday = (int)firstDayOfMonth.DayOfWeek == 0 ? 7 : (int)firstDayOfMonth.DayOfWeek;
            int lastSunday = (int)lastDayOfMonth.DayOfWeek == 0 ? 7 : (int)lastDayOfMonth.DayOfWeek;

            List<(DateTime start, DateTime end, List<DateTime> days)> weeks = new List<(DateTime start, DateTime end, List<DateTime> days)>();

            DateTime startWeek = firstDayOfMonth.AddDays(-firstMonday + 1);
            while (startWeek <= lastDayOfMonth)
            {
                DateTime endWeek = startWeek.AddDays(6);
                if (endWeek > lastDayOfMonth)
                {
                    endWeek = lastDayOfMonth;
                }
                List<DateTime> weekDays = new List<DateTime>();
                for (DateTime day = startWeek; day <= endWeek; day = day.AddDays(1))
                {
                    weekDays.Add(day);
                }
                weeks.Add((startWeek, endWeek, weekDays));
                startWeek = endWeek.AddDays(1);
            }

            return weeks;
        }

        private List<InputDates> getShiftTimings(List<string> frontDates)
        {
            List<InputDates> tmpTimings = new List<InputDates>();

            DataTable tmpCalenderMaster = new DataTable();
            string SqlQueryForCalender = @"select CM.FROM_DATE,CM.TO_DATE,CM.PK_ID_SHIFT_TIMING,CM.PK_ID_SHIFT,
							   SM.SHIFT_NAME from TB_M_CALENDER_MASTER CM
							   left join TB_M_SHIFT_MASTER SM on SM.PK_ID = CM.PK_ID_SHIFT";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryForCalender, ref tmpCalenderMaster);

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

            //List<TB_M_SHIFT_TIMING_MASTER> tmpShift = new List<TB_M_SHIFT_TIMING_MASTER>();
            //whereCondition = "Where PK_ID > 0";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);

            //foreach (var item in frontDates)
            //{
            //    var year = Convert.ToDecimal(item.Substring(6));
            //    var tempval = DateTime.ParseExact(item, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //    var result = tmpCalenderList.Where(x => x.FROM_DATE <= tempval && x.TO_DATE >= tempval).ToList();

            //    List<InputDates> dShift = new List<InputDates>();
            //    foreach (var res in result)
            //    {
            //        InputDates newItem = new InputDates();
            //        if (res.PK_ID_SHIFT_TIMING == "1")
            //        {
            //            var tempTimingone = tmpShift.SingleOrDefault(x => x.PK_ID == 1 && x.SHIFT_YEAR == year);
            //            newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //        }
            //        else
            //        {
            //            var tempTimingtwo = tmpShift.Where(x => x.PK_ID == 2 && x.SHIFT_YEAR == year).ToList();
            //            newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //            newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);
            //        }
            //        newItem.shift = res.SHIFT_NAME;
            //        dShift.Add(newItem);
            //    }

            //    var Yshift = dShift.SingleOrDefault(x => x.shift == "Y");
            //    var Wshift = dShift.SingleOrDefault(x => x.shift == "W");

            //    tmpTimings.Add(Wshift);
            //    tmpTimings.Add(Yshift);
            //}

            //return tmpTimings;
            List<TB_M_SHIFT_TIMING_MASTER> tmpShift = new List<TB_M_SHIFT_TIMING_MASTER>();
            whereCondition = "Where PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);

            foreach (var item in frontDates)
            {
                var year = Convert.ToDecimal(item.Substring(6));
                var tempval = DateTime.ParseExact(item, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var result = tmpCalenderList.Where(x => x.FROM_DATE <= tempval && x.TO_DATE >= tempval).ToList();
                int shiftCount = result.Count;

                List<InputDates> dShift = new List<InputDates>();
                foreach (var res in result)
                {
                    InputDates newItem = new InputDates();

                    if (shiftCount == 2)
                    {
                        if (res.PK_ID_SHIFT_TIMING == "1")
                        {
                            var tempTimingone = tmpShift.SingleOrDefault(x => x.PK_ID == 1 && x.SHIFT_YEAR == year);
                            if (tempTimingone != null)
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            }
                        }
                        else if (res.PK_ID_SHIFT_TIMING == "2")
                        {
                            var tempTimingtwo = tmpShift.Where(x => x.PK_ID == 2 && x.SHIFT_YEAR == year).ToList();
                            if (tempTimingtwo.Count >= 2)
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo[1].TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);
                            }
                        }
                    }
                    else if (shiftCount == 3)
                    {
                        if (res.PK_ID_SHIFT_TIMING == "1")
                        {
                            var tempTimingone = tmpShift.SingleOrDefault(x => x.PK_ID == 1 && x.SHIFT_YEAR == year);
                            if (tempTimingone != null)
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingone.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingone.TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            }
                        }
                        else if (res.PK_ID_SHIFT_TIMING == "2")
                        {
                            var tempTimingtwo = tmpShift.SingleOrDefault(x => x.PK_ID == 2 && x.SHIFT_YEAR == year);
                            if (tempTimingtwo != null)
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingtwo.FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingtwo.TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            }
                        }
                        else if (res.PK_ID_SHIFT_TIMING == "3")
                        {
                            var tempTimingthree = tmpShift.Where(x => x.PK_ID == 3 && x.SHIFT_YEAR == year).ToList();
                            if (tempTimingthree.Count >= 2)
                            {
                                newItem.timeOne = DateTime.ParseExact(item + " " + tempTimingthree[0].FROM_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                newItem.timeTwo = DateTime.ParseExact(item + " " + tempTimingthree[1].TO_TIME, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1);
                            }
                        }
                    }

                    newItem.shift = res.SHIFT_NAME;
                    dShift.Add(newItem);
                }
                if (shiftCount > 2)
                {
                    var Yshift = dShift.SingleOrDefault(x => x.shift == "Y");
                    var Wshift = dShift.SingleOrDefault(x => x.shift == "W");
                    var Oshift = dShift.SingleOrDefault(x => x.shift == "O");

                    tmpTimings.Add(Wshift);
                    tmpTimings.Add(Yshift);
                    tmpTimings.Add(Oshift);
                }
                else
                {

                    var Yshift = dShift.SingleOrDefault(x => x.shift == "Y");
                    var Wshift = dShift.SingleOrDefault(x => x.shift == "W");

                    tmpTimings.Add(Wshift);
                    tmpTimings.Add(Yshift);
                }
            }
                return tmpTimings;
            }
        

            private string GetRangeWiseQuery(GetVehicleDefectListIP ip, string FROM_DATE, string TO_DATE)
            {
                Initialize(ip);
                int finalLine = (ip.PlantCode == "PLANT 2")
                ? (ip.lineId == "EX" ? _ppoInspectionValue : _finalInspectionValue)
                : (ip.lineId == "PP" ? _ppoInspectionValue : _finalInspectionValue);
                string decisionType = ip.decisionType == "ALL" ? "ALL" : " (" + ip.decisionType + ") ";
                string description = ip.Description == "" ? "" : "%" + ip.Description + "%";
                string dpvType = ip.DpvType == "ALL" ? "ALL" : ip.DpvType.ToUpper();
                string defectLine= ip.PlantCode == "PLANT 2" ? "EX" : "PP";
                string defectCodeWildcard = ip.PlantCode == "PLANT 2" ? "%EX%" : "%PP%";
            string SqlQuery = @"
                                --DECLARE @RepairOfflineId INT = 12
                                DECLARE @RepairOfflineId INT =  " + _repairOfflineId + @"
                                DECLARE @FinalLineId INT= " + finalLine + @"
                                --DECLARE @KakuLineId INT= 10
                                DECLARE @KakuLineId INT=  " + _kakuInspectionValue + @"
                                DECLARE @modelID VARCHAR(50)='" + ip.modelID + @"'
                                DECLARE @Defect_Rank VARCHAR(50) = '" + ip.rankName + @"'
                                DECLARE @Defect_Resp VARCHAR(50) = '" + ip.resp + @"'
                                DECLARE @Defect_Category VARCHAR(50) = '" + ip.categoryName + @"'
                                DECLARE @Declaration_Type VARCHAR(50) = '" + decisionType + @"'
                                DECLARE @Vehicle_zone VARCHAR(50) = '" + ip.zone + @"'
                                DECLARE @Description VARCHAR(MAX) = '" + description + @"'
                                DECLARE @DefectCode VARCHAR(10) = '" + ip.lineId + @"'
                                DECLARE @Vehicle_Area VARCHAR(50) = '" + ip.area + @"'
                                DECLARE @Decision VARCHAR(20) = '" + dpvType + @"'
                                DECLARE @Suffix VARCHAR(5) = '" + ip.suffix + @"'
                                DECLARE @Manual VARCHAR(5) = '" + ip.manual + @"'
                                DECLARE @Colour VARCHAR(5) = '" + ip.color + @"'
                                DECLARE @defectline VARCHAR(5)='" + defectLine + @"'
                                DECLARE @defectcodeWildcard VARCHAR(10)='" + defectCodeWildcard + @"'
                                DECLARE @WHERE_CONDITION VARCHAR(MAX)
                                DECLARE @SQL VARCHAR(MAX)
                                DECLARE @DivisionId INT
                                DECLARE @FROM_DATE DATETIME = '" + FROM_DATE + @"'
                                DECLARE @TO_DATE DATETIME = '" + TO_DATE + @"'
                                SET @DivisionId = " + ip.DivisionId + @"

                                IF @Defect_Rank <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_RANK_NAME = ''',@Defect_Rank,'''')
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
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_RESP_SHOP_NAME = ''',@Defect_Resp,'''')
                                END
                                IF @Defect_Category <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_CATAGORY = ''',@Defect_Category,'''')
                                END
                                IF @Vehicle_zone <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' VEHICLE_ZONE = ''',@Vehicle_zone,'''')
                                END
                                IF @Declaration_Type <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DECLARATION_TYPE IN ',@Declaration_Type)
                                END
                                IF @Description <> ''
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' INSPECTION_CHECK_ITEM like ''',@Description,'''')
                                END
                                IF @DefectCode <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_NO like ''%',@DefectCode,'%''')
                                END
                                IF @Vehicle_Area <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' VEHICLE_AREA = ''',@Vehicle_Area,'''')
                                END
                                IF @Decision <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DECISION = ''',@Decision,'''')
                                END
                                IF @Suffix <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' SUFFIX_CD = ''',@Suffix,'''')
                                END
                                IF @Manual <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' MANUAL_CD = ''',@Manual,'''')
                                END
                                IF @Colour <> 'ALL'
                                BEGIN
			                                IF ISNULL(@WHERE_CONDITION,'') <> ''
			                                BEGIN
				                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			                                END
			                                SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' COLOR_CD = ''',@Colour,'''')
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
								WHERE SH.PK_ID_VEHICLE IN (SELECT * FROM #SCANNED_VEH) AND SH.PK_ID_DIVISION =  @DivisionId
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
			                                DEFECT_CATAGORY,VEHICLE_ZONE ,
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
			                                IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
			                                DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP 
			                                INTO #TMP_R_VEH_DEFECT_HCS 
			                                FROM VW_R_VEH_DEFECT_H VDH
			                                OUTER APPLY(
					                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
			                                )DEFECT_STATUS
			                                OUTER APPLY 
			                                (
                                                    SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG FROM TB_M_SPEC_CONDITION SC
                                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                                    WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2	--AND SC.PK_ID_DIVISION=@DivisionId		                                
                                            )SPEC_DETAILS
			                                OUTER APPLY 
			                                (
			                                SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId) 
			                                )AREA_DETAILS
			                                WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO LIKE '%CS%' AND DECLARATION_TYPE IN (1,2,3,4,7,9) AND VDH.PK_ID_DIVISION=@DivisionId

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
			                                SELECT  DECISION , INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
			                                ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME ,TDH.CREATED_DATE ,VEHICLE_AREA
			                                ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL,RV.MODEL_CD  INTO #TMPDEFEHCS FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINECS
			                                UNION
			                                SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTALCS WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINECS)) AS TAD
			                                LEFT JOIN #TMP_R_VEH_DEFECT_HCS TDH ON TDH.PK_ID = TAD.PK_ID 
			                                LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
			                                LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
			                                LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 
			
			                                SET @SQL = CONCAT('SELECT DECISION,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,
			                                               DEFECT_CATAGORY, DEFECT_RANK_NAME , VEHICLE_ZONE,
						                                   DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD,BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEHCS WHERE ',@WHERE_CONDITION)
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
			                                DEFECT_CATAGORY,VEHICLE_ZONE ,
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
			                                IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
			                                DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP 
			                                INTO #TMP_R_VEH_DEFECT_HEX 
			                                FROM VW_R_VEH_DEFECT_H VDH
			                                OUTER APPLY(
					                                SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
			                                )DEFECT_STATUS
			                                OUTER APPLY 
			                                (
                                           			     SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG FROM TB_M_SPEC_CONDITION SC
                                                         JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                                         WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2 --AND SC.PK_ID_DIVISION=@DivisionId
                                            )SPEC_DETAILS
			                                OUTER APPLY 
			                                (
			                                SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId) 
			                                )AREA_DETAILS
			                                WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO LIKE @defectcodeWildcard AND DECLARATION_TYPE IN (1,2,3,4,7,9) AND VDH.PK_ID_DIVISION=@DivisionId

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
			                                SELECT  DECISION , INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
			                                ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME ,TDH.CREATED_DATE ,VEHICLE_AREA
			                                ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL ,RV.MODEL_CD INTO #TMPDEFEHEX FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINEEX
			                                UNION
			                                SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTALEX WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINEEX)) AS TAD
			                                LEFT JOIN #TMP_R_VEH_DEFECT_HEX TDH ON TDH.PK_ID = TAD.PK_ID 
			                                LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
			                                LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
			                                LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 
			
			                                SET @SQL = CONCAT('SELECT DECISION,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,
			                                               DEFECT_CATAGORY, DEFECT_RANK_NAME , VEHICLE_ZONE,
						                                   DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD,BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEHEX WHERE ',@WHERE_CONDITION)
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
		                                    DEFECT_CATAGORY,VEHICLE_ZONE , 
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
		                                    IS_REOCCURED,CREATED_DATE,UPDATE_DATE,
		                                    DEFECT_STATUS.REINSPECTION_DECISION,DEFECT_STATUS.PK_ID_RESP_SHOP 
		                                    INTO #TMP_R_VEH_DEFECT_H 
		                                    FROM VW_R_VEH_DEFECT_H VDH
		                                    OUTER APPLY(
				                                    SELECT TOP 1 REINSPECTION_DECISION,PK_ID_RESP_SHOP,PK_ID_RANK FROM VW_R_VEH_DEFECT_D WHERE PK_ID_VEH_DEFECT = VDH.PK_ID ORDER BY PK_ID DESC
		                                    )DEFECT_STATUS
		                                    OUTER APPLY 
		                                    (			                                
                                            SELECT TOP 1 SC.AB_CONDITION,SCM.PART_SCAN_FLAG FROM TB_M_SPEC_CONDITION SC
                                            JOIN TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM
                                            WHERE SC.PK_ID = VDH.PK_ID_CONDITION AND VDH.DECLARATION_TYPE = 2 --AND SC.PK_ID_DIVISION=@DivisionId
                                            )SPEC_DETAILS
		                                    OUTER APPLY 
		                                    (
		                                    SELECT TOP 1 AREA_MAIN_NAME FROM TB_M_AREA_MAIN WHERE PK_ID = (SELECT PK_ID_AREA_MAIN FROM TB_M_AREA_MASTER WHERE PK_ID = VDH.PK_ID_AREA AND VDH.DECLARATION_TYPE = 1 AND PK_ID_DIVISION=@DivisionId) 
		                                    )AREA_DETAILS
		                                    WHERE PK_ID_VEHICLE IN(SELECT PK_ID FROM #TMP_R_VEHICLE) AND DEFECT_NO NOT LIKE @defectcodeWildcard AND DEFECT_NO NOT LIKE '%CS%' AND DECLARATION_TYPE IN (1,2,3,4,7,9) AND VDH.PK_ID_DIVISION=@DivisionId
		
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
                                             SELECT * INTO #TMP_OFFLINE_SCAN FROM #TMP_R_VEH_PR_SCAN_HIST WHERE PK_ID_VEHICLE IN (SELECT PK_ID FROM #TMP_R_VEHICLE) AND PK_ID_LINE = " + _repairOfflineId + @"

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
		                                    SELECT DECISION , INSPECTION_CHECK_ITEM , ABNORMILITY_CONDITION ,DECLARATION_TYPE , DEFECT_NO
		                                    ,DEFECT_CATAGORY, VEHICLE_ZONE, DEFECT_RESP_SHOP_NAME, DEFECT_RANK_NAME ,TDH.CREATED_DATE ,VEHICLE_AREA
		                                    ,SUFFIX_CD ,COLOR_CD ,MANUAL_CD,RV.BRAND_NAME,RV.PK_ID_MODEL,RV.MODEL_CD INTO #TMPDEFEH FROM (SELECT PK_ID, 'ONLINE' AS DECISION FROM  #TEMPONLINE
		                                    UNION
		                                    SELECT PK_ID, 'OFFLINE' AS DECISION  FROM  #TEMPTOTAL WHERE PK_ID NOT IN (SELECT PK_ID FROM #TEMPONLINE)) AS TAD
		                                    LEFT JOIN #TMP_R_VEH_DEFECT_H TDH ON TDH.PK_ID = TAD.PK_ID 
		                                    LEFT JOIN TB_M_DEFECT_RANK_MASTER RM ON RM.PK_ID = TDH.DEFECT_RANK
		                                    LEFT JOIN TB_M_DEFECT_RESP_MASTER RS ON RS.PK_ID = TDH.PK_ID_RESP_SHOP 
		                                    LEFT JOIN #TMP_R_VEHICLE RV ON RV.PK_ID = TDH.PK_ID_VEHICLE 

		                                    SET @SQL = CONCAT('SELECT DECISION,INSPECTION_CHECK_ITEM,ABNORMILITY_CONDITION,
			                                                    DEFECT_CATAGORY, DEFECT_RANK_NAME , VEHICLE_ZONE,
						                                        DEFECT_RESP_SHOP_NAME, CREATED_DATE , SUFFIX_CD, BRAND_NAME,PK_ID_MODEL,MODEL_CD FROM #TMPDEFEH WHERE ',@WHERE_CONDITION)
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

        //private string GetRangeWiseQuery1(GetVehicleDefectListIP ip)
        //{
        //    //int finalLine = ip.lineId == "PP" ? 17 : 13;
        //    int finalLine = 0;
        //    if (ip.PlantCode == "PLANT 2")
        //    {
        //         finalLine = ip.lineId == "EX" ? _ppoInspectionValue : _finalInspectionValue;
        //    }
        //    else
        //    {
        //         finalLine = ip.lineId == "PP" ? _ppoInspectionValue : _finalInspectionValue;

        //    }
        //    string decisionType = ip.decisionType == "ALL" ? "ALL" : " (" + ip.decisionType + ") ";
        //    string description = ip.Description == "" ? "" : "%" + ip.Description + "%";
        //    string dpvType = ip.DpvType == "ALL" ? "ALL" : ip.DpvType.ToUpper();

        //        string SqlQuery = @"DECLARE @RepairOfflineId INT =  " + _repairOfflineId + @"
        //                        DECLARE @FinalLineId INT= " + finalLine + @"
        //                        DECLARE @KakuLineId INT=  " + _kakuInspectionValue + @"
        //                        DECLARE @modelID VARCHAR(50)='" + ip.modelID + @"'
        //                        DECLARE @Defect_Rank VARCHAR(50) = '" + ip.rankName + @"'
        //                        DECLARE @Defect_Resp VARCHAR(50) = '" + ip.resp + @"'
        //                        DECLARE @Defect_Category VARCHAR(50) = '" + ip.categoryName + @"'
        //                        DECLARE @Declaration_Type VARCHAR(50) = '" + decisionType + @"'
        //                        DECLARE @Vehicle_zone VARCHAR(50) = '" + ip.zone + @"'
        //                        DECLARE @Description VARCHAR(MAX) = '" + description + @"'
        //                        DECLARE @DefectCode VARCHAR(10) = '" + ip.lineId + @"'
        //                        DECLARE @Vehicle_Area VARCHAR(50) = '" + ip.area + @"'
        //                        DECLARE @Vehicle_Area_Id VARCHAR(50)='" + ip.areaPKId + @"'
        //                        DECLARE @Decision VARCHAR(20) = '" + dpvType + @"'
        //                        DECLARE @Suffix VARCHAR(5) = '" + ip.suffix + @"'
        //                        DECLARE @Manual VARCHAR(5) = '" + ip.manual + @"'
        //                        DECLARE @Colour VARCHAR(5) = '" + ip.color + @"'
        //                        DECLARE @WHERE_CONDITION VARCHAR(MAX)
        //                        DECLARE @WHERE_CONDITION1 VARCHAR(MAX)
        //                        DECLARE @SQL VARCHAR(MAX)
                             
								//								IF @Suffix <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' SUFFIX_CD = ''',@Suffix,'''')
        //                        END
						  //  	 IF @Manual <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' MANUAL_CD = ''',@Manual,'''')
        //                        END
        //                        IF @Colour <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' COLOR_CD = ''',@Colour,'''')
        //                        END

        //                        IF @modelID <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION1, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' SUFFIX_CD IN (SELECT VEHICLE_SUFFIX_CODE FROM TB_M_SUFFIX_MASTER WHERE PK_ID_MODEL = ''' + @modelID + ''' AND VEHICLE_SUFFIX_CODE IN (SELECT DISTINCT VEHICLE_SUFFIX_CODE FROM TB_M_SUFFIX_MASTER))';
        //                        END

        //                        IF ISNULL(@WHERE_CONDITION1, '') = ''
        //                        BEGIN
        //                            SET @WHERE_CONDITION1 = 'PK_ID<>0';
        //                        END
								
								
        //                        set @WHERE_CONDITION = ' PK_ID_VEHICLE IN (SELECT PK_ID FROM #Temp_VEH)';

								//IF @Vehicle_zone <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' VEHICLE_ZONE = ''',@Vehicle_zone,'''')
        //                        END
        //                        IF @Defect_Category <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAt( @WHERE_CONDITION ,' DEFECT_CATEGORY = ''' , @Defect_Category , '''');
        //                        END

        //                        IF @Declaration_Type <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' DECLARATION_TYPE = ''', @Declaration_Type , '''');
        //                        END
								//ELSE
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' DECLARATION_TYPE in (1,2,3,4,7)');
								//END


        //                         IF @DefectCode <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_NO like ''%',@DefectCode,'%''')
        //                        END
								
								//IF @Vehicle_Area<> 'ALL'
								//BEGIN
								//		 IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' VEHICLE_AREA=''' , @Vehicle_Area , '''AND DECLARATION_TYPE != 1
								//	');
								//END
								//IF @Vehicle_Area_Id<> ''
								//BEGIN
								//		 IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' VEHICLE_AREA IN (select AREA_NAME from TB_M_AREA_MASTER where PK_ID_AREA_MAIN=''' , @Vehicle_Area_Id , ''') AND  DECLARATION_TYPE = 1');
								//END
								//IF @DefectCode = 'CS'
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION = @WHERE_CONDITION + '  DEFECT_NO NOT LIKE ''%EX%'' AND IS_REOCCURRED = 0 ORDER BY CREATED_DATE ASC';
								//END
								//ELSE
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION = @WHERE_CONDITION + '  DEFECT_NO NOT LIKE ''%CS%'' AND DEFECT_NO NOT LIKE ''%EX%'' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC';
								//END

								//SET @SQL = 'SELECT * 
								//		INTO #TEMP_VEH 
								//		FROM VW_R_VEHICLE 
								//		WHERE ' + @WHERE_CONDITION1 + ';
										
								//		SELECT * 
								//		INTO #TEMP_DEF 
								//		FROM VW_R_VEH_DEFECT_H 
								//		WHERE ' + @WHERE_CONDITION + ';
										
								//		SELECT * FROM #TEMP_DEF;
								//DROP TABLE #TEMP_VEH;
        //                        DROP TABLE #TEMP_DEF;
        //                            ';

        //                        EXEC (@SQL);
								//PRINT @SQL;
        //                        ";
        //        return SqlQuery;
        //    }


        //private string GetRangeWiseQuery2(GetVehicleDefectListIP ip)
        //{
        //    //int finalLine = ip.lineId == "PP" ? 17 : 13;
        //    int finalLine = (ip.PlantCode == "PLANT 2")
        //      ? (ip.lineId == "EX" ? _ppoInspectionValue : _finalInspectionValue)
        //      : (ip.lineId == "PP" ? _ppoInspectionValue : _finalInspectionValue);
        //    string decisionType = ip.decisionType == "ALL" ? "ALL" : " (" + ip.decisionType + ") ";
        //    string description = ip.Description == "" ? "" : "%" + ip.Description + "%";
        //    string dpvType = ip.DpvType == "ALL" ? "ALL" : ip.DpvType.ToUpper();
        //        string SqlQuery = @"DECLARE @RepairOfflineId INT =  " + _repairOfflineId + @"
        //                        DECLARE @FinalLineId INT= " + finalLine + @"
        //                        DECLARE @KakuLineId INT=  " + _kakuInspectionValue + @"
        //                        DECLARE @modelID VARCHAR(50)='" + ip.modelID + @"'
        //                        DECLARE @Defect_Rank VARCHAR(50) = '" + ip.rankName + @"'
        //                        DECLARE @Defect_Resp VARCHAR(50) = '" + ip.resp + @"'
        //                        DECLARE @Defect_Category VARCHAR(50) = '" + ip.categoryName + @"'
        //                        DECLARE @Declaration_Type VARCHAR(50) = '" + decisionType + @"'
        //                        DECLARE @Vehicle_zone VARCHAR(50) = '" + ip.zone + @"'
        //                        DECLARE @Description VARCHAR(MAX) = '" + description + @"'
        //                        DECLARE @DefectCode VARCHAR(10) = '" + ip.lineId + @"'
        //                        DECLARE @Vehicle_Area VARCHAR(50) = '" + ip.area + @"'
        //                        DECLARE @Vehicle_Area_Id VARCHAR(50)='" + ip.areaPKId + @"'
        //                        DECLARE @Decision VARCHAR(20) = '" + dpvType + @"'
        //                        DECLARE @Suffix VARCHAR(5) = '" + ip.suffix + @"'
        //                        DECLARE @Manual VARCHAR(5) = '" + ip.manual + @"'
        //                        DECLARE @Colour VARCHAR(5) = '" + ip.color + @"'
        //                        DECLARE @WHERE_CONDITION VARCHAR(MAX)
        //                        DECLARE @WHERE_CONDITION1 VARCHAR(MAX)
        //                        DECLARE @SQL VARCHAR(MAX)
                             
								//								IF @Suffix <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' SUFFIX_CD = ''',@Suffix,'''')
        //                        END
						  //  	 IF @Manual <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' MANUAL_CD = ''',@Manual,'''')
        //                        END
        //                        IF @Colour <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION1,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION1 = CONCAT(@WHERE_CONDITION1,' COLOR_CD = ''',@Colour,'''')
        //                        END

        //                        IF @modelID <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION1, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION1 = @WHERE_CONDITION1 + ' SUFFIX_CD IN (SELECT VEHICLE_SUFFIX_CODE FROM TB_M_SUFFIX_MASTER WHERE PK_ID_MODEL = ''' + @modelID + ''' AND VEHICLE_SUFFIX_CODE IN (SELECT DISTINCT VEHICLE_SUFFIX_CODE FROM TB_M_SUFFIX_MASTER))';
        //                        END

        //                        IF ISNULL(@WHERE_CONDITION1, '') = ''
        //                        BEGIN
        //                            SET @WHERE_CONDITION1 = 'PK_ID<>0';
        //                        END
								
								
        //                        set @WHERE_CONDITION = ' PK_ID_VEHICLE IN (SELECT PK_ID FROM #Temp_VEH)';

								//IF @Vehicle_zone <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' VEHICLE_ZONE = ''',@Vehicle_zone,'''')
        //                        END
        //                        IF @Defect_Category <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAt( @WHERE_CONDITION ,' DEFECT_CATEGORY = ''' , @Defect_Category , '''');
        //                        END

        //                        IF @Declaration_Type <> 'ALL'
        //                        BEGIN
        //                            IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' DECLARATION_TYPE = ''', @Declaration_Type , '''');
        //                        END
								//ELSE
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION, '') <> ''
        //                            BEGIN
        //                                SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND ';
        //                            END
        //                            SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' DECLARATION_TYPE in (1,2,3,4)');
								//END


        //                         IF @DefectCode <> 'ALL'
        //                        BEGIN
			     //                           IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
			     //                           SET @WHERE_CONDITION = CONCAT(@WHERE_CONDITION,' DEFECT_NO like ''%',@DefectCode,'%''')
        //                        END
								
								//IF @Vehicle_Area<> 'ALL'
								//BEGIN
								//		 IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' VEHICLE_AREA=''' , @Vehicle_Area , '''AND DECLARATION_TYPE != 1
								//	');
								//END
								//IF @Vehicle_Area_Id<> ''
								//BEGIN
								//		 IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION =CONCAT( @WHERE_CONDITION , ' VEHICLE_AREA IN (select AREA_NAME from TB_M_AREA_MASTER where PK_ID_AREA_MAIN=''' , @Vehicle_Area_Id , ''') AND  DECLARATION_TYPE = 1');
								//END
								//IF @DefectCode = 'CS'
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION = @WHERE_CONDITION + '  DEFECT_NO NOT LIKE ''%EX%'' AND IS_REOCCURRED = 0 ORDER BY CREATED_DATE ASC';
								//END
								//ELSE
								//BEGIN
								// IF ISNULL(@WHERE_CONDITION,'') <> ''
			     //                           BEGIN
				    //                            SET @WHERE_CONDITION = @WHERE_CONDITION + ' AND '
			     //                           END
								//	SET @WHERE_CONDITION = @WHERE_CONDITION + '  DEFECT_NO NOT LIKE ''%CS%'' AND DEFECT_NO NOT LIKE ''%EX%'' AND IS_REOCCURED = 0 ORDER BY CREATED_DATE ASC';
								//END

								//SET @SQL = 'SELECT * 
								//		INTO #TEMP_VEH 
								//		FROM VW_R_VEHICLE 
								//		WHERE ' + @WHERE_CONDITION1 + ';
										
								//		SELECT * 
								//		INTO #TEMP_DEF 
								//		FROM VW_R_VEH_DEFECT_H 
								//		WHERE ' + @WHERE_CONDITION + ';
										
								//		select * from VW_R_VEH_DEFECT_D where PK_ID_VEH_DEFECT IN (select PK_ID from #TEMP_DEF);
								//DROP TABLE #TEMP_VEH;
        //                         DROP TABLE #TEMP_DEF; ';
                                
        //                        EXEC (@SQL);
								//PRINT @SQL;
        //                        ";
        //        return SqlQuery;
        //    }
        }
    }