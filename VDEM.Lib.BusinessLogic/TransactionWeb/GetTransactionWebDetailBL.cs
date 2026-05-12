using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Database.Enumerators;
using System.Data;
using System;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Drawing;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using Microsoft.IdentityModel.Tokens;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetTransactionWebDetailBL : BusinessLogicBC
    {
        private int _cngInspectionValue;
        public GetTransactionWebDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public void Initialize(GetTransactionWebDetailIP ip)
        {

            _cngInspectionValue = ip.CngInspection;
        }
        /// <summary>
        /// Business logic to fetch detail of specific TransactionWeb.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing TransactionWeb data</returns>
        public int GetTransactionWebDetail(ref GetTransactionWebDetailIP ip, ref GetTransactionWebDetailOP op)
        {
            Initialize(ip);
            TB_R0_VEHICLE tmpVeh = new TB_R0_VEHICLE();
            TB_R_VEHICLE tmpVehicle = new TB_R_VEHICLE();
            whereCondition = " Where VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
           
            op.vehicleDetail = tmpVehicle;

            var VehicleKat = tmpVehicle.MODEL_CD;
            var VehicleSuffix = tmpVehicle.SUFFIX_CD;
            decimal ModelID = 0;
            var PlantCode = ip.PlantCode;
            if (!string.IsNullOrEmpty(VehicleKat)){
                if (tmpVehicle.MODEL_CD.Contains("-"))
                {
                    VehicleKat = tmpVehicle.MODEL_CD.Replace("-", "").Trim();
                }

                List<TB_M_KATASHIKI_MASTER> tmpKat = new List<TB_M_KATASHIKI_MASTER>();
                whereCondition = " Where IS_ACTIVE=1 ";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKat);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                foreach (var item in tmpKat)
                {
                    if (item.KATASHIKI_CD.Contains("-"))
                    {
                        item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                    }
                }
                var matchedKat = tmpKat.FirstOrDefault(item => item.KATASHIKI_CD == VehicleKat);
                 ModelID = matchedKat!=null?matchedKat.PK_ID_MODEL:0;

                TB_M_MODEL_MASTER tmpModel = new TB_M_MODEL_MASTER();
                whereCondition = "where PK_ID = " + ModelID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.model = tmpModel;
            }
               else if (PlantCode == "PLANT 1" && tmpVehicle.PK_ID > 0)
            {

                List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
                whereCondition = " Where IS_ACTIVE=1 ";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var matchedSuf=tmpSuffix.FirstOrDefault(item => item.VEHICLE_SUFFIX_CODE == VehicleSuffix);
                ModelID=matchedSuf.PK_ID_MODEL;

                TB_M_MODEL_MASTER tmpModel = new TB_M_MODEL_MASTER();
                whereCondition = "where PK_ID = " + ModelID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.model = tmpModel;


            }
            List<TB_M_LINE_MASTER> tmpLinediv = new List<TB_M_LINE_MASTER>();
            whereCondition = "WHERE PK_ID=" + ip.linePkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLinediv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
                decimal divid = ip.divisionId==0?tmpLinediv[0].PK_ID_DIVISION:ip.divisionId;
                decimal Plantid = tmpLinediv[0].PK_ID_PLANT;
           
            List<TB_M_DIVISION_MASTER> tmpdivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = "WHERE PK_ID>0 and IS_ACTIVE=1 and PK_ID_PLANT=" + Plantid;
            rc = dbc.Select(ref errorMessage,whereCondition, ref tmpdivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.divisionMaster = tmpdivision;

            decimal? Shopid = tmpdivision.FirstOrDefault(x => x.PK_ID == divid).PK_ID_DEFECT_RESP_SHOP;

            op.isVehKaku = tmpVehicle.KAKU_STATUS == null ? false : tmpVehicle.KAKU_STATUS == true ? true : false;

            if (tmpVehicle.PK_ID == 0)
            {
                
                whereCondition = " Where VIN = '" + ip.vinNo + "'";
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVeh);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                var VehicleKatR0 = tmpVeh.MODEL_CD;
                var VehicleSuffixR0 = tmpVeh.SUFFIX_CD;
                if (!string.IsNullOrEmpty(VehicleKatR0))
                {
                    if (tmpVeh.MODEL_CD.Contains("-"))
                    {
                        VehicleKatR0 = tmpVeh.MODEL_CD.Replace("-", "").Trim();
                    }

                    List<TB_M_KATASHIKI_MASTER> tmpKat = new List<TB_M_KATASHIKI_MASTER>();
                    whereCondition = " Where IS_ACTIVE=1 ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKat);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    foreach (var item in tmpKat)
                    {
                        if (item.KATASHIKI_CD.Contains("-"))
                        {
                            item.KATASHIKI_CD = item.KATASHIKI_CD.Replace("-", "");
                        }
                    }
                    var matchedKat = tmpKat.FirstOrDefault(item => item.KATASHIKI_CD == VehicleKatR0);
                    if(matchedKat == null || matchedKat.PK_ID_MODEL == 0)
                    {
                        rc = 5;
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    ModelID = matchedKat.PK_ID_MODEL;
                    TB_M_MODEL_MASTER tmpModel = new TB_M_MODEL_MASTER();
                    whereCondition = "where PK_ID = " + ModelID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.model = tmpModel;

                }
                else if (PlantCode == "PLANT 1")
                {

                    List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
                    whereCondition = " Where IS_ACTIVE=1 ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    var matchedSuf = tmpSuffix.FirstOrDefault(item => item.VEHICLE_SUFFIX_CODE == VehicleSuffixR0);
                    ModelID = matchedSuf.PK_ID_MODEL;
                    TB_M_MODEL_MASTER tmpModel = new TB_M_MODEL_MASTER();
                    whereCondition = "where PK_ID = " + ModelID;
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    op.model = tmpModel;

                }
                var tmpSummary = JsonConvert.SerializeObject(tmpVeh);
                op.vehicleDetail = JsonConvert.DeserializeObject<TB_R_VEHICLE>(tmpSummary);

                op.isVehKaku = true;

                List<TB_R0_VEH_DEFECT_H> tmpDefects = new List<TB_R0_VEH_DEFECT_H>();
                List<TB_R0_VEH_DEFECT_H> allDefectss = new List<TB_R0_VEH_DEFECT_H>();
                whereCondition = " Where PK_ID_VEHICLE = '" + tmpVeh.PK_ID + "'" + " and PK_ID_DIVISION=" + divid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref allDefectss);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                tmpDefects = allDefectss.Where(x => x.DECLARATION_TYPE == 1 || x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 3 || x.DECLARATION_TYPE == 4 || x.DECLARATION_TYPE ==9).ToList();

                op.vehicleEntry = tmpDefects.Select(x => new { x.PK_ID_PROCESS, x.VEHICLE_ENTRY }).AsEnumerable().Select(x => new Tuple<decimal, decimal>(x.PK_ID_PROCESS, x.VEHICLE_ENTRY)).ToList();

                var filtercheckitem = allDefectss.Where(x => x.DECLARATION_TYPE == 1).ToList();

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
                whereCondition = "where VEHICLE_INSPECTION_CHECK_ITEM in ( '" + checkitems + "' )"+ " and PK_ID_DIVISION=" + divid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkItemMaster = tmpCheckItem;

                var filterspeCitem = allDefectss.Where(x => x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 6).ToList();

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
                whereCondition = "where SPEC_CHECK_ITEM_NAME in ( '" + specitems + "' )" + " and PK_ID_DIVISION=" + divid;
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
            else
            {
                if (ModelID == 0)
                {
                    rc = 5;
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                List<TB_R_VEH_DEFECT_H> tmpDefects = new List<TB_R_VEH_DEFECT_H>();
                List<TB_R_VEH_DEFECT_H> allDefectss = new List<TB_R_VEH_DEFECT_H>();
                whereCondition = " Where PK_ID_VEHICLE = '" + tmpVehicle.PK_ID + "' and PK_ID_DIVISION =" + divid + " and DECLARATION_TYPE IN (1,2,3,4,7,9)";
                rc = dbc.Select(ref errorMessage, whereCondition, ref allDefectss);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                tmpDefects = allDefectss.Where(x => x.DECLARATION_TYPE == 1 || x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 3 || x.DECLARATION_TYPE == 4 || x.DECLARATION_TYPE == 9 || x.DECLARATION_TYPE == 7).ToList();

                if (ip.iSEntryNew == true && tmpVehicle.KAKU_STATUS == false && divid == ip.QIDivisionId)
                {
                    PutTransactionEntryStatusIP ipdc = new PutTransactionEntryStatusIP();
                    PutTransactionEntryStatusOP opdc = new PutTransactionEntryStatusOP();
                    ipdc.linePkId = ip.linePkId;
                    ipdc.vehDefects = tmpDefects;
                    ipdc.VehPkId = tmpVehicle.PK_ID.ToString();
                    ipdc.DefectStatusChangeTo = ip.DefectStatusChangeTo;
                    PutTransactionEntryStatusBL BL = new PutTransactionEntryStatusBL(ref dbc);
                    BL.PutTransactionEntryStatus(ref ipdc, ref opdc);
                }

                op.vehicleEntry = tmpDefects.Select(x => new { x.PK_ID_PROCESS, x.VEHICLE_ENTRY }).AsEnumerable().Select(x => new Tuple<decimal, decimal>(x.PK_ID_PROCESS, x.VEHICLE_ENTRY)).ToList();

                var filtercheckitem = allDefectss.Where(x => x.DECLARATION_TYPE == 1).ToList();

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
                whereCondition = "where VEHICLE_INSPECTION_CHECK_ITEM in ( '" + checkitems + "' )" + " and PK_ID_DIVISION=" + divid;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.checkItemMaster = tmpCheckItem;

                var filterspeCitem = allDefectss.Where(x => x.DECLARATION_TYPE == 2 || x.DECLARATION_TYPE == 6).ToList();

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
                whereCondition = "where SPEC_CHECK_ITEM_NAME in ( '" + specitems + "' )" + " and PK_ID_DIVISION=" + divid;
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
            DataTable tmpdata = new DataTable();
            string suffixname = tmpVehicle.PK_ID == 0 ? tmpVeh.SUFFIX_CD : VehicleSuffix;
            string katname = tmpVehicle.PK_ID == 0 ? tmpVeh.MODEL_CD.Replace("-", "") : tmpVehicle.MODEL_CD.Replace("-", "");
            string querynew = @"SELECT BM.BRAND_NAME FROM TB_M_SUFFIX_MASTER SM 
                                JOIN TB_M_MODEL_MASTER MM ON MM.PK_ID = SM.PK_ID_MODEL
                                JOIN TB_M_KATASHIKI_MASTER KM ON KM.PK_ID=  SM.PK_ID_KATASHIKI
                                JOIN TB_M_BRAND_NAME BM ON BM.PK_ID = SM.PK_ID_BRAND_NAME
                                WHERE SM.IS_ACTIVE=1 AND REPLACE(KM.KATASHIKI_CD,'-','') = '"+ katname + @"' AND SM.VEHICLE_SUFFIX_CODE='"+ suffixname + @"' AND MM.PK_ID ="+ op.model.PK_ID+@" ";
            rc = dbc.ExecuteSql(ref errorMessage, querynew, ref tmpdata);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmpdata.Rows.Count > 0)
            {
                 op.brandname = tmpdata.Rows[0]["BRAND_NAME"].ToString();
            }

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT= "+Plantid+ " order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.lineMaster = tmpLine;

            List<TB_M_LINE_PITCH_MASTER> LinepitchData = new List<TB_M_LINE_PITCH_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 AND PK_ID_PLANT=" + Plantid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref LinepitchData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.LinepitchData = LinepitchData;

            List<TB_M_LINE_SFX_MAP> tmpLineSfxMap = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = " Where PK_ID > 0";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLineSfxMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var LineValue = tmpLine.FirstOrDefault(x => x.IS_POSTPLANTISNP == true);
            string inputStr = op.vehicleDetail.SUFFIX_CD + op.vehicleDetail.MANUAL_CD;

            if (_cngInspectionValue != 0)
            {
                //if (tmpLine.SingleOrDefault(x => x.PK_ID == _cngInspectionValue).IS_MANDATORY == true)
                //{
                	TB_M_LINE_SFX_MAP cngline = null;
                    /*var cngline = tmpLineSfxMap.SingleOrDefault(x => x.PK_ID_LINE == 14);*/
                    if (ModelID > 0)
                    {
                        cngline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == _cngInspectionValue && x.PK_ID_MODEL == ModelID);
                    }
                    else
                    {
                        cngline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == _cngInspectionValue);
                    }
                    if (cngline != null)
                    {
                        List<string> Suffixes = cngline.SUFFIX_STR.Split(',').ToList();
                        if (Suffixes.Any(x => x == "ALL"))
                        {
                            op.isCngVehicle = true;
                        }
                        else
                        {
                            op.isCngVehicle = Suffixes.Any(x => x == inputStr);
                        }
                    }
                //}
            }

            if (LineValue != null)
            {
                TB_M_LINE_SFX_MAP selectedline = null;

                if (ModelID > 0)
                {
                     selectedline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == LineValue.PK_ID && x.PK_ID_MODEL == ModelID);
                }
                else
                {
                     selectedline = tmpLineSfxMap.FirstOrDefault(x => x.PK_ID_LINE == LineValue.PK_ID );
                }

                if (selectedline != null)
                {
                    List<string> Suffixes = selectedline.SUFFIX_STR.Split(',').ToList();
                    if (Suffixes.Any(x => x == "ALL"))
                    {
                        op.isExportVehicle = true;
                    }
                    else
                    {
                        op.isExportVehicle = Suffixes.Any(x => x == inputStr);
                    }
                }
            }

            List<TB_M_DEFECT_RESP_MASTER> tmpResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.respMaster = tmpResp;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1  order by PROCESS_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.processMaster = tmpProcess;

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpReinsp = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT=" + Plantid  ;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReinsp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.reinspMaster = tmpReinsp;

            DataTable tmpRes = new DataTable();
            string SqlQuery = @"SELECT RM.PK_ID,RM.REASON,RM.PK_ID_DEFECT_RESPONSIBILITY,DR.DEFECT_RESP_SHOP_NAME
                                FROM TB_M_REASON_MASTER RM
                                LEFT JOIN TB_M_DEFECT_RESP_MASTER DR ON DR.PK_ID = RM.PK_ID_DEFECT_RESPONSIBILITY
                                WHERE RM.PK_ID_DIVISION="+ divid;
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpRes);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpRes.Rows != null && tmpRes.Rows.Count > 0)
            {
                foreach (DataRow row in tmpRes.Rows)
                {
                    REASON_MASTER tmpkt = new REASON_MASTER();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_DEFECT_RESPONSIBILITY = (decimal)row["PK_ID_DEFECT_RESPONSIBILITY"];
                    tmpkt.DEFECT_RESP_SHOP_NAME = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmpkt.REASON = row["REASON"].ToString();
                    op.reasonMaster.Add(tmpkt);
                }
            }

            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT="+ Plantid + " order by DEFECT_RANK_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.rankMaster = tmpRank;

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpCategory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT="+ Plantid + " order by DEFECT_CATAGORY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.categoryMaster = tmpCategory;

            List<TB_M_AREA_MAIN> tmpArea = new List<TB_M_AREA_MAIN>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT="+ Plantid+ " order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaMain = tmpArea;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnoraml = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT="+ Plantid+" order by ABNORMAL_CONDITION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnoraml);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalCondition = tmpAbnoraml;

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT="+ Plantid + " order by ZONE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.zoneMaster = tmpZone;

            List<TB_M_AREA_MASTER> tmpAreaElement = new List<TB_M_AREA_MASTER>();
            whereCondition = "where PK_ID > 0 and IS_ACTIVE = 1 and PK_ID_PLANT=" + Plantid + " order by AREA_NAME ASC";
 
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaElement);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaElement = tmpAreaElement;

            TB_M_APP_SETTINGS tmpApp = new TB_M_APP_SETTINGS();
            whereCondition = "Where PK_ID_DIVISION = " + divid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpApp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.passCode = tmpApp.TRANS_CODE;
			if(op.isCngVehicle==false)
			{
                op.lineMaster = tmpLine.Where(x => x.PK_ID != _cngInspectionValue).ToList();
			}

            List<TB_R_HENKATEN_VEHICLE_MAP> tmpHenkaten = new List<TB_R_HENKATEN_VEHICLE_MAP>();
            whereCondition = "where IS_ACTIVE=1 and PK_ID_VEHICLE=" + op.vehicleDetail.PK_ID;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkaten);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpHenkaten.Count > 0)
            {
                op.isHenkaten = true;
            }
            else
            {
                op.isHenkaten = false;
            }
            if (op.isHenkaten == true)
            {
                string henkatenIds = string.Join(',', tmpHenkaten.Select(x => x.PK_ID_HENKATEN).Distinct().ToArray());
                if (henkatenIds != "")
                {
                    DataTable henkatenDefects = new DataTable();
                    string HenkatenSqlQuery = @"
                                                -- CheckItem defects
                                                SELECT 'CheckItemDefects' AS DefectType,COUNT(*) AS RecordCount FROM TB_R_CRITICAL_CHECKITEMS CC
                                                JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = CC.PK_ID_VEHICLE AND VDH.PK_ID_CHEKITEM_GR_ABR_CON = CC.PK_ID_CHEKITEM_GR_ABR_CON
                                                WHERE CC.PK_ID_VEHICLE = " + op.vehicleDetail.PK_ID + " AND CC.PK_ID_HENKATEN IN (" + henkatenIds + @") AND CC.IS_SPEC_ITEM = 0 AND CC.IS_ACTIVE = 1 AND VDH.DEFECT_NO IS NOT NULL AND ISNULL(IS_REOCCURED,0) = 0 AND VDH.IS_CLOSED = 0

                                                UNION ALL

                                                -- Spec item defects
                                                SELECT 'SpecItemDefects' AS DefectType,COUNT(*) AS RecordCount FROM TB_R_CRITICAL_CHECKITEMS CC
                                                JOIN TB_R_VEH_DEFECT_H VDH ON VDH.PK_ID_VEHICLE = CC.PK_ID_VEHICLE AND VDH.PK_ID_CHECKITEM = CC.PK_ID_CHECKITEM
                                                WHERE CC.PK_ID_VEHICLE = " + op.vehicleDetail.PK_ID + " AND CC.PK_ID_HENKATEN IN (" + henkatenIds + @") AND CC.IS_SPEC_ITEM = 1 AND CC.IS_ACTIVE = 1 AND VDH.DEFECT_NO IS NOT NULL AND ISNULL(IS_REOCCURED,0) = 0 AND VDH.IS_CLOSED = 0

                                                UNION ALL

                                                -- Declaration type 8
                                                SELECT 'DeclarationType8' AS DefectType,COUNT(*) AS RecordCount FROM TB_R_VEH_DEFECT_H
                                                WHERE DECLARATION_TYPE = 8 AND ISNULL(IS_REOCCURED,0) = 0 AND IS_CLOSED = 0 AND PK_ID_VEHICLE = " + op.vehicleDetail.PK_ID+ @"

                                                UNION ALL
                                                -- critical checkItems
                                                SELECT 'CriticalItems' AS DefectType,COUNT(*) AS RecordCount FROM TB_R_CRITICAL_CHECKITEMS WHERE INSPECTED_BY IS NULL AND INSPECTED_DATE IS NULL AND  PK_ID_VEHICLE = " + op.vehicleDetail.PK_ID+ @" AND PK_ID_HENKATEN IN (" + henkatenIds + @")
                                                "
                                                ;
                    rc = dbc.ExecuteSql(ref errorMessage, HenkatenSqlQuery, ref henkatenDefects);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    op.IshenkatenDefects = henkatenDefects.AsEnumerable().Any(row => Convert.ToInt32(row["RecordCount"]) != 0);
                }
            }
            List<TB_M_SUB_ASSEMBLY_PART_MASTER> subassydetail = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            whereCondition = "Where PK_ID>0 and IS_ACTIVE=1 AND PK_ID_DIVISION = "+ divid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref subassydetail);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (subassydetail.Count > 0)
            {
                Parallel.ForEach(subassydetail, item =>
                {
                    if (System.IO.File.Exists(item.PHOTO_PATH))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(item.PHOTO_PATH);
                        item.PHOTO_PATH = Convert.ToBase64String(fileBytes);
                    }
                });
                op.subassydetail = subassydetail;
                if (ModelID != 0)
                {   TB_M_SUFFIX_MASTER sfxmaster = new TB_M_SUFFIX_MASTER();
                    whereCondition = "Where IS_ACTIVE=1 AND PK_ID_MODEL=" + ModelID+" AND VEHICLE_SUFFIX_CODE ='"+ tmpVehicle.SUFFIX_CD+"'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref sfxmaster);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    TB_M_MANUAL_SFX_MAP tmpmanual = new TB_M_MANUAL_SFX_MAP();
                    whereCondition = "Where IS_ACTIVE=1 AND PK_ID_SUFFIX=" + sfxmaster.PK_ID + " AND PK_ID_MODEL=" + ModelID+" AND VEHICLE_MANUAL_CODE='"+tmpVehicle.MANUAL_CD+"'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmanual);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    string subparts = string.Join(',', subassydetail.Select(x => x.PK_ID).ToArray());
                    List<TB_M_SUB_ASSEMBLY_SFX_MAP> SubAssySfxMap = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
                    whereCondition = "Where IS_ACTIVE =1 AND PK_ID_MODEL =" + ModelID+" AND PK_ID_SUFFIX="+sfxmaster.PK_ID+" AND PK_ID_MANUAL="+ tmpmanual.PK_ID + " AND PK_ID_SUB_ASSEMBLY IN ("+subparts+")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref SubAssySfxMap);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    var sfxSubAssy = new HashSet<decimal>(SubAssySfxMap.Select(x => x.PK_ID_SUB_ASSEMBLY));
                     op.subAssyDetailsList = subassydetail
                     .Where(x => sfxSubAssy.Contains(x.PK_ID))
                     .Select(x => new SubAssemblyDetailInfo
                     {
                         PK_ID = x.PK_ID,
                         PK_ID_PROCESS = x.PK_ID_PROCESS_MASTER,
                         IsMarriageProcess = true
                     })
                     .ToList();
                }
            }
            List<TB_M_USER_MASTER> tmpUser = new List<TB_M_USER_MASTER>();
            whereCondition = "where IS_ACTIVE=1 and PK_ID_USER_DIVISON=" + ip.divisionId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUser);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.userMaster = tmpUser;
            List<TB_M_LINE_SFX_MAP> linesfxmap = new List<TB_M_LINE_SFX_MAP>();
            whereCondition = "Where IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref linesfxmap);
            if (rc < 0)
            {
                log.Error("Error:" + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (linesfxmap.Count > 0)
            {
                var sfxman = "";
                if (tmpVehicle.PK_ID != 0)
                {
                    sfxman = tmpVehicle.SUFFIX_CD + tmpVehicle.MANUAL_CD ;
                }
                else
                {
                    sfxman = tmpVeh.SUFFIX_CD + tmpVeh.MANUAL_CD;
                }
                linesfxmap = linesfxmap.Where(x => x.PK_ID_MODEL == ModelID && (x.SUFFIX_STR == "ALL" || x.SUFFIX_STR.Split(',').Contains(sfxman))).ToList();
                op.linesfxmap = linesfxmap;
            }
            return rc;
        }
    }
}
