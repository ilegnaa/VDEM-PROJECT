using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.ScheduleMap;
using static VDEM.Lib.Interface.ScheduleMap.GetScheduleMapListOP;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class GetScheduleMapListBL : BusinessLogicBC
    {
        public GetScheduleMapListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int GetScheduleMapList(ref GetScheduleMapListIP ip, ref GetScheduleMapListOP op)
        {

            List<TB_M_SCHEDULE> tmpSch = new List<TB_M_SCHEDULE>();

            whereCondition = "where PK_ID > 0";

            if (ip.plantpkid != "ALL")
            {
                whereCondition += " AND PK_ID_PLANT = " + ip.plantpkid;
            }
            
            if (ip.divisionpkid != "ALL")
            {
                whereCondition += " AND PK_ID_DIVISION = " + ip.divisionpkid;
            }

            if (ip.processpkid != "ALL")
            {
                whereCondition += " AND PK_ID_PROCESS = " + ip.processpkid;
            }
            if (ip.modelpkid != "ALL")
            {
                whereCondition += " AND PK_ID_MODEL = " + ip.modelpkid;
            }
            if (ip.year != "ALL")
            {
                whereCondition += " AND SCHEDULE_YEAR = " + ip.year;
            }

            if (ip.month != "ALL")
            {
                whereCondition += " AND MONTH(SCHEDULE_IMPLIMENT_DATE) = " + ip.month;
            }
            if (ip.week != "ALL")
            {
                whereCondition += " AND SCHEDULE_IMPLIMENT_DATE >= DATEADD(DAY, (7 * (" + Convert.ToInt32(ip.week) + " - 1)), DATEFROMPARTS(" + Convert.ToInt32(ip.year) + ", " + Convert.ToInt32(ip.month) + ", 1)) \r\n";
                whereCondition += " AND SCHEDULE_IMPLIMENT_DATE < DATEADD(DAY, (7 * " + Convert.ToInt32(ip.week) + "), DATEFROMPARTS(" + Convert.ToInt32(ip.year) + ", " + Convert.ToInt32(ip.month) + ", 1))";
            }

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.schedulemapping = tmpSch;

            DataTable tmpSchCheck = new DataTable();
            DataTable tmpSchSpec = new DataTable();
            //for (int i = 0; i < op.schedulemapping.Count; i++)
            //{
            //    tmpSchCheck.Clear();
            //    tmpSchSpec.Clear();

            //    string whereCondition1 = " SELECT TOP 1 * FROM TB_M_CHECK_ITEM_SFX_PR_MAP WHERE START_SCHEDULE_PK_ID = " + op.schedulemapping[i].PK_ID + " OR END_SCHEDULE_PK_ID = " + op.schedulemapping[i].PK_ID +"ORDER BY PK_ID";

            //    rc = dbc.ExecuteSql(ref errorMessage, whereCondition1, ref tmpSchCheck);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: " + errorMessage);
            //        op.returnMessage = errorMessage;
            //        op.returnValue = rc;
            //        return rc;
            //    }

            //   string  whereCondition2 = " SELECT TOP 1 * FROM TB_M_SPEC_CHECKLIST_MAPPING  WHERE START_SCHEDULE_PK_ID = " + op.schedulemapping[i].PK_ID + " OR END_SCHEDULE_PK_ID = " + op.schedulemapping[i].PK_ID;


            //    rc = dbc.ExecuteSql(ref errorMessage, whereCondition2, ref tmpSchSpec);
            //    if (rc < 0)
            //    {
            //        log.Error("Error: " + errorMessage);
            //        op.returnMessage = errorMessage;
            //        op.returnValue = rc;
            //        return rc;
            //    }
            //    if (tmpSchCheck.Rows.Count > 0)
            //    {
            //        checkMappedPresent ispresent = new checkMappedPresent();
            //        ispresent.pkId = op.schedulemapping[i].PK_ID;
            //        op.isCheckMapped.Add(ispresent);
            //    }
            //    else if (tmpSchSpec.Rows.Count > 0)
            //    {
            //        checkMappedPresent ispresent = new checkMappedPresent();
            //        ispresent.pkId = op.schedulemapping[i].PK_ID;
            //        op.isSpecMapped.Add(ispresent);
            //    }


            //}

            string inputList = string.Join(",", op.schedulemapping.Select(x => x.PK_ID));
            if (!string.IsNullOrEmpty(inputList))
            {
                string sql = $@"
                DECLARE @ParsedInput TABLE (PK_ID INT PRIMARY KEY);
                INSERT INTO @ParsedInput
                SELECT TRY_CAST(value AS INT) FROM STRING_SPLIT('" + inputList + @"', ',');
                SELECT 
                    p.PK_ID,
                    CASE WHEN cm.PK_ID IS NOT NULL THEN 1 ELSE 0 END AS IsCheckMapped,
                    CASE WHEN sm.PK_ID IS NOT NULL THEN 1 ELSE 0 END AS IsSpecMapped
                FROM @ParsedInput p
                LEFT JOIN (
                    SELECT DISTINCT START_SCHEDULE_PK_ID AS PK_ID FROM TB_M_CHECK_ITEM_SFX_PR_MAP
                    UNION
                    SELECT DISTINCT END_SCHEDULE_PK_ID FROM TB_M_CHECK_ITEM_SFX_PR_MAP
                ) cm ON cm.PK_ID = p.PK_ID
                LEFT JOIN (
                    SELECT DISTINCT START_SCHEDULE_PK_ID AS PK_ID FROM TB_M_SPEC_CHECKLIST_MAPPING
                    UNION
                    SELECT DISTINCT END_SCHEDULE_PK_ID FROM TB_M_SPEC_CHECKLIST_MAPPING
                ) sm ON sm.PK_ID = p.PK_ID;";


                DataTable resultTable = new DataTable();
                rc = dbc.ExecuteSql(ref errorMessage, sql, ref resultTable);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var rows = resultTable.AsEnumerable();

                op.isCheckMapped.AddRange(
                     rows.Where(r => r.Field<int>("IsCheckMapped") == 1)
                         .Select(r => new checkMappedPresent { pkId = r.Field<int>("PK_ID") })
                );

                op.isSpecMapped.AddRange(
                     rows.Where(r => r.Field<int>("IsCheckMapped") == 0 && r.Field<int>("IsSpecMapped") == 1)
                         .Select(r => new checkMappedPresent { pkId = r.Field<int>("PK_ID") })
                );
            }
            List<TB_M_SCHEDULE> tmpSche = new List<TB_M_SCHEDULE>();

            string whereCondition3 = @"
            WHERE PK_ID_PROCESS = '" + ip.processpkid + @"'
              ";

            rc = dbc.Select(ref errorMessage, whereCondition3, ref tmpSche);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.isLastRecordByProcess = tmpSche;

            string implVin = string.Join(",", op.schedulemapping.Where(x => x.PK_ID_VEHICLE>0)
                .Select(x => x.PK_ID_VEHICLE));
            if (!string.IsNullOrEmpty(implVin))
            {
                List<VW_R_VEHICLE> tmpVehicle = new List<VW_R_VEHICLE>();
                whereCondition = " Where PK_ID > 0 AND PK_ID IN (" + implVin + ")";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.vehicleMaster = tmpVehicle;
            }

            string implSub = string.Join(",", op.schedulemapping.Where(x => x.PK_ID_SUBASSY > 0)
                                .Select(x => x.PK_ID_SUBASSY));
            if (!string.IsNullOrEmpty(implSub))
            {
                List<VW_R_SUBASSEMBLY> tmpAssembly = new List<VW_R_SUBASSEMBLY>();
                whereCondition = " Where PK_ID > 0 AND PK_ID IN (" + implSub + ")";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAssembly);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.AssemblyMaster = tmpAssembly;
            }

            return rc;
        }
    }
}
