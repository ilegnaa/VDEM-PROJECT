using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using DocumentFormat.OpenXml.Drawing;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemMappingInfoBL : BusinessLogicBC
    {
        public GetCheckItemMappingInfoBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch a CheckItems Mapping Info.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItems Mapping Info.</returns>
        public int GetCheckItemMappingInfo(ref GetCheckItemMappingInfoIP ip, ref GetCheckItemMappingInfoOP op)
        {
            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 AND PK_ID_MODEL=" + Convert.ToInt32(ip.modelPkId);

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            var ColorList = tmpModelColor.GroupBy(x => x.VEHICLE_COLOR_CODE).Select(x => x.First()).ToList().OrderBy(x => x.VEHICLE_COLOR_CODE);

            List<TB_M_CHECK_ITEM_SFX_PR_MAP> tmpCheckMap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpSpecMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            string SqlnewQuery,processIds = "";
            string prsValues = "";

            if (ip.isCheckOrSpec)
            {
                whereCondition = "WHERE PK_ID>0";
                if (ip.linePkId != "ALL" && ip.linePkId != "")
                {
                    List<TB_M_PROCESS_MASTER> tmpPrs = new List<TB_M_PROCESS_MASTER>();
                    //string Cond = " Where PK_ID = " + ip.lineID;
                    string Cond;

                    if (!string.IsNullOrEmpty(ip.linePkId))
                    {
                        Cond = " Where PROCESS_CATEGORY='Inspection Process' AND PK_ID_LINE = " + ip.lineID;
                    }
                    else
                    {
                        Cond = " Where PROCESS_CATEGORY='Inspection Process' AND PK_ID = " + ip.ProcessPkId;
                    }
                    rc = dbc.Select(ref errorMessage, Cond, ref tmpPrs);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    prsValues = string.Join(",", tmpPrs.Select(x => x.PK_ID).ToArray());

                    if (prsValues != "")
                    {
                        whereCondition = "where CSM.PK_ID > 0 AND  CSM.PK_ID_PROCESS in ( " + prsValues + " )";
                        processIds = prsValues;
                    }
                    else
                    {
                        return rc;
                    }
                }
                if (ip.ProcessPkId != "ALL" && ip.ProcessPkId != "")
                {
                    whereCondition = "WHERE  CSM.PK_ID_PROCESS =" + ip.ProcessPkId;
                    processIds= ip.ProcessPkId;

                }
                if (!ip.isFromSchedule)
                {
                    whereCondition += " AND CSM.START_SCHEDULE_PK_ID <= C.PK_ID AND (CSM.END_SCHEDULE_PK_ID is null OR CSM.END_SCHEDULE_PK_ID > C.PK_ID)";
                }
                else
                {
                    if (ip.IsModified)
                    {
                        whereCondition += " AND (CSM.START_SCHEDULE_PK_ID =C.PK_ID  OR  CSM.END_SCHEDULE_PK_ID=C.PK_ID )";
                    }
                    else
                    {
                        whereCondition += " AND CSM.START_SCHEDULE_PK_ID <=C.PK_ID AND (CSM.END_SCHEDULE_PK_ID is null OR CSM.END_SCHEDULE_PK_ID >C.PK_ID)" ;
                    }
                }

                DataTable OscheduleData1 = new DataTable();
                SqlnewQuery = GetSqlQuery(ref ip, prsValues);
                SqlnewQuery += @"
			        SELECT CSM.* FROM TB_M_CHECK_ITEM_SFX_PR_MAP CSM 
			        JOIN CTE C ON C.PK_ID_PROCESS = CSM.PK_ID_PROCESS AND C.PK_ID_MODEL=CSM.PK_ID_MODEL
			        " + whereCondition + @" AND C.ROW_NUM=1  ORDER BY PK_ID DESC
                        ";
                log.Info("Query:" + SqlnewQuery);

                rc = dbc.ExecuteSql(ref errorMessage, SqlnewQuery, ref OscheduleData1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                var rows = OscheduleData1.Rows;
                int totalRows = rows.Count;

                tmpCheckMap = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>(totalRows);
                //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCheckMap);
                //if (rc < 0)
                //{
                //    log.Error("Error: " + errorMessage);
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}
                for (int i = 0; i < totalRows; i++)
                {
                    var row = rows[i];

                    var item = new TB_M_CHECK_ITEM_SFX_PR_MAP
                    {
                        PK_ID = row.Field<decimal>("PK_ID"),
                        PK_ID_PLANT =row.Field<decimal>("PK_ID_PLANT"),
                        PK_ID_DIVISION = row.Field<decimal>("PK_ID_DIVISION"),
                        PK_ID_MODEL = row.Field<decimal>("PK_ID_MODEL"),
                        PK_ID_PROCESS = row.Field<decimal>("PK_ID_PROCESS"),
                        PK_ID_KATASHIKI = row.Field<decimal>("PK_ID_KATASHIKI"),
                        PK_ID_SUFFIX = row.Field<decimal>("PK_ID_SUFFIX"),
                        PK_ID_COLOR = row.Field<decimal>("PK_ID_COLOR"),
                        PK_ID_MANUAL = row.Field<decimal>("PK_ID_MANUAL"),
                        PK_ID_AREA = row.Field<decimal>("PK_ID_AREA"),
                        AREA_SEQUENCE = row.Field<decimal>("AREA_SEQUENCE"),
                        PK_ID_INSP_CHECK_ITEM = row.Field<decimal>("PK_ID_INSP_CHECK_ITEM"),
                        INSP_CHECK_ITEM_SEQUENCE = row.Field<decimal>("INSP_CHECK_ITEM_SEQUENCE"),
                        IS_ACTIVE = row.Field<bool?>("IS_ACTIVE"),
                        CREATED_BY = row.Field<string>("CREATED_BY"),
                        CREATED_DATE = row.Field<DateTime?>("CREATED_DATE"),
                        UPDATE_BY = row.Field<string>("UPDATE_BY"),
                        UPDATE_DATE = row.Field<DateTime?>("UPDATE_DATE"),
                        START_SCHEDULE_PK_ID = row.Field<decimal?>("START_SCHEDULE_PK_ID"),
                        END_SCHEDULE_PK_ID = row.Field<decimal?>("END_SCHEDULE_PK_ID"),
                    };

                    tmpCheckMap.Add(item);
                }


                if (tmpCheckMap.Count > 0)
                {
                    tmpCheckMap = tmpCheckMap.GroupBy(x => new
                    {
                        x.PK_ID_PLANT,
                        x.PK_ID_DIVISION,
                        x.PK_ID_PROCESS,
                        x.PK_ID_MODEL,
                        x.PK_ID_SUFFIX,
                        x.PK_ID_KATASHIKI,
                        x.PK_ID_COLOR,
                        x.PK_ID_AREA,
                        x.PK_ID_MANUAL,
                        x.AREA_SEQUENCE,
                        x.PK_ID_INSP_CHECK_ITEM,
                        x.INSP_CHECK_ITEM_SEQUENCE,
                        x.START_SCHEDULE_PK_ID,
                        x.END_SCHEDULE_PK_ID

                    }).ToList().Select(c => new TB_M_CHECK_ITEM_SFX_PR_MAP()
                    {
                        PK_ID = c.FirstOrDefault().PK_ID,
                        PK_ID_PLANT = c.Key.PK_ID_PLANT,
                        PK_ID_DIVISION = c.Key.PK_ID_DIVISION,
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
                }
            }
            else
            {
                whereCondition = "WHERE PK_ID>0 ";
                if (ip.linePkId != "ALL" && ip.linePkId != "")
                {
                    List<TB_M_PROCESS_MASTER> tmpPrs = new List<TB_M_PROCESS_MASTER>();
                    //string Cond = " Where PK_ID_LINE = " + ip.linePkId;
                    string Cond;
                    if (!string.IsNullOrEmpty(ip.linePkId))
                    {
                        Cond = " Where PROCESS_CATEGORY='Inspection Process' AND PK_ID_LINE = " + ip.linePkId;
                    }
                    else
                    {
                        Cond = "WHERE IS_ACTIVE = 1 AND PK_ID =" + ip.ProcessPkId;
                    }
                    rc = dbc.Select(ref errorMessage, Cond, ref tmpPrs);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    prsValues = string.Join(",", tmpPrs.Select(x => x.PK_ID).ToArray());

                    if (prsValues != "")
                    {
                        whereCondition = "where SM.PK_ID > 0 AND SM.PK_ID_PROCESS in ( " + prsValues + " )";
                        processIds = prsValues;
                    }
                    else
                    {
                        return rc;
                    }
                }
                if (ip.ProcessPkId != "ALL" && ip.ProcessPkId != "")
                {
                    whereCondition = "WHERE  SM.PK_ID_PROCESS =" + ip.ProcessPkId;
                    processIds = ip.ProcessPkId;
                }
                if (!ip.isFromSchedule)
                {
                    whereCondition += " AND SM.START_SCHEDULE_PK_ID <= C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID > C.PK_ID)";
                }
                else
                {
                    if (ip.IsModified)
                    {
                        whereCondition += " AND (SM.START_SCHEDULE_PK_ID =C.PK_ID  OR  SM.END_SCHEDULE_PK_ID=C.PK_ID )";
                    }
                    else
                    {
                        whereCondition +=  " AND SM.START_SCHEDULE_PK_ID <=C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID >C.PK_ID)";
                    }
                }

                DataTable OscheduleData1 = new DataTable();
                SqlnewQuery = GetSqlQuery(ref ip, prsValues);
                SqlnewQuery += @"
			            SELECT SM.* FROM TB_M_SPEC_CHECKLIST_MAPPING SM 
			            JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
			            " + whereCondition + @" AND C.ROW_NUM=1  ORDER BY PK_ID DESC
                            ";
                //rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecMap);
                //if (rc < 0)
                //{
                //    log.Error("Error: " + errorMessage);
                //    op.returnMessage = errorMessage;
                //    op.returnValue = rc;
                //    return rc;
                //}
                rc = dbc.ExecuteSql(ref errorMessage, SqlnewQuery, ref OscheduleData1);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                var rows = OscheduleData1.Rows;
                int totalRows = rows.Count;

                tmpSpecMap = new List<TB_M_SPEC_CHECKLIST_MAPPING>(totalRows);
                for (int i = 0; i < totalRows; i++)
                {
                    var row = rows[i];

                    var item = new TB_M_SPEC_CHECKLIST_MAPPING
                    {
                        PK_ID = row.Field<decimal>("PK_ID"),
                        PK_ID_PLANT = row.Field<decimal>("PK_ID_PLANT"),
                        PK_ID_DIVISION = row.Field<decimal>("PK_ID_DIVISION"),
                        PK_ID_MODEL = row.Field<decimal>("PK_ID_MODEL"),
                        PK_ID_PROCESS = row.Field<decimal>("PK_ID_PROCESS"),
                        PK_ID_KATASHIKI = row.Field<decimal>("PK_ID_KATASHIKI"),
                        PK_ID_SUFFIX = row.Field<decimal>("PK_ID_SUFFIX"),
                        PK_ID_COLOR = row.Field<decimal>("PK_ID_COLOR"),
                        PK_ID_MANUAL = row.Field<decimal>("PK_ID_MANUAL"),
                        PK_ID_STANDARD_SPEC = row.Field<decimal>("PK_ID_STANDARD_SPEC"),
                        PK_ID_SPEC_CHECK_ITEM = row.Field<decimal>("PK_ID_SPEC_CHECK_ITEM"),
                        SPEC_CHECK_ITEM_SEQUENCE = row.Field<decimal>("SPEC_CHECK_ITEM_SEQUENCE"),
                        IS_ACTIVE = row.Field<bool?>("IS_ACTIVE"),
                        CREATED_BY = row.Field<string>("CREATED_BY"),
                        CREATED_DATE = row.Field<DateTime?>("CREATED_DATE"),
                        UPDATE_BY = row.Field<string>("UPDATE_BY"),
                        UPDATE_DATE = row.Field<DateTime?>("UPDATE_DATE"),
                        START_SCHEDULE_PK_ID = row.Field<decimal?>("START_SCHEDULE_PK_ID"),
                        END_SCHEDULE_PK_ID = row.Field<decimal?>("END_SCHEDULE_PK_ID"),
                    };

                    tmpSpecMap.Add(item);
                }
            }

            DataTable tmpSuffix = new DataTable();

            string SqlQuery = @"SELECT SM.PK_ID, SM.VEHICLE_SUFFIX_CODE, KM.PK_ID KAT_PK_ID, KM.KATASHIKI_CD FROM TB_M_SUFFIX_MASTER SM
                                LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.PK_ID = SM.PK_ID_KATASHIKI ORDER BY SM.VEHICLE_SUFFIX_CODE ASC";

            if (ip.modelPkId != "ALL" && ip.modelPkId != "")
            {
                SqlQuery = @"SELECT SM.PK_ID, SM.VEHICLE_SUFFIX_CODE, KM.PK_ID KAT_PK_ID, KM.KATASHIKI_CD FROM TB_M_SUFFIX_MASTER SM
                                LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.PK_ID = SM.PK_ID_KATASHIKI WHERE SM.PK_ID_MODEL = " + ip.modelPkId + " ORDER BY SM.VEHICLE_SUFFIX_CODE ASC";
            }
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSuffix.Rows != null && tmpSuffix.Rows.Count > 0)
            {
                foreach (DataRow row in tmpSuffix.Rows)
                {
                    SUFFIX_MASTER tmpSfx = new SUFFIX_MASTER();
                    tmpSfx.sufPkiD = (decimal)row["PK_ID"];
                    tmpSfx.suffixCode = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmpSfx.katPkiD = (decimal)row["KAT_PK_ID"];
                    tmpSfx.katskCode = row["KATASHIKI_CD"].ToString();
                    ip.suffixMaster.Add(tmpSfx);
                }
            }

            List<TB_M_MANUAL_SFX_MAP> tmpVehicleManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE=1 order by VEHICLE_MANUAL_CODE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<string> Colors = new List<string>();

            if (ip.isCheckOrSpec)
            {
                foreach (var color in ColorList)
                {
                    MapObject obj = new MapObject();
                    obj.ColorCode = color.VEHICLE_COLOR_CODE;

                    List<Tuple<string, string>> katValues = new List<Tuple<string, string>>();
                    List<Tuple<string, string>> SuffixValue = new List<Tuple<string, string>>();
                    List<Tuple<string, string>> CountValues = new List<Tuple<string, string>>();

                    foreach (var suffix in ip.suffixMaster)
                    {
                        var isPresent = tmpModelColor.Any(x => x.PK_ID_SUFFIX == suffix.sufPkiD && x.VEHICLE_COLOR_CODE == color.VEHICLE_COLOR_CODE);

                        var isColorDone = Colors.Any(x => x == color.VEHICLE_COLOR_CODE);
                        var modelid = Convert.ToDecimal(ip.modelPkId);
                        if (isPresent && !isColorDone)
                        {
                            var UniqueColors = tmpModelColor.Where(x => x.VEHICLE_COLOR_CODE == color.VEHICLE_COLOR_CODE && x.PK_ID_MODEL == modelid).ToList();
                            var DistinctSuffix = UniqueColors.GroupBy(x => x.PK_ID_SUFFIX).Select(x => x.First()).ToList().Select(x => x.PK_ID_SUFFIX).ToList();

                            foreach (var col in UniqueColors)
                            {
                                var manuals = tmpVehicleManual.Where(x => x.PK_ID_SUFFIX == col.PK_ID_SUFFIX && x.PK_ID_MODEL == modelid).ToList();

                                foreach (var item in manuals)
                                {
                                    var katskCode = ip.suffixMaster.Find(x => x.katPkiD == col.PK_ID_KATASHIKI)?.katskCode;
                                    var suffixCode = ip.suffixMaster.Find(x => x.sufPkiD == col.PK_ID_SUFFIX)?.suffixCode;
                                    var sufManual = suffixCode + item.VEHICLE_MANUAL_CODE;

                                    katValues.Add(Tuple.Create(katskCode, sufManual));
                                    SuffixValue.Add(Tuple.Create(sufManual, sufManual));
                                    CountValues.Add(Tuple.Create(tmpCheckMap.
                                        Where(x => x.PK_ID_COLOR == col.PK_ID
                                        && x.PK_ID_SUFFIX == col.PK_ID_SUFFIX
                                        && x.PK_ID_KATASHIKI == col.PK_ID_KATASHIKI
                                        && x.PK_ID_MANUAL == item.PK_ID
                                        && x.PK_ID_MODEL== modelid).Count().ToString(), sufManual));
                                }
                            }

                            Colors.Add(color.VEHICLE_COLOR_CODE);
                        }
                        else if (isColorDone && isPresent) { }
                        else
                        {
                            var manuals = tmpVehicleManual.Where(x => x.PK_ID_SUFFIX == suffix.sufPkiD && x.PK_ID_MODEL == modelid).ToList();

                            foreach (var item in manuals)
                            {
                                var sufManual = suffix.suffixCode + item.VEHICLE_MANUAL_CODE;

                                katValues.Add(Tuple.Create(suffix.katskCode, sufManual));
                                SuffixValue.Add(Tuple.Create(sufManual, sufManual));
                                CountValues.Add(Tuple.Create("-", sufManual));
                            }
                        }
                    }

                    var kat = katValues.OrderBy(x => x.Item2);
                    var sfx = SuffixValue.OrderBy(x => x.Item2);
                    var cnt = CountValues.OrderBy(x => x.Item2);

                    List<string> Orgkat = kat.Select(x => x.Item1).ToList();
                    List<string> OrgsFx = sfx.Select(x => x.Item1).ToList();
                    List<string> Orgcnt = cnt.Select(x => x.Item1).ToList();

                    obj.katashikiCode = Orgkat;
                    obj.suffixCode = OrgsFx;
                    obj.Value = Orgcnt;
                    op.CheckItemMapData.Add(obj);
                }
            }
            else
            {
                foreach (var color in ColorList)
                {
                    MapObject obj = new MapObject();
                    obj.ColorCode = color.VEHICLE_COLOR_CODE;

                    List<Tuple<string, string>> katValues = new List<Tuple<string, string>>();
                    List<Tuple<string, string>> SuffixValue = new List<Tuple<string, string>>();
                    List<Tuple<string, string>> CountValues = new List<Tuple<string, string>>();

                    foreach (var suffix in ip.suffixMaster)
                    {
                        var isPresent = tmpModelColor.Any(x => x.PK_ID_SUFFIX == suffix.sufPkiD && x.VEHICLE_COLOR_CODE == color.VEHICLE_COLOR_CODE);

                        var isColorDone = Colors.Any(x => x == color.VEHICLE_COLOR_CODE);

                        var modelid = Convert.ToDecimal(ip.modelPkId);
                        if (isPresent && !isColorDone)
                        {
                            var UniqueColors = tmpModelColor.Where(x => x.VEHICLE_COLOR_CODE == color.VEHICLE_COLOR_CODE && x.PK_ID_MODEL == modelid).ToList();
                            var DistinctSuffix = UniqueColors.GroupBy(x => x.PK_ID_SUFFIX).Select(x => x.First()).ToList().Select(x => x.PK_ID_SUFFIX).ToList();

                            foreach (var col in UniqueColors)
                            {
                                var manuals = tmpVehicleManual.Where(x => x.PK_ID_SUFFIX == col.PK_ID_SUFFIX && x.PK_ID_MODEL==modelid).ToList();

                                foreach (var item in manuals)
                                {
                                    var katskCode = ip.suffixMaster.Find(x => x.katPkiD == col.PK_ID_KATASHIKI)?.katskCode;
                                    var suffixCode = ip.suffixMaster.Find(x => x.sufPkiD == col.PK_ID_SUFFIX)?.suffixCode;
                                    var sufManual = suffixCode + item.VEHICLE_MANUAL_CODE;

                                    katValues.Add(Tuple.Create(katskCode, sufManual));
                                    SuffixValue.Add(Tuple.Create(sufManual, sufManual));
                                    CountValues.Add(Tuple.Create(tmpSpecMap.
                                        Where(x => x.PK_ID_COLOR == col.PK_ID
                                        && x.PK_ID_SUFFIX == col.PK_ID_SUFFIX
                                        && x.PK_ID_KATASHIKI == col.PK_ID_KATASHIKI
                                        && x.PK_ID_MANUAL == item.PK_ID
                                        && x.PK_ID_MODEL == modelid).Count().ToString(), sufManual));
                                }
                            }

                            Colors.Add(color.VEHICLE_COLOR_CODE);
                        }
                        else if (isColorDone && isPresent) { }
                        else
                        {
                            var manuals = tmpVehicleManual.Where(x => x.PK_ID_SUFFIX == suffix.sufPkiD && x.PK_ID_MODEL == modelid).ToList();
                            //var manuals = tmpVehicleManual.Where(x => x.PK_ID_SUFFIX == suffix.sufPkiD).ToList();

                            foreach (var item in manuals)
                            {
                                var sufManual = suffix.suffixCode + item.VEHICLE_MANUAL_CODE;

                                katValues.Add(Tuple.Create(suffix.katskCode, sufManual));
                                SuffixValue.Add(Tuple.Create(sufManual, sufManual));
                                CountValues.Add(Tuple.Create("-", sufManual));
                            }
                        }
                    }

                    var kat = katValues.OrderBy(x => x.Item2);
                    var sfx = SuffixValue.OrderBy(x => x.Item2);
                    var cnt = CountValues.OrderBy(x => x.Item2);

                    List<string> Orgkat = kat.Select(x => x.Item1).ToList();
                    List<string> OrgsFx = sfx.Select(x => x.Item1).ToList();
                    List<string> Orgcnt = cnt.Select(x => x.Item1).ToList();

                    obj.katashikiCode = Orgkat;
                    obj.suffixCode = OrgsFx;
                    obj.Value = Orgcnt;
                    op.CheckItemMapData.Add(obj);
                }
            }

            return rc;
        }
        public string GetSqlQuery(ref GetCheckItemMappingInfoIP ip, string prsValues)
        {
            string query = "";
            if (ip.IsModified || (ip.isFromSchedule && ip.IsSameSchedule))
            {
                query = @"
                            WITH CTE AS (
                            SELECT *,
                            ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                            FROM TB_M_SCHEDULE SCH
                            WHERE PK_ID=" + ip.ShedulePKID + @"
                            )";
            }
            else
            {
                if (ip.isFromSchedule && !ip.IsSameSchedule)
                {
                    if (ip.ProcessPkId == "ALL")
                    {
                        query = @"
                                WITH CTE AS (
                                SELECT *,
                                ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                                FROM TB_M_SCHEDULE SCH
                                WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + prsValues + @") AND ((PK_ID_PROCESS=" + ip.ScheduleProcess + @") OR (PK_ID_PROCESS <> " + ip.ScheduleProcess + @" AND MOBILE_SYNCH_DATETIME IS NOT NULL))
                                ) ";
                    }
                    else
                    {
                        query = @"
                                WITH CTE AS (
                                SELECT *,
                                ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                                FROM TB_M_SCHEDULE SCH
                                WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + prsValues + @") AND MOBILE_SYNCH_DATETIME IS NOT NULL
                                )";
                    }
                }
                else
                {
                    query = @"                        
                            WITH CTE AS (
                            SELECT *,
                            ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                            FROM TB_M_SCHEDULE SCH
                            WHERE SCH.IS_ACTIVE = 1 AND (SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND ( PK_ID_VEHICLE IS NOT NULL OR PK_ID_SUBASSY IS NOT NULL)) AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + prsValues + @")
                            )";
                }
            }

            return query;
        }
    }

}
