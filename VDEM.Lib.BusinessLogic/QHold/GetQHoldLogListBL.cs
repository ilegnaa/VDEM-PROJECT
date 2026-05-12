using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;
using System.Collections.Generic;
using System;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Globalization;
using DocumentFormat.OpenXml.VariantTypes;

namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQHoldLogListBL : BusinessLogicBC
    {
        public GetQHoldLogListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch data for QHoldLog list
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing data for QHoldLog list</returns>
        //public int GetQHoldLogList(ref GetQHoldLogListIP ip, ref GetQHoldLogListOP op)
        //{
        //    op.qholdLogList = new List<QHoldList>();
        //    DataTable tmpReasonQhold = new DataTable();
        //    string fromDate= string.Empty;
        //    string toDate= string.Empty;
        //    string plant = string.Empty;
        //    //string model = string.Empty;
        //    //if (ip.fromDate != "" && ip.toDate != "")
        //    if(!string.IsNullOrEmpty(ip.fromDate) && !string.IsNullOrEmpty(ip.toDate)) 
        //    {
        //        fromDate = DateTime.ParseExact(ip.fromDate + " 03:00:00",
        //                       "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)
        //                       .ToString("yyyy-MM-dd HH:mm:ss");
        //        toDate = DateTime.ParseExact(ip.toDate + " 02:59:59",
        //                     "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1)
        //                     .ToString("yyyy-MM-dd HH:mm:ss");
        //    }
        //    whereCondition = "WHERE QH.PK_ID > 0 ";
        //    if (!string.IsNullOrEmpty(ip.shift) && ip.shift != "ALL")
        //    {
        //        whereCondition += " and SH.PK_ID = '" + ip.shift + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.areaMain) && ip.areaMain != "ALL")
        //    {
        //        whereCondition += " and QH.VEHICLE_AREA = '" + ip.areaMain + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.resp) && ip.resp != "ALL")
        //    {
        //        whereCondition += " and QH.DEFECT_RESP_SHOP = '" + ip.resp + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.rankName) && ip.rankName != "ALL")
        //    {
        //        whereCondition += " and DR.DEFECT_RANK_NAME = '" + ip.rankName + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.priority) && ip.priority != "ALL")
        //    {
        //        whereCondition += " and QH.DEFECT_PROIRITY = '" + ip.priority + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.zone) && ip.zone != "ALL")
        //    {
        //        whereCondition += " and QH.VEHICLE_ZONE = '" + ip.zone + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.categoryName) && ip.categoryName != "ALL")
        //    {
        //        whereCondition += " and DM.DEFECT_CATAGORY_NAME = '" + ip.categoryName + "' ";
        //    }

        //    if (!string.IsNullOrEmpty(ip.qholdStatus) && ip.qholdStatus != "ALL")
        //    {
        //        whereCondition += " and QH.QHOLD_STATUS = '" + ip.qholdStatus + "' ";
        //    }

        //    //if(ip.description != "")
        //    if (!string.IsNullOrEmpty(ip.description))
        //    {
        //        whereCondition += " and (QH.DEFECT_DESCRIPTION like '%" + ip.description + "%')";
        //    }
        //    //if (ip.plant != "ALL")
        //    //{
        //    //    whereCondition += " and PM.PK_ID =" + ip.plant;
        //    //}
        //    if (!string.IsNullOrEmpty(ip.model) && ip.model != "ALL")
        //    {
        //        whereCondition += " and MM.PK_ID =" + ip.model;
        //    }
        //    if(!string.IsNullOrEmpty(ip.brand) && ip.brand != "ALL")
        //    {
        //        whereCondition += "and BM.PK_ID =" + ip.brand;
        //    }
        //    if (!string.IsNullOrEmpty(ip.engine) && ip.engine != "ALL")
        //    {
        //        whereCondition += "and ET.PK_ID =" + ip.engine;
        //    }

        //    if (ip.suffix != null && ip.suffix.Count > 0 && ip.suffix[0] != "ALL")
        //    {
        //        // Build a SQL "IN" clause for the suffix values
        //        string suffixlist = string.Join(",", ip.suffix.Select(s => "'" + s + "'"));
        //        whereCondition += " and CONCAT(VW.SUFFIX_CD, VW.MANUAL_CD) IN (" + suffixlist + ") ";
        //    }
        //    if (!string.IsNullOrEmpty(ip.color) && ip.color != "ALL")
        //    {
        //        whereCondition += " and VW.COLOR_CD = '" + ip.color + "' ";
        //    }
        //    if (!string.IsNullOrEmpty(ip.fromDate) && !string.IsNullOrEmpty(ip.toDate))
        //    {
        //        whereCondition += " and QH.CREATED_DATE >= '" + fromDate + " 'and QH.CREATED_DATE <= '" + toDate + "' ORDER BY CREATED_DATE DESC";
        //    }
        //    else
        //    {
        //        whereCondition += "ORDER BY CREATED_DATE DESC";
        //    }


        //    string SqlQuery = @"
        //                         SELECT 
        //              DISTINCT(QH.PK_ID),
        //              QH.QHOLD_NO,
        //              QH.TM_ID,
        //              QH.TM_NAME,
        //              QH.SHIFT_NAME,
        //              QH.VEHICLE_AREA,
        //              QH.DEFECT_RESP_SHOP,
        //              QH.DEFECT_RANK,
        //              QH.DEFECT_PROIRITY,
        //              QH.VEHICLE_ZONE,
        //              QH.DEFECT_CATAGORY,
        //              QH.ABNORMILITY_CONDITION,
        //              QH.ACTUAL_VALUE,
        //              QH.STANDARD_CONDITION,
        //              QH.DEFECT_DESCRIPTION,
        //              QH.DEFECT_IMAGE,
        //              QH.QHOLD_STATUS,
        //              QH.CREATED_BY,
        //              QH.CREATED_DATE,
        //              QH.UPDATE_BY,
        //              QH.UPDATE_DATE

        //          FROM TB_M_REASON_QHOLD QH
        //          LEFT JOIN  TB_M_QHOLDLOG_VIN QV ON QH.PK_ID = QV.PK_ID_REASON
        //          LEFT JOIN VW_R_VEHICLE VW ON QV.VIN = VW.VIN
        //          --LEFT JOIN TB_M_SUFFIX_MASTER SM ON VW.SUFFIX_CD = SM.VEHICLE_SUFFIX_CODE
        //          LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
        //          LEFT JOIN TB_M_SUFFIX_MASTER SM on SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD  and SM.PK_ID_KATASHIKI = KM1.PK_ID
        //          LEFT JOIN TB_M_MODEL_MASTER MM ON SM.PK_ID_MODEL = MM.PK_ID
        //          LEFT JOIN TB_M_PLANT_MASTER PM ON SM.PK_ID_PLANT = PM.PK_ID
        //          LEFT JOIN TB_M_BRAND_NAME BM ON SM.PK_ID_BRAND_NAME = BM.PK_ID
        //          LEFT JOIN TB_M_ENGINE_TYPE ET ON SM.PK_ID_ENGINE_TYPE = ET.PK_ID
        //          LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DM ON QH.DEFECT_CATAGORY = DM.PK_ID
        //          LEFT JOIN TB_M_DEFECT_RANK_MASTER DR ON QH.DEFECT_RANK = DR.PK_ID
        //          LEFT JOIN TB_M_SHIFT_MASTER SH ON QH.SHIFT_NAME = SH.SHIFT_NAME
        //          " + whereCondition + @"";

        //    //List<TB_M_REASON_QHOLD> tmpQHoldLog = new List<TB_M_REASON_QHOLD>();
        //    rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpReasonQhold);
        //    if (rc < 0)
        //    {
        //        log.Error("Error: " + errorMessage);
        //        op.returnMessage = errorMessage;
        //        op.returnValue = rc;
        //        return rc;
        //    }

        //    //if (ip.suffix[0] != "ALL")
        //    //{
        //    //    List<TB_R_VEHICLE> tmpVehDetails = new List<TB_R_VEHICLE>();
        //    //    whereCondition = "PK_ID > 0";
        //    //    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehDetails);
        //    //    if (rc < 0)
        //    //    {
        //    //        log.Error("Error: " + errorMessage);
        //    //        op.returnMessage = errorMessage;
        //    //        op.returnValue = rc;
        //    //        return rc;
        //    //    }

        //    //    List<string> tmpValues = ip.suffix;
        //    //    var vehicleVINs = tmpVehDetails.Where(q => tmpValues.Contains(q.SUFFIX_CD)).Select(x=>x.VIN).ToList();

        //    //    List<TB_M_QHOLDLOG_VIN> tmpQHoldVIN = new List<TB_M_QHOLDLOG_VIN>();
        //    //    whereCondition = "PK_ID > 0";
        //    //    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpQHoldVIN);
        //    //    if (rc < 0)
        //    //    {
        //    //        log.Error("Error: " + errorMessage);
        //    //        op.returnMessage = errorMessage;
        //    //        op.returnValue = rc;
        //    //        return rc;
        //    //    }

        //    //    if (tmpQHoldVIN.Count > 0)
        //    //    {
        //    //        var qHoldVinReason = tmpQHoldVIN.Where(q => vehicleVINs.Contains(q.VIN)).Select(x=>x.PK_ID_REASON).ToList();
        //    //        tmpReasonQhold = tmpReasonQhold.AsEnumerable().Where(q => qHoldVinReason.Contains(q.Field<int>("PK_ID"))).CopyToDataTable();
        //    //    }
        //    //    else
        //    //    {
        //    //        op.returnMessage = "No Data Found";
        //    //        op.returnValue = 2;
        //    //        return rc;
        //    //    }
        //    //}
        //    //if (ip.qholdStatus != "ALL")
        //    //{
        //    //    if(ip.qholdStatus =="1")
        //    //    {
        //    //        tmpReasonQhold = tmpReasonQhold.AsEnumerable().Where(x => x.Field<string>("QHOLD_STATUS") == "WORK IN PROGRESS").CopyToDataTable();
        //    //    }
        //    //    else
        //    //    {
        //    //        tmpReasonQhold = tmpReasonQhold.AsEnumerable().Where(x => x.Field<string>("QHOLD_STATUS") == "CLOSED").CopyToDataTable();
        //    //    }
        //    //}

        //    if (tmpReasonQhold.Rows.Count == 0)
        //    {
        //        op.returnMessage = "No Data Found";
        //        op.returnValue = 2;
        //        return rc;
        //    }


        //    if(!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode != "ALL")
        //    {
        //        var lineValue = ip.lineCode;

        //        List<TB_M_QHOLDLOG_VIN> tmpQHoldVIN = new List<TB_M_QHOLDLOG_VIN>();
        //        whereCondition = "WHERE PK_ID > 0";
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpQHoldVIN);
        //        if (rc < 0)
        //        {
        //            log.Error("Error: " + errorMessage);
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }

        //        List<TB_R_VEHICLE> tmpVehDetails = new List<TB_R_VEHICLE>();
        //        whereCondition = "WHERE PK_ID > 0";
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehDetails);
        //        if (rc < 0)
        //        {
        //            log.Error("Error: " + errorMessage);
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }

        //        var LogVinDetails= tmpQHoldVIN.Select(x=>x.VIN).ToList();
        //        tmpVehDetails=tmpVehDetails.Where(x=> LogVinDetails.Contains(x.VIN)).ToList();

        //        string vehIdDetails = string.Join(",",tmpVehDetails.Select(x=>x.PK_ID));

        //        List<TB_R_VEH_DEFECT_H> tmpDefectSummary = new List<TB_R_VEH_DEFECT_H>();
        //        whereCondition = "WHERE PK_ID_VEHICLE IN (" + vehIdDetails + ")";
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectSummary);
        //        if (rc < 0)
        //        {
        //            log.Error("Error: " + errorMessage);
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }

        //        var defectDetails = tmpDefectSummary.Select(x=>x.PK_ID).ToList();
        //        string defectIdDetails = string.Join(",", defectDetails);

        //        List<TB_R_VEH_DEFECT_D> tmpDefectDetailSummary = new List<TB_R_VEH_DEFECT_D>();
        //        whereCondition = "WHERE PK_ID_VEH_DEFECT IN (" + defectIdDetails + ") ORDER BY PK_ID ASC";
        //        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectDetailSummary);
        //        if (rc < 0)
        //        {
        //            log.Error("Error: " + errorMessage);
        //            op.returnMessage = errorMessage;
        //            op.returnValue = rc;
        //            return rc;
        //        }

        //        var lineId = ip.lineMaster.SingleOrDefault(x => x.LINE_CODE.ToUpper() == lineValue.ToUpper()).PK_ID;

        //        //tmpDefectDetailSummary = tmpDefectDetailSummary.Where(x=>x.PK_ID_LINE==lineId).ToList();
        //        //defectDetails = tmpDefectDetailSummary.Select(x => x.PK_ID_VEH_DEFECT).ToList();
        //        defectDetails = tmpDefectDetailSummary.Where(x => x.PK_ID_LINE == lineId).Select(x=>x.PK_ID_VEH_DEFECT).ToList();

        //        //tmpDefectSummary = tmpDefectSummary.Where(x=> defectDetails.Contains(x.PK_ID)).ToList();
        //        //var defectVIN=tmpDefectSummary.Select(x=>x.PK_ID_VEHICLE).ToList();
        //        var defectVIN = tmpDefectSummary.Where(x => defectDetails.Contains(x.PK_ID)).Select(x=>x.PK_ID_VEHICLE).ToList();

        //        //tmpVehDetails = tmpVehDetails.Where(x=> defectVIN.Contains(x.PK_ID)).ToList();
        //        //var vehVIN = tmpVehDetails.Select(x => x.VIN).ToList();
        //        var vehVIN = tmpVehDetails.Where(x => defectVIN.Contains(x.PK_ID)).Select(x=>x.VIN).ToList();


        //        //tmpQHoldVIN = tmpQHoldVIN.Where(x=>vehVIN.Contains(x.VIN)).ToList();
        //        //var reasonIdList = tmpQHoldVIN.Select(x=>x.PK_ID_REASON).ToList();
        //        var reasonIdList = tmpQHoldVIN.Where(x => vehVIN.Contains(x.VIN)).Select(x=>x.PK_ID_REASON).ToList();
        //        if (reasonIdList.Count <= 0)
        //        {
        //            op.returnMessage = "No Data Found";
        //            op.returnValue = 2;
        //            return rc;
        //        }
        //        tmpReasonQhold = tmpReasonQhold.AsEnumerable().Where(x => reasonIdList.Contains(x.Field<int>("PK_ID"))).CopyToDataTable();
        //    }

        //    foreach (DataRow qLog in tmpReasonQhold.Rows)
        //    {
        //        QHoldList list = new QHoldList();
        //        list.PK_ID = (decimal)qLog["PK_ID"];
        //        list.QHOLD_NO = (string)qLog["QHOLD_NO"];
        //        list.TM_ID = (string)qLog["TM_ID"];
        //        list.TM_Name = (string)qLog["TM_Name"];
        //        list.SHIFT_NAME = (string)qLog["SHIFT_NAME"];
        //        list.VEHICLE_AREA = (string)qLog["VEHICLE_AREA"];
        //        list.DEFECT_RESP_SHOP = (string)qLog["DEFECT_RESP_SHOP"];
        //        list.DEFECT_RANK = (string)qLog["DEFECT_RANK"];
        //        list.DEFECT_PROIRITY = (string)qLog["DEFECT_PROIRITY"];
        //        list.VEHICLE_ZONE = (string)qLog["VEHICLE_ZONE"];
        //        list.DEFECT_CATAGORY = (string)qLog["DEFECT_CATAGORY"];
        //        list.ABNORMILITY_CONDITION = (string)qLog["ABNORMILITY_CONDITION"];
        //        list.ACTUAL_VALUE = (string)qLog["ACTUAL_VALUE"];
        //        list.STANDARD_CONDITION = (string)qLog["STANDARD_CONDITION"];
        //        list.DEFECT_DESCRIPTION = (string)qLog["DEFECT_DESCRIPTION"];
        //        list.DEFECT_IMAGE = (string)qLog["DEFECT_IMAGE"];
        //        list.QHOLD_STATUS = (string)qLog["QHOLD_STATUS"];
        //        list.CREATED_BY = (string)qLog["CREATED_BY"];
        //        list.CREATED_DATE = (DateTime?)qLog["CREATED_DATE"];
        //        list.UPDATE_DATE = qLog["UPDATE_DATE"] != DBNull.Value ? (DateTime?)qLog["UPDATE_DATE"] : null;

        //        op.qholdLogList.Add(list);
        //    }

        //    return rc;
        //}

        public int GetQHoldLogList(ref GetQHoldLogListIP ip, ref GetQHoldLogListOP op)
        {
            op.qholdLogList = new List<QHoldList>();
            DataTable tmpReasonQhold = new DataTable();
            string fromDate = string.Empty;
            string toDate = string.Empty;

            if (!string.IsNullOrEmpty(ip.fromDate) && !string.IsNullOrEmpty(ip.toDate))
            {
                fromDate = DateTime.ParseExact(ip.fromDate + " 03:00:00",
                               "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)
                               .ToString("yyyy-MM-dd HH:mm:ss");
                toDate = DateTime.ParseExact(ip.toDate + " 02:59:59",
                             "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1)
                             .ToString("yyyy-MM-dd HH:mm:ss");
            }

            whereCondition = "WHERE QH.PK_ID > 0 ";

            if (!string.IsNullOrEmpty(ip.shift) && ip.shift != "ALL")
            {
                whereCondition += " and SH.PK_ID = '" + ip.shift + "' ";
            }


            if (!string.IsNullOrEmpty(ip.areaMain) && ip.areaMain != "ALL")
            {
                whereCondition += " and QH.VEHICLE_AREA = '" + ip.areaMain + "' ";
            }


            if (!string.IsNullOrEmpty(ip.resp) && ip.resp != "ALL")
            {
                whereCondition += " and QH.DEFECT_RESP_SHOP = '" + ip.resp + "' ";
            }


            if (!string.IsNullOrEmpty(ip.rankName) && ip.rankName != "ALL")
            {
                whereCondition += " and DR.DEFECT_RANK_NAME = '" + ip.rankName + "' ";
            }


            if (!string.IsNullOrEmpty(ip.priority) && ip.priority != "ALL")
            {
                whereCondition += " and QH.DEFECT_PROIRITY = '" + ip.priority + "' ";
            }


            if (!string.IsNullOrEmpty(ip.zone) && ip.zone != "ALL")
            {
                whereCondition += " and QH.VEHICLE_ZONE = '" + ip.zone + "' ";
            }


            if (!string.IsNullOrEmpty(ip.categoryName) && ip.categoryName != "ALL")
            {
                whereCondition += " and DM.DEFECT_CATAGORY_NAME = '" + ip.categoryName + "' ";
            }


            if (!string.IsNullOrEmpty(ip.qholdStatus) && ip.qholdStatus != "ALL")
            {
                whereCondition += " and QH.QHOLD_STATUS = '" + ip.qholdStatus + "' ";
            }


            if (!string.IsNullOrEmpty(ip.description))
            {
                whereCondition += " and (QH.DEFECT_DESCRIPTION like '%" + ip.description + "%')";
            }


            if (!string.IsNullOrEmpty(ip.model) && ip.model != "ALL")
            {
                whereCondition += " and MM.PK_ID =" + ip.model;
            }


            if (!string.IsNullOrEmpty(ip.brand) && ip.brand != "ALL")
            {
                whereCondition += " and BM.PK_ID =" + ip.brand;
            }


            if (!string.IsNullOrEmpty(ip.engine) && ip.engine != "ALL")
            {
                whereCondition += " and ET.PK_ID =" + ip.engine;
            }


            if (ip.suffix != null && ip.suffix.Count > 0 && ip.suffix[0] != "ALL")
            {
                string suffixlist = string.Join(",", ip.suffix.Select(s => "'" + s + "'"));
                whereCondition += " and CONCAT(VW.SUFFIX_CD, VW.MANUAL_CD) IN (" + suffixlist + ") ";
            }

            if (!string.IsNullOrEmpty(ip.color) && ip.color != "ALL")
            {
                whereCondition += " and VW.COLOR_CD = '" + ip.color + "' ";
            }


            if (!string.IsNullOrEmpty(ip.fromDate) && !string.IsNullOrEmpty(ip.toDate))
            {
                whereCondition += " and QH.CREATED_DATE >= '" + fromDate + "' and QH.CREATED_DATE <= '" + toDate + "' ORDER BY CREATED_DATE DESC";
            }

            else
            {
                whereCondition += " ORDER BY CREATED_DATE DESC";
            }


            string SqlQuery = @"
SELECT DISTINCT QH.PK_ID, QH.QHOLD_NO, QH.TM_ID, QH.TM_NAME, QH.SHIFT_NAME,
       QH.VEHICLE_AREA, QH.DEFECT_RESP_SHOP, QH.DEFECT_RANK, QH.DEFECT_PROIRITY,
       QH.VEHICLE_ZONE, QH.DEFECT_CATAGORY, QH.ABNORMILITY_CONDITION,
       QH.ACTUAL_VALUE, QH.STANDARD_CONDITION, QH.DEFECT_DESCRIPTION,
       QH.DEFECT_IMAGE, QH.QHOLD_STATUS, QH.CREATED_BY, QH.CREATED_DATE,
       QH.UPDATE_BY, QH.UPDATE_DATE
FROM TB_M_REASON_QHOLD QH
LEFT JOIN TB_M_QHOLDLOG_VIN QV ON QH.PK_ID = QV.PK_ID_REASON
LEFT JOIN VW_R_VEHICLE VW ON QV.VIN = VW.VIN
LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(VW.MODEL_CD, '-', '')
LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD AND SM.PK_ID_KATASHIKI = KM1.PK_ID
LEFT JOIN TB_M_MODEL_MASTER MM ON SM.PK_ID_MODEL = MM.PK_ID
LEFT JOIN TB_M_PLANT_MASTER PM ON SM.PK_ID_PLANT = PM.PK_ID
LEFT JOIN TB_M_BRAND_NAME BM ON SM.PK_ID_BRAND_NAME = BM.PK_ID
LEFT JOIN TB_M_ENGINE_TYPE ET ON SM.PK_ID_ENGINE_TYPE = ET.PK_ID
LEFT JOIN TB_M_DEFECT_CATAGORY_MASTER DM ON QH.DEFECT_CATAGORY = DM.PK_ID
LEFT JOIN TB_M_DEFECT_RANK_MASTER DR ON QH.DEFECT_RANK = DR.PK_ID
LEFT JOIN TB_M_SHIFT_MASTER SH ON QH.SHIFT_NAME = SH.SHIFT_NAME
" + whereCondition;

            int rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpReasonQhold);
            if (rc < 0 || tmpReasonQhold.Rows.Count == 0)
            {
                op.returnMessage = tmpReasonQhold.Rows.Count == 0 ? "No Data Found" : errorMessage;
                op.returnValue = tmpReasonQhold.Rows.Count == 0 ? 2 : rc;
                return rc;
            }

            //List<int> qholdIds = tmpReasonQhold.AsEnumerable().Select(x => x.Field<int>("PK_ID")).ToList();
            List<int> qholdIds = tmpReasonQhold.AsEnumerable().Select(x => Convert.ToInt32(x["PK_ID"])).ToList();
            //List<int> qholdIds = tmpReasonQhold.AsEnumerable().Select(x => Convert.ToInt32(x.Field<decimal>("PK_ID"))).ToList();
            string qholdIdList = string.Join(",", qholdIds);

            List<TB_R_VEH_DEFECT_H> defectHeaderList = new List<TB_R_VEH_DEFECT_H>();
            whereCondition = "WHERE PK_ID_QHOLD_NO IN (" + qholdIdList + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref defectHeaderList);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            var processIdsFromDefects = defectHeaderList.Select(d => d.PK_ID_PROCESS).Distinct().ToList();

            List<TB_M_PROCESS_MASTER> processMasterList = new List<TB_M_PROCESS_MASTER>();
            if (!string.IsNullOrEmpty(ip.lineCode) && ip.lineCode != "ALL")
            {
                var lineValue = ip.lineCode;
                var pkId = ip.lineMaster
                           .FirstOrDefault(x => x.LINE_CODE.ToUpper() == lineValue.ToUpper())
                           ?.PK_ID;

                if (pkId == null)
                {
                    op.returnMessage = "No matching line found.";
                    op.returnValue = -1;
                    return -1;
                }

                whereCondition = "WHERE PK_ID_LINE = " + pkId;
                //whereCondition = "WHERE PK_ID_LINE = " + ip.lineMaster
                //                    .FirstOrDefault(x => x.LINE_CODE.ToUpper() == lineValue.ToUpper())?.PK_ID;
                rc = dbc.Select(ref errorMessage, whereCondition, ref processMasterList);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var processIdsFromLine = processMasterList.Select(p => p.PK_ID).ToList();

                var matchedQHoldIds = defectHeaderList
                    .Where(d => processIdsFromLine.Contains(d.PK_ID_PROCESS))
                    .Select(d => d.PK_ID_QHOLD_NO)
                    .Distinct()
                    .ToList();

                //tmpReasonQhold = tmpReasonQhold.AsEnumerable()
                //    .Where(x => matchedQHoldIds.Contains((int)x.Field<int>("PK_ID")))
                //    .CopyToDataTable();

                tmpReasonQhold = tmpReasonQhold.AsEnumerable()
                    .Where(x => matchedQHoldIds.Contains(Convert.ToInt32(x["PK_ID"])))
                    .CopyToDataTable();

                //var filteredRows = tmpReasonQhold.AsEnumerable()
                //           .Where(x => matchedQHoldIds.Contains(Convert.ToInt32(x["PK_ID"])));

                //if (filteredRows.Any())
                //{
                //    tmpReasonQhold = filteredRows.CopyToDataTable();
                //}
                //else
                //{
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}

            }

            foreach (DataRow qLog in tmpReasonQhold.Rows)
            {
                QHoldList list = new QHoldList
                {
                    //PK_ID = (decimal)qLog["PK_ID"],
                    PK_ID = Convert.ToDecimal(qLog["PK_ID"]),
                    QHOLD_NO = (string)qLog["QHOLD_NO"],
                    TM_ID = (string)qLog["TM_ID"],
                    TM_Name = (string)qLog["TM_NAME"],
                    SHIFT_NAME = (string)qLog["SHIFT_NAME"],
                    VEHICLE_AREA = (string)qLog["VEHICLE_AREA"],
                    DEFECT_RESP_SHOP = (string)qLog["DEFECT_RESP_SHOP"],
                    DEFECT_RANK = (string)qLog["DEFECT_RANK"],
                    DEFECT_PROIRITY = (string)qLog["DEFECT_PROIRITY"],
                    VEHICLE_ZONE = (string)qLog["VEHICLE_ZONE"],
                    DEFECT_CATAGORY = (string)qLog["DEFECT_CATAGORY"],
                    ABNORMILITY_CONDITION = (string)qLog["ABNORMILITY_CONDITION"],
                    ACTUAL_VALUE = (string)qLog["ACTUAL_VALUE"],
                    STANDARD_CONDITION = (string)qLog["STANDARD_CONDITION"],
                    DEFECT_DESCRIPTION = (string)qLog["DEFECT_DESCRIPTION"],
                    DEFECT_IMAGE = (string)qLog["DEFECT_IMAGE"],
                    QHOLD_STATUS = (string)qLog["QHOLD_STATUS"],
                    CREATED_BY = (string)qLog["CREATED_BY"],
                    CREATED_DATE = (DateTime?)qLog["CREATED_DATE"],
                    UPDATE_DATE = qLog["UPDATE_DATE"] != DBNull.Value ? (DateTime?)qLog["UPDATE_DATE"] : null
                };
                op.qholdLogList.Add(list);
            }

            return rc;
        }
    }
}