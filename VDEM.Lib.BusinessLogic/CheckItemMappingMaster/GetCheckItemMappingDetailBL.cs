using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.Interface.KatashikiMaster;
using VDEM.Lib.Interface.SuffixMaster;
using System.Data;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemMappingDetailBL : BusinessLogicBC
    {
        public GetCheckItemMappingDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific CheckItemMapping.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItemMapping data</returns>
        public int GetCheckItemMappingDetail(ref GetCheckItemMappingDetailIP ip, ref GetCheckItemMappingDetailOP op)
        {
            TB_M_CHECK_ITEM_SFX_PR_MAP tmpCheckItem = new TB_M_CHECK_ITEM_SFX_PR_MAP();
            whereCondition = " Where PK_ID = '" + ip.pkId + "' and PK_ID_MODEL = '" + ip.modelcod + "'";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.areaPkID = tmpCheckItem.PK_ID_AREA.ToString();

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> CheckItem = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            whereCondition = " Where PK_ID_PROCESS = '" + tmpCheckItem.PK_ID_PROCESS +
                             "' and PK_ID_PLANT = '" + tmpCheckItem.PK_ID_PLANT +
                              "' and PK_ID_DIVISION = '" + tmpCheckItem.PK_ID_DIVISION +
                              "' and PK_ID_SUFFIX = '" + tmpCheckItem.PK_ID_SUFFIX +
                             "' and PK_ID_MODEL = '" + tmpCheckItem.PK_ID_MODEL +
                             "' and PK_ID_COLOR = '" + tmpCheckItem.PK_ID_COLOR +
                             "' and PK_ID_KATASHIKI = '" + tmpCheckItem.PK_ID_KATASHIKI +
                             "' and PK_ID_MANUAL = '" + tmpCheckItem.PK_ID_MANUAL +
                             "' and IS_ACTIVE = 1 and START_SCHEDULE_PK_ID<='" +ip.PK_ID_SCHEDULE + "' and (END_SCHEDULE_PK_ID is null or END_SCHEDULE_PK_ID>'"+ip.PK_ID_SCHEDULE+"')  order by AREA_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref CheckItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemMapMaster = CheckItem;

            string values = string.Join(",", CheckItem.Select(x => x.PK_ID_AREA).Distinct().ToArray());

            if (!string.IsNullOrEmpty(values))
            {

                var res = op.checkItemMapMaster.GroupBy(x => new {
                    x.PK_ID_PLANT,
                    x.PK_ID_DIVISION,
                    x.PK_ID_PROCESS,
                    x.PK_ID_MODEL,
                    x.PK_ID_SUFFIX,
                    x.PK_ID_KATASHIKI,
                    x.PK_ID_COLOR,
                    x.PK_ID_MANUAL,
                    x.PK_ID_AREA,
                    x.AREA_SEQUENCE,
                    x.PK_ID_INSP_CHECK_ITEM,
                    x.INSP_CHECK_ITEM_SEQUENCE
                }).ToList();

                op.checkItemMapMaster = res.Select(c => new TB_M_CHECK_ITEM_SFX_PR_MAP()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PLANT = c.Key.PK_ID_PLANT,
                    PK_ID_DIVISION=c.Key.PK_ID_DIVISION,   
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_MODEL = c.Key.PK_ID_MODEL,
                    PK_ID_KATASHIKI = c.Key.PK_ID_KATASHIKI,
                    PK_ID_SUFFIX = c.Key.PK_ID_SUFFIX,
                    PK_ID_COLOR = c.Key.PK_ID_COLOR,
                    PK_ID_MANUAL = c.Key.PK_ID_MANUAL,
                    PK_ID_AREA = c.Key.PK_ID_AREA,
                    AREA_SEQUENCE = c.Key.AREA_SEQUENCE,
                    PK_ID_INSP_CHECK_ITEM = c.Key.PK_ID_INSP_CHECK_ITEM,
                    INSP_CHECK_ITEM_SEQUENCE = c.Key.INSP_CHECK_ITEM_SEQUENCE,
                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE,
                    START_SCHEDULE_PK_ID = c.FirstOrDefault().START_SCHEDULE_PK_ID,
                    END_SCHEDULE_PK_ID = c.FirstOrDefault().END_SCHEDULE_PK_ID
                }).ToList();


                List<TB_M_INSP_CHECKITEM> tmpItem = new List<TB_M_INSP_CHECKITEM>();
                whereCondition = " Where PK_ID_VEHICLE_AREA in ( " + values + " )" + " and PK_ID_MODEL_CODE = '" + ip.modelcod + "' order by VEHICLE_INSPECTION_CHECK_ITEM ASC";
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpItem);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.checkItemList = tmpItem;

                if (tmpItem.Count > 0)
                {
                    string CheckPkId = string.Join(",", tmpItem.Select(x => x.PK_ID).ToArray());
                    decimal[] CheckArray = tmpItem.Select(x => x.PK_ID).ToArray();

                    List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmCheckItemGrOpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
                    whereCondition = " Where PK_ID_INSP_CHEKITEM  in ( " + CheckPkId + " )";
                    
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmCheckItemGrOpAbnormal);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    for (var i = 0; i < CheckArray.Length; i++)
                    {
                        bool IsPresent = tmCheckItemGrOpAbnormal.Any(cus => cus.PK_ID_INSP_CHEKITEM == CheckArray[i]);
                        /*
                           * For Inspection process mapping 
                           * 1. VHMS - Null/0 Abnormal conditions is available but problem source is not mapped -- Need to include
                           * 2. Abnormal conditions is available but problem source is not mapped & Already mapped with inspection process -- Need to include
                           * 3. Abnromal conditions is available but problem source is not mapped & VHMS is yes
                           *       & not mapped with inspection process -- Need to exclude
                      */

                        bool IsSourceNotMapped = tmCheckItemGrOpAbnormal.Any(cus => cus.PK_ID_INSP_CHEKITEM == CheckArray[i] &&
                                                cus.PK_ID_PROBLEM_SRC == 0 && cus.IS_VHMS == true);
                        bool IsProcessMapped = CheckItem.Any(x => x.PK_ID_INSP_CHECK_ITEM == CheckArray[i]);

                        if (IsProcessMapped) IsSourceNotMapped = !IsProcessMapped;

                        if (IsPresent == false || IsSourceNotMapped)
                        {
                            op.checkItemList.RemoveAll(x => x.PK_ID == CheckArray[i]);
                        }
                    }
                }
            }

            DataTable oDtSpecItem = new DataTable();
            string strQuery = @"SELECT MM.MODEL_NAME, PM.PLANT_NAME ,LM.LINE_NAME , LM.PK_ID  FROM TB_M_LINE_MASTER LM
	                            LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = LM.PK_ID_PLANT
	                            LEFT JOIN TB_M_MODEL_MASTER MM ON  MM.PK_ID = " + tmpCheckItem.PK_ID_MODEL +
                                "WHERE LM.PK_ID in (SELECT PK_ID_LINE FROM TB_M_PROCESS_MASTER WHERE PK_ID = " + tmpCheckItem.PK_ID_PROCESS + ")";
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oDtSpecItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (oDtSpecItem != null && oDtSpecItem.Rows != null && oDtSpecItem.Rows.Count > 0)
            {
                op.modelName = oDtSpecItem.Rows[0]["MODEL_NAME"].ToString();
                op.plantName = oDtSpecItem.Rows[0]["PLANT_NAME"].ToString();
                op.lineName = oDtSpecItem.Rows[0]["LINE_NAME"].ToString();
                op.linePkID = oDtSpecItem.Rows[0]["PK_ID"].ToString();
            }

            return rc;
        }

        public int GetTypeMasterData(ref GetCheckItemMappingDetailIP ip, ref GetSuffixMasterOP op)
        {
            if (ip.pkId == "TB_M_ENGINE_TYPE")
            {
                List<TB_M_ENGINE_TYPE> tmpData = new List<TB_M_ENGINE_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by ENGINE_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.engineType = tmpData;
            }
            if (ip.pkId == "TB_M_BRAND_NAME")
            {
                List<TB_M_BRAND_NAME> tmpData = new List<TB_M_BRAND_NAME>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by BRAND_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.brandName = tmpData;
            }
            if (ip.pkId == "TB_M_TRANSMISSION_TYPE")
            {
                List<TB_M_TRANSMISSION_TYPE> tmpData = new List<TB_M_TRANSMISSION_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by TRANSMISSION_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.transmissionType = tmpData;
            }
            if (ip.pkId == "TB_M_DRIVE_TYPE")
            {
                List<TB_M_DRIVE_TYPE> tmpData = new List<TB_M_DRIVE_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by DRIVE_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.driveType = tmpData;
            }
            if (ip.pkId == "TB_M_HANDLE_TYPE")
            {
                List<TB_M_HANDLE_TYPE> tmpData = new List<TB_M_HANDLE_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by HANDLE_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.handleType = tmpData;
            }
            if (ip.pkId == "TB_M_FUEL_TYPE")
            {
                List<TB_M_FUEL_TYPE> tmpData = new List<TB_M_FUEL_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by FUEL_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.fuelType = tmpData;
            }
            if (ip.pkId == "TB_M_GRADE_TYPE")
            {
                List<TB_M_GRADE_TYPE> tmpData = new List<TB_M_GRADE_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by GRADE_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.gradeType = tmpData;
            }
            if (ip.pkId == "TB_M_DESTINATION")
            {
                List<TB_M_DESTINATION> tmpData = new List<TB_M_DESTINATION>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by DESTINATION_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.destination = tmpData;
            }
            if (ip.pkId == "TB_M_EMISSION_TYPE")
            {
                List<TB_M_EMISSION_TYPE> tmpData = new List<TB_M_EMISSION_TYPE>();
                whereCondition = "Where PK_ID > 0 and IS_ACTIVE = 1 order by EMISSION_NAME";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpData);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.emissionType = tmpData;
            }

            op.returnValue = 2;

            return rc;
        }
    }
}
