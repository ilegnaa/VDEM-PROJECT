using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System;
using static VDEM.Lib.Interface.CheckItemMappingMaster.GetCheckItemMappingListOP;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecCheckItemMappingListBL : BusinessLogicBC
    {
        public GetSpecCheckItemMappingListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch CheckItem Mapping master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing CheckItem Mapping master data</returns>
        public int GetSpecCheckItemMappingList(ref GetSpecCheckItemMappingListIP ip, ref GetSpecCheckItemMappingListOP op)
        {
            
            string tempQuery = string.Empty;
            List<TB_M_SPEC_CHECKLIST_MAPPING> tmpCheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            List<TB_M_SPEC_CHECKLIST_MAPPING> filteredSpecItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            string ProcessPkIds = "";
            if (ip.linePkId != "ALL")
            {
                List<TB_M_PROCESS_MASTER> tmpPrs = new List<TB_M_PROCESS_MASTER>();
                string Cond = " Where PK_ID_LINE = " + ip.linePkId;
                log.Info("whereCondition :  " + Cond);
                rc = dbc.Select(ref errorMessage, Cond, ref tmpPrs);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                string prsValues = string.Join(",", tmpPrs.Select(x => x.PK_ID).ToArray());
                ProcessPkIds = prsValues;
                if (ip.processPKId == "ALL")
                {

                    if (prsValues != "")
                    {
                        whereCondition = "where SM.PK_ID > 0 and SM.PK_ID_PROCESS in ( " + prsValues + " )";
                    }
                    else
                    {
                        return rc;
                    }
                }
                else
                {
                    whereCondition = "where SM.PK_ID > 0";
                }
            }

            if (ip.processPKId != "ALL")
            {
                whereCondition += " and SM.PK_ID_PROCESS = " + ip.processPKId;
                ProcessPkIds = ip.processPKId;
            }

            if (ip.plantPKId != "ALL")
            {
                whereCondition += " and SM.PK_ID_PLANT = " + ip.plantPKId;
            }

            if (ip.divisionPKId != "ALL")
            {
                whereCondition += " and SM.PK_ID_DIVISION = " + ip.divisionPKId;
            }

            // if (ip.modelPKId == "")
            if (ip.modelPKId != "ALL")
            {
                whereCondition += " and SM.PK_ID_MODEL = " + ip.modelPKId;
            }

            if (ip.katashikiPkId != "ALL")
            {
                whereCondition += " and SM.PK_ID_KATASHIKI = " + ip.katashikiPkId;
            }

            if (ip.suffixPkId != "ALL")
            {
                whereCondition += " and SM.PK_ID_SUFFIX = " + ip.suffixPkId;
            }

            if (ip.manualPkId != "ALL")
            {
                whereCondition += " and SM.PK_ID_MANUAL = " + ip.manualPkId;
            }

            if (ip.colorCode != "ALL")
            {
                whereCondition += " and SM.PK_ID_COLOR IN (SELECT PK_ID FROM TB_M_MODEL_COLOR WHERE VEHICLE_COLOR_CODE =" +
                "(SELECT VEHICLE_COLOR_CODE FROM TB_M_MODEL_COLOR WHERE PK_ID = " + ip.colorCode + " AND IS_ACTIVE=1))";
            }

            if (ip.SpecItemPkId != "")
            {
                List<TB_M_SPEC_CHECKLIST_MASTER> tmp = new List<TB_M_SPEC_CHECKLIST_MASTER>();
                string Condtn = " Where  PK_ID_MODEL_CODE="+ip.modelPKId +" AND PK_ID_DIVISION="+ip.divisionPKId +" AND SPEC_CHECK_ITEM_NAME = '" + ip.SpecItemPkId + "'";
                log.Info("whereCondition :  " + Condtn);
                rc = dbc.Select(ref errorMessage, Condtn, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                whereCondition += " and SM.PK_ID_SPEC_CHECK_ITEM = " + tmp[0].PK_ID;
            }
            DataTable OscheduleData = new DataTable();
            DataTable OscheduleData1 = new DataTable();
            string strQuerynew = "";
            if (ip.isFromSchedule && ip.IsSameSchedule)
            {
                strQuerynew = @"			
                                 WITH CTE AS (
                                  SELECT *,
                                  ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                                  FROM TB_M_SCHEDULE SCH
                                  WHERE SCH.PK_ID = "+ip.PK_ID_SCHEDULE+@"
                                  )
                                   ";
            }
            else
            {
                strQuerynew = @"
                                 WITH CTE AS (
                                  SELECT *,
                                  ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                                  FROM TB_M_SCHEDULE SCH
                                  WHERE SCH.IS_ACTIVE = 1 AND MOBILE_SYNCH_DATETIME IS NOT NULL
                                  )
                                ";
            }
            strQuerynew += @"
                                SELECT C.PK_ID,C.PK_ID_PLANT,C.PK_ID_DIVISION,C.PK_ID_MODEL,C.PK_ID_PROCESS,CONCAT('SM','-',DRM.DEFECT_RESP_SHOP_CD,'-',PM.PROCESS_CODE,'-',C.SCHEDULE_YEAR,'-',C.SCHEDULE_SEQUENCE) AS SCHEDULE_ID,C.SCHEDULE_IMPLIMENT_DATE,C.SCHEDULE_IMPLIMENT_TIME,C.PK_ID_VEHICLE,C.PK_ID_SUBASSY,C.MOBILE_SYNCH_DATETIME FROM CTE C
                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = C.PK_ID_PROCESS 
                                JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = C.PK_ID_DIVISION
                                JOIN TB_M_DEFECT_RESP_MASTER DRM ON DRM.PK_ID = DM.PK_ID_DEFECT_RESP_SHOP
                                WHERE C.ROW_NUM = 1 AND DM.PK_ID =" + ip.divisionPKId + @" AND C.PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @")
                                ";
            rc = dbc.ExecuteSql(ref errorMessage, strQuerynew, ref OscheduleData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            int rowCount = OscheduleData?.Rows.Count ?? 0;
            List<ScheduleMappingData> scheduledata = new List<ScheduleMappingData>(rowCount);
            if (OscheduleData.Rows.Count > 0)
            {
                foreach (DataRow row in OscheduleData.Rows)
                {
                    ScheduleMappingData tmpschedule = new ScheduleMappingData();
                    tmpschedule.PK_ID = Convert.ToDecimal(row["PK_ID"]);
                    tmpschedule.PK_ID_PLANT = Convert.ToDecimal(row["PK_ID_PLANT"]);
                    tmpschedule.PK_ID_DIVISION = Convert.ToDecimal(row["PK_ID_DIVISION"]);
                    tmpschedule.PK_ID_MODEL = Convert.ToDecimal(row["PK_ID_MODEL"]);
                    tmpschedule.PK_ID_PROCESS = Convert.ToDecimal(row["PK_ID_PROCESS"]);
                    tmpschedule.SCHEDULE_ID = row["SCHEDULE_ID"].ToString();
                    tmpschedule.SCHEDULE_IMPLIMENT_DATE = row["SCHEDULE_IMPLIMENT_TIME"] != DBNull.Value ? (DateTime)row["SCHEDULE_IMPLIMENT_DATE"] : DateTime.MinValue;
                    tmpschedule.SCHEDULE_IMPLIMENT_TIME = row["SCHEDULE_IMPLIMENT_TIME"] != DBNull.Value ? (TimeSpan)row["SCHEDULE_IMPLIMENT_TIME"] : TimeSpan.Parse("00:00:00");
                    tmpschedule.PK_ID_VEHICLE = row["PK_ID_VEHICLE"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_VEHICLE"]) : 0;
                    tmpschedule.PK_ID_SUBASSY = row["PK_ID_SUBASSY"] != DBNull.Value ? Convert.ToDecimal(row["PK_ID_SUBASSY"]) : 0;
                    tmpschedule.MOBILE_SYNCH_DATETIME = row["MOBILE_SYNCH_DATETIME"] != DBNull.Value ? (DateTime)row["MOBILE_SYNCH_DATETIME"] : DateTime.MinValue;
                    scheduledata.Add(tmpschedule);
                }
            }
            op.scheduleMappingData = scheduledata;
            if (ip.isFromSchedule && ip.processPKId != "ALL")
            {
                DataTable Data = new DataTable();
                string Sqlnewquery = @"
                                   SELECT ISNULL((SELECT TOP 1 Activitystarted FROM (
                                    SELECT 1 AS Activitystarted FROM TB_M_CHECK_ITEM_SFX_PR_MAP 
                                        WHERE PK_ID_PROCESS = " + ip.processPKId + @" AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_DIVISION = " + ip.divisionPKId + @" 
                                         AND (START_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @"))
                                        UNION ALL
                                        SELECT 1 AS Activitystarted FROM TB_M_SPEC_CHECKLIST_MAPPING 
                                        WHERE PK_ID_PROCESS = " + ip.processPKId + @" AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_DIVISION = " + ip.divisionPKId + @" 
                                         AND (START_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + ip.PK_ID_SCHEDULE + @")
                                    ) )AS t),0) as Activitystarted";

                rc = dbc.ExecuteSql(ref errorMessage, Sqlnewquery, ref Data);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                op.IsActivityStarted = Convert.ToInt32(Data.Rows[0]["Activitystarted"]) == 1 ? true : false;
                List<TB_M_APP_SETTINGS> appsettings = new List<TB_M_APP_SETTINGS>();
                string query = " WHere PK_ID_DIVISION=" + ip.divisionPKId;
                rc = dbc.Select(ref errorMessage, query, ref appsettings);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                op.SCHEDULE_CODE = appsettings.Count > 0 ? appsettings[0]?.SCHEDULE_CODE != null ? appsettings[0]?.SCHEDULE_CODE : "" : "";
            }

            string SqlQuery = "";
            string strQuery = "";
            if (!ip.isFromSchedule)
            {
                //whereCondition += " and SM.IS_ACTIVE = 1";
                whereCondition += " AND SM.START_SCHEDULE_PK_ID <= C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID > C.PK_ID)";
            }
            else
            {
                if (ip.ModifiedBy != "ALL")
                {
                    whereCondition += " AND (SM.CREATED_BY='" + ip.ModifiedBy + "' OR SM.UPDATE_BY='" + ip.ModifiedBy + "')";
                }
                if (ip.ModifyDes == "Delete")
                {
                    whereCondition +=  " AND SM.END_SCHEDULE_PK_ID=C.PK_ID";
                }
                else if (ip.ModifyDes != "ALL")
                {
                    whereCondition += " AND (SM.END_SCHEDULE_PK_ID IS NULL OR SM.END_SCHEDULE_PK_ID<>C.PK_ID)  AND SM.MODIFIED_DESCRIPTION LIKE '%" + ip.ModifyDes + "%'";
                }

                if (ip.ACTIVE_STATUS != "ALL")
                {
                    if (ip.ACTIVE_STATUS == "1")
                    {
                        whereCondition += " AND SM.START_SCHEDULE_PK_ID <= C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID > C.PK_ID)";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes == "ALL")
                    {
                        whereCondition += " AND SM.IS_ACTIVE=0 AND SM.END_SCHEDULE_PK_ID=C.PK_ID";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes != "ALL" && ip.ModifyDes != "Delete")
                    {
                        return rc;
                    }
                }
                else if (ip.ACTIVE_STATUS == "ALL" && !ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += !ip.IsSameSchedule ? " AND SM.START_SCHEDULE_PK_ID <=C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID >C.PK_ID)" : " AND SM.START_SCHEDULE_PK_ID <=C.PK_ID AND (SM.END_SCHEDULE_PK_ID is null OR SM.END_SCHEDULE_PK_ID >=C.PK_ID)";
                }
                if (ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += " AND (SM.START_SCHEDULE_PK_ID =C.PK_ID  OR  SM.END_SCHEDULE_PK_ID=C.PK_ID )";
                }
            }

            tempQuery = whereCondition;
            //whereCondition += " ORDER BY PK_ID DESC ";

            //whereCondition += " order by PK_ID ASC offset " + ip.pageSize * (ip.pageIndex - 1) + " Rows fetch next " + ip.pageSize + " rows only";
            if (ip.IsModified || (ip.isFromSchedule && ip.IsSameSchedule))
            {
                SqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @")
                        )
			            SELECT SM.* FROM TB_M_SPEC_CHECKLIST_MAPPING SM 
			            JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
			            " + whereCondition + @" AND C.PK_ID=" + ip.PK_ID_SCHEDULE + @"  ORDER BY PK_ID DESC
                        ";
                strQuery = $@" 
                            WITH CTE AS (
                            SELECT *,
                            ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                            FROM TB_M_SCHEDULE SCH
                            WHERE PK_ID=" + ip.PK_ID_SCHEDULE + @"
                            )
                            select COUNT(*) as tmpRow FROM (select SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                            SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID from TB_M_SPEC_CHECKLIST_MAPPING SM 
                            JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
                            " + tempQuery + @"
                            GROUP BY SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                            SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID) AS GroupedData";

            }
            else
            {
                if (ip.isFromSchedule && ip.IsSameSchedule)
                {
                    if (ip.processPKId == "ALL")
                    {
                        decimal scheduleId = ip.PK_ID_SCHEDULE;
                        decimal PK_ID_PROCESS = scheduledata.Where(x => x.PK_ID == scheduleId).Select(x => x.PK_ID_PROCESS).FirstOrDefault();
                        strQuery = SqlQuery = @"                        
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @") AND ((PK_ID_PROCESS=" + PK_ID_PROCESS + @") OR (PK_ID_PROCESS <> " + PK_ID_PROCESS + @" AND MOBILE_SYNCH_DATETIME IS NOT NULL))
                        )
                        ";
                    }
                    else
                    {
                        strQuery = SqlQuery = @"                        
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @") AND MOBILE_SYNCH_DATETIME IS NOT NULL
                        )
                        ";
                    }
                    SqlQuery += @"
			            SELECT SM.* FROM TB_M_SPEC_CHECKLIST_MAPPING SM 
			            JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
			            " + whereCondition + @" AND C.ROW_NUM=1  ORDER BY SM.PK_ID DESC
                            ";
                    strQuery += $@" 
                                select COUNT(*) as tmpRow FROM (select SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                                SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID from TB_M_SPEC_CHECKLIST_MAPPING SM 
                                JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
                                " + tempQuery + @" AND C.ROW_NUM=1 
                                GROUP BY SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                                SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID) AS GroupedData";
                }
                else
                {
                    SqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND (SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND (PK_ID_VEHICLE IS NOT NULL OR PK_ID_SUBASSY IS NOT NULL)) AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @")
                        )
			            SELECT SM.* FROM TB_M_SPEC_CHECKLIST_MAPPING SM 
			            JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
			            " + whereCondition + @" AND C.ROW_NUM=1  ORDER BY SM.PK_ID DESC
                            ";
                    strQuery = $@" 
                               WITH CTE AS (
                                SELECT *,
                                ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                                FROM TB_M_SCHEDULE SCH
                                WHERE SCH.IS_ACTIVE = 1 AND (SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND (PK_ID_VEHICLE IS NOT NULL OR PK_ID_SUBASSY IS NOT NULL)) AND PK_ID_MODEL = " + ip.modelPKId + @" AND PK_ID_PROCESS IN (" + ProcessPkIds + @")
                                )
                                select COUNT(*) as tmpRow FROM (select SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                                SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID from TB_M_SPEC_CHECKLIST_MAPPING SM 
                                JOIN CTE C ON C.PK_ID_PROCESS = SM.PK_ID_PROCESS AND C.PK_ID_MODEL=SM.PK_ID_MODEL
                                " + tempQuery + @" AND C.ROW_NUM=1 
                                GROUP BY SM.PK_ID_PROCESS,SM.PK_ID_MODEL,SM.PK_ID_SUFFIX,SM.PK_ID_KATASHIKI,SM.PK_ID_COLOR,SM.PK_ID_MANUAL,
                                SM.PK_ID_SPEC_CHECK_ITEM,SM.PK_ID_STANDARD_SPEC,SM.SPEC_CHECK_ITEM_SEQUENCE,SM.START_SCHEDULE_PK_ID,SM.END_SCHEDULE_PK_ID) AS GroupedData";
                }
            }

            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref OscheduleData1);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            var rows = OscheduleData1.Rows;
            int totalRows = rows.Count;

            tmpCheckItem = new List<TB_M_SPEC_CHECKLIST_MAPPING>(totalRows);

            for (int i = 0; i < totalRows; i++)
            {
                var row = rows[i];

                var item = new TB_M_SPEC_CHECKLIST_MAPPING
                {
                    PK_ID = row.Field<decimal>("PK_ID"),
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
                    MODIFIED_DESCRIPTION = row.Field<string>("MODIFIED_DESCRIPTION"),
                };

                tmpCheckItem.Add(item);
            }
            op.specCheckItemMapMaster = tmpCheckItem;

            if (op.specCheckItemMapMaster.Count > 0)
            {
                filteredSpecItemMapMaster = op.specCheckItemMapMaster.GroupBy(x => new
                {
                    x.PK_ID_PROCESS,
                    x.PK_ID_MODEL,
                    x.PK_ID_SUFFIX,
                    x.PK_ID_KATASHIKI,
                    x.PK_ID_COLOR,
                    x.PK_ID_MANUAL,
                    x.PK_ID_STANDARD_SPEC,
                    x.PK_ID_SPEC_CHECK_ITEM,
                    x.SPEC_CHECK_ITEM_SEQUENCE,
                    x.START_SCHEDULE_PK_ID,
                    x.END_SCHEDULE_PK_ID
                }).Select(c => new TB_M_SPEC_CHECKLIST_MAPPING()
                {
                    PK_ID = c.FirstOrDefault().PK_ID,
                    PK_ID_PROCESS = c.Key.PK_ID_PROCESS,
                    PK_ID_MODEL = c.Key.PK_ID_MODEL,
                    PK_ID_KATASHIKI = c.Key.PK_ID_KATASHIKI,
                    PK_ID_SUFFIX = c.Key.PK_ID_SUFFIX,
                    PK_ID_COLOR = c.Key.PK_ID_COLOR,
                    PK_ID_MANUAL = c.Key.PK_ID_MANUAL,
                    PK_ID_STANDARD_SPEC = c.Key.PK_ID_STANDARD_SPEC,
                    PK_ID_SPEC_CHECK_ITEM = c.Key.PK_ID_SPEC_CHECK_ITEM,
                    SPEC_CHECK_ITEM_SEQUENCE = c.Key.SPEC_CHECK_ITEM_SEQUENCE,
                    IS_ACTIVE = c.FirstOrDefault().IS_ACTIVE,
                    CREATED_BY = c.FirstOrDefault().CREATED_BY,
                    CREATED_DATE = c.FirstOrDefault().CREATED_DATE,
                    UPDATE_BY = c.FirstOrDefault().UPDATE_BY,
                    UPDATE_DATE = c.FirstOrDefault().UPDATE_DATE,
                    START_SCHEDULE_PK_ID = c.Key.START_SCHEDULE_PK_ID,
                    END_SCHEDULE_PK_ID = c.Key.END_SCHEDULE_PK_ID,
                    MODIFIED_DESCRIPTION = c.FirstOrDefault().MODIFIED_DESCRIPTION,
                }).ToList();
            }
            int skipCount = ip.pageSize * (ip.pageIndex - 1);
            List<TB_M_SPEC_CHECKLIST_MAPPING> paginatedCheckItemMapMaster = filteredSpecItemMapMaster
                .OrderBy(x => x.PK_ID)
                .Skip(skipCount)
                .Take(ip.pageSize)
                .ToList();
            op.specCheckItemMapMaster = paginatedCheckItemMapMaster;

            DataTable oData = new DataTable();
            rc = dbc.ExecuteSql(ref errorMessage, strQuery, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }

            op.RowCount = Convert.ToInt32(oData.Rows[0]["tmpRow"]);
            return rc;
        }
    }
}
