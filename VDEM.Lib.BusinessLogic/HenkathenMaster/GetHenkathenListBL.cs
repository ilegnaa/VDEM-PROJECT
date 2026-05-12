using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkathenMaster;
using static VDEM.Lib.Interface.HenkathenMaster.GetHenkatenListOP;

namespace VDEM.Lib.BusinessLogic.HenkathenMaster
{
    public class GetHenkathenListBL:BusinessLogicBC
    {
        public GetHenkathenListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkathenList(ref GetHenkatenListIP ip, ref GetHenkatenListOP op)
        {
            string fromDate = string.Empty;
            string toDate = string.Empty;
            string processgroup = string.Empty;
            List<HenkatenDetailsList> henkatendetails = new List<HenkatenDetailsList>();

            if (ip.fromDate != "" && ip.toDate != "")
            {
                fromDate = DateTime.ParseExact(ip.fromDate +" "+ ip.StartTime,
                               "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)
                               .ToString("yyyy-MM-dd HH:mm:ss");
                toDate = DateTime.ParseExact(ip.toDate + " "+ip.EndTime,
                             "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture).AddDays(1)
                             .ToString("yyyy-MM-dd HH:mm:ss");
            }

            whereCondition = "WHERE PK_ID > 0 AND IS_HENKATEN_DECLARED=1 ";
            if (ip.shift != "ALL")
            {
                whereCondition += " and PK_ID_SHIFT = '" + ip.shift + "' ";
            }
            if (ip.plantid != 0)
            {
                whereCondition += " and PK_ID_PLANT ='" + ip.plantid + "' ";
            }
            if (ip.divisionid != 0)
            {
                whereCondition += " and PK_ID_DIVISION ='" + ip.divisionid + "' ";
            }
            if (ip.LineName != "ALL")
            {
                whereCondition += " and PK_ID_LINE ='" + ip.LineName + "' ";
            }
            if (ip.henkatencategory != "ALL")
            {
                whereCondition += " and PK_ID_HENKATEN_CATEGORY='" + ip.henkatencategory + "'";
            }
            if (ip.henkatenAction != "ALL")
            {
                whereCondition += " and HENKATEN_ACTION='" + ip.henkatenAction + "'";
            }
           
            if (ip.Status != "ALL")
            {
                whereCondition += " and IS_HENKATEN_COMPLETED='" + ip.Status + "'";
            }
            if (ip.HenkathenregNo != "")
            {
                whereCondition += " and HENKATEN_REG_NO='" + ip.HenkathenregNo + "'";
            }

            if (ip.fromDate != "" && ip.toDate != "")
            {
                whereCondition += " AND Created_Date >= '" + fromDate + "' and Created_Date <= '" + toDate + "' ORDER BY Created_Date DESC";
            }
            else
            {
                whereCondition += " ORDER BY Created_Date DESC";
            }

            List<TB_R_HENKATEN_DETAILS> tmphenkaten = new List<TB_R_HENKATEN_DETAILS>();
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmphenkaten);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (ip.Process[0] != "ALL")
            {
                List<string> tmpprocess = ip.Process;
                tmphenkaten = tmphenkaten.Where(x => tmpprocess.Contains(x.PK_ID_PROCESS.ToString())).ToList();
            }
            if (tmphenkaten.Count == 0)
            {
                op.returnMessage = "No Data Found";
                op.returnValue = 2;
                return rc;
            }

            List<TB_M_DEFECT_RESP_MASTER> dfectrespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = "WHERE PK_ID>0 and IS_ACTIVE=1 and PK_ID_PLANT="+ip.plantid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref dfectrespMaster);
            if(rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition  = "WHERE PK_ID>0 and IS_ACTIVE=1 and PK_ID_DIVISION='"+ip.divisionid+"'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            List<TB_M_PROCESS_MASTER> tmpprocessMaster = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID>0 and IS_ACTIVE=1 and PK_ID_DIVISION='" + ip.divisionid + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpprocessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_HENKATHEN_CATEGORY> tmpHenkcategory = new List<TB_M_HENKATHEN_CATEGORY>();
            whereCondition = " Where PK_ID>0 AND IS_ACTIVE=1 AND PK_ID_PLANT='" + ip.plantid + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkcategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_HENKATHEN_CONDITION> tmpHenkcondition = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = " Where PK_ID>0 AND IS_ACTIVE=1 AND PK_ID_PLANT='" + ip.plantid + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkcondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_SHIFT_MASTER> shiftDetails = new List<TB_M_SHIFT_MASTER>();
            whereCondition = "Where PK_ID>0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref shiftDetails);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            Dictionary<decimal, string> shiftNameLookup = shiftDetails.Where(shift => shift.PK_ID > 0 && shift.IS_ACTIVE == true).ToDictionary(shift => shift.PK_ID, shift => shift.SHIFT_NAME);

            List<string> henkatenno = tmphenkaten.Select(x => x.PK_ID.ToString()).ToList();
            List<TB_R_HENKATEN_ACTION> tmpHenkAction = new List<TB_R_HENKATEN_ACTION>();
            whereCondition = henkatenno.Count >= 1 ? "Where PK_ID>0 AND IS_CLOSED=1 AND PK_ID_HENKATEN in (" + string.Join(",", henkatenno) + ")" : " Where PK_ID>0 AND IS_CLOSED=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkAction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            Dictionary<decimal?, string> henkatenEndshift = new Dictionary<decimal?, string>();

            if (tmpHenkAction.Count > 0)
            {
                foreach(var henkaten in  tmpHenkAction)
                {
                    if (!henkatenEndshift.ContainsKey(henkaten.PK_ID_HENKATEN))
                    {
                        if (shiftNameLookup.ContainsKey(henkaten.PK_ID_SHIFT))
                        {
                            henkatenEndshift[henkaten.PK_ID_HENKATEN] = shiftNameLookup[henkaten.PK_ID_SHIFT];
                        }
                    }

                }

            }

            List<TB_R_HENKATEN_VEHICLE_MAP> tmpHktVehMap= new List<TB_R_HENKATEN_VEHICLE_MAP>();
            whereCondition = "Where PK_ID>0 and PK_ID_HENKATEN in ("+ string.Join(",", henkatenno) + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHktVehMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            DataSet oData = new DataSet();
            List<string> QueryLists = new List<string>();
            var vehicleMap = tmphenkaten.Select(x => new
            { x.PK_ID, Vehicles = new[] { x.START_PK_ID_VEHICLE, x.END_PK_ID_VEHICLE }.Where(v => v != 0).ToList() })
                            .Where(x => x.Vehicles.Any()).ToDictionary(x => x.PK_ID, x => x.Vehicles);
            var SubAssyMap = tmphenkaten.Select(x => new
            { x.PK_ID, SubAssys = new[] { x.START_PK_ID_SUB_ASSY, x.END_PK_ID_SUB_ASSY }.Where(v => v != 0).ToList() })
                            .Where(x => x.SubAssys.Any()).ToDictionary(x => x.PK_ID, x => x.SubAssys);

            //string Sqlvehiclequery = @"
            //                            CREATE TABLE #TMP_HENKATEN (
            //                                PK_ID_HENKATEN INT,
            //                                PK_ID_VEHICLE NUMERIC(18, 0)
            //                            );
            //                           INSERT INTO #TMP_HENKATEN (PK_ID_HENKATEN, PK_ID_VEHICLE)
            //                            VALUES
            //                          " + string.Join(",\n", vehicleMap.SelectMany(veh =>
            //                                veh.Value.Select(vehicleId =>
            //                                    $"({veh.Key}, {vehicleId})"
            //                                )
            //                            )) + @";

            //                            SELECT HMAP.PK_ID_HENKATEN, RV.PK_ID,RV.VIN,RV.KAKU_STATUS from VW_R_VEHICLE RV
            //                            LEFT JOIN TB_R_HENKATEN_VEHICLE_MAP HMAP ON HMAP.PK_ID_VEHICLE = RV.PK_ID 
            //                            WHERE PK_ID_VEHICLE IS NOT NULL  AND HMAP.PK_ID_HENKATEN IN (" + string.Join(",", henkatenno) + @")
            //                            UNION 
            //                            SELECT PK_ID_HENKATEN,RV.PK_ID,RV.VIN,RV.KAKU_STATUS FROM #TMP_HENKATEN TMPH
            //                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = TMPH.PK_ID_VEHICLE
            //                             DROP TABLE #TMP_HENKATEN  ";
            string Sqlvehiclequery = @" CREATE TABLE #TMP_HENKATEN ( PK_ID_HENKATEN INT, PK_ID_VEHICLE NUMERIC(18, 0));";

            if (vehicleMap.Any())
            {
                Sqlvehiclequery += @"
                                    INSERT INTO #TMP_HENKATEN (PK_ID_HENKATEN, PK_ID_VEHICLE)
                                    VALUES" + string.Join(",\n", vehicleMap.SelectMany(veh => veh.Value.Select(vehicleId => $"({veh.Key}, {vehicleId})"))) + ";";
            }
            Sqlvehiclequery += @"
                                 SELECT HMAP.PK_ID_HENKATEN, RV.PK_ID, RV.VIN, RV.KAKU_STATUS FROM VW_R_VEHICLE RV
                                 LEFT JOIN TB_R_HENKATEN_VEHICLE_MAP HMAP ON HMAP.PK_ID_VEHICLE = RV.PK_ID 
                                 WHERE PK_ID_VEHICLE IS NOT NULL AND HMAP.PK_ID_HENKATEN IN (" + string.Join(",", henkatenno) + @")";
            if (vehicleMap.Any())
            {
                Sqlvehiclequery += @"
                                    UNION
                                    SELECT PK_ID_HENKATEN, RV.PK_ID, RV.VIN, RV.KAKU_STATUS FROM #TMP_HENKATEN TMPH
                                    JOIN VW_R_VEHICLE RV ON RV.PK_ID = TMPH.PK_ID_VEHICLE";
            }
            Sqlvehiclequery += @"
                                DROP TABLE #TMP_HENKATEN;";

            //string subassemblyquery = @"
            //                             CREATE TABLE #TMP_HENKATEN (
            //                                PK_ID_HENKATEN INT,
            //                                PK_ID_SUB_ASSY NUMERIC(18, 0)
            //                            );
            //                           INSERT INTO #TMP_HENKATEN (PK_ID_HENKATEN, PK_ID_SUB_ASSY)
            //                            VALUES
            //                          " + string.Join(",\n", SubAssyMap.SelectMany(veh =>
            //                                veh.Value.Select(vehicleId =>
            //                                    $"({veh.Key}, {vehicleId})"
            //                                )
            //                            )) + @";
            //                            SELECT HMAP.PK_ID_HENKATEN,RSUB.PK_ID,RSUB.SUB_ASSEMBLY_PART_NUMBER,RV.PK_ID as PK_ID_VEHCILE,RV.VIN,RV.KAKU_STATUS FROM VW_R_SUBASSEMBLY RSUB
            //                            LEFT JOIN TB_R_HENKATEN_VEHICLE_MAP HMAP ON HMAP.PK_ID_SUBASSY = RSUB.PK_ID
            //                            LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = RSUB.PK_ID_VEHICLE
            //                            WHERE PK_ID_SUBASSY IS NOT NULL AND HMAP.PK_ID_HENKATEN IN (" + string.Join(",", henkatenno) + @") 
            //                            UNION 
            //                            SELECT TMPH.PK_ID_HENKATEN,RSUB.PK_ID,RSUB.SUB_ASSEMBLY_PART_NUMBER,RV.PK_ID as PK_ID_VEHCILE,RV.VIN,RV.KAKU_STATUS FROM #TMP_HENKATEN TMPH
            //                            JOIN VW_R_SUBASSEMBLY RSUB ON RSUB.PK_ID = TMPH.PK_ID_SUB_ASSY
            //                            JOIN VW_R_VEHICLE RV ON RV.PK_ID = RSUB.PK_ID_VEHICLE
            //                            DROP TABLE #TMP_HENKATEN  "
            //                            ;
            string subassemblyquery = @"CREATE TABLE #TMP_HENKATEN (PK_ID_HENKATEN INT,PK_ID_SUB_ASSY NUMERIC(18, 0));";
            if (SubAssyMap.Any())
            {
                subassemblyquery += @"
                                    INSERT INTO #TMP_HENKATEN (PK_ID_HENKATEN, PK_ID_SUB_ASSY)
                                    VALUES" + string.Join(",\n", SubAssyMap.SelectMany(veh => veh.Value.Select(subId => $"({veh.Key}, {subId})"))) + ";";
            }
            subassemblyquery += @"
                                SELECT HMAP.PK_ID_HENKATEN, RSUB.PK_ID, RSUB.SUB_ASSEMBLY_PART_NUMBER, RV.PK_ID as PK_ID_VEHCILE, RV.VIN, RV.KAKU_STATUS FROM VW_R_SUBASSEMBLY RSUB
                                LEFT JOIN TB_R_HENKATEN_VEHICLE_MAP HMAP ON HMAP.PK_ID_SUBASSY = RSUB.PK_ID
                                LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = RSUB.PK_ID_VEHICLE
                                WHERE PK_ID_SUBASSY IS NOT NULL AND HMAP.PK_ID_HENKATEN IN (" + string.Join(",", henkatenno) + @")";
            if (SubAssyMap.Any())
            {
                subassemblyquery += @"
                                    UNION
                                    SELECT TMPH.PK_ID_HENKATEN, RSUB.PK_ID, RSUB.SUB_ASSEMBLY_PART_NUMBER, RV.PK_ID as PK_ID_VEHCILE, RV.VIN, RV.KAKU_STATUS 
                                    FROM #TMP_HENKATEN TMPH
                                    JOIN VW_R_SUBASSEMBLY RSUB ON RSUB.PK_ID = TMPH.PK_ID_SUB_ASSY
                                   LEFT JOIN VW_R_VEHICLE RV ON RV.PK_ID = RSUB.PK_ID_VEHICLE";
            }
            subassemblyquery += @" 
                                DROP TABLE #TMP_HENKATEN;";

            QueryLists.Add(Sqlvehiclequery);
            QueryLists.Add(subassemblyquery);
            rc = dbc.ExecuteSql(ref errorMessage, QueryLists, ref oData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnValue = rc;
                op.returnMessage = errorMessage;
                return rc;
            }
            DataTable Vwrvehicle = new DataTable();
            DataTable subassembly = new DataTable();

            Dictionary<decimal?, HenkatenVehicleInfo> henkatenToVehicleVins = new Dictionary<decimal?, HenkatenVehicleInfo>();
            Vwrvehicle = oData.Tables[0];
            foreach (DataRow row in Vwrvehicle.Rows)
            {
                decimal? pkHenkaten = row["PK_ID_HENKATEN"] as decimal?;
                string vin = row["VIN"].ToString();
                bool isKaku = row["KAKU_STATUS"] != DBNull.Value && Convert.ToBoolean(row["KAKU_STATUS"]);
                
                if (!henkatenToVehicleVins.ContainsKey(pkHenkaten))
                {
                    henkatenToVehicleVins[pkHenkaten] = new HenkatenVehicleInfo();
                }
                if (vin != "" && !henkatenToVehicleVins[pkHenkaten].VehicleVins.Contains(vin))
                {
                    henkatenToVehicleVins[pkHenkaten].VehicleVins.Add(vin);
                    henkatenToVehicleVins[pkHenkaten].TotalRegisteredVehicles++;
                }
                if (isKaku)
                {
                    henkatenToVehicleVins[pkHenkaten].KakuVehicles++;
                }
            }
            subassembly = oData.Tables[1];
            foreach (DataRow row in subassembly.Rows)
            {
                decimal? pkHenkaten = row["PK_ID_HENKATEN"] as decimal?;
                string subAssemblyPart = row["SUB_ASSEMBLY_PART_NUMBER"].ToString();
                string vin = row["VIN"].ToString();
                bool isKaku = row["KAKU_STATUS"] != DBNull.Value && Convert.ToBoolean(row["KAKU_STATUS"]);

                if (!henkatenToVehicleVins.ContainsKey(pkHenkaten))
                {
                    henkatenToVehicleVins[pkHenkaten] = new HenkatenVehicleInfo();
                }
                if (vin != "" && !henkatenToVehicleVins[pkHenkaten].VehicleVins.Contains(vin))
                {
                    henkatenToVehicleVins[pkHenkaten].VehicleVins.Add(vin);
                    henkatenToVehicleVins[pkHenkaten].TotalRegisteredVehicles++;
                }

                if (isKaku)
                {
                    henkatenToVehicleVins[pkHenkaten].KakuVehicles++;
                }
            }
            string vinno,vinno1 = "";
            string subAssemblyPartNumber, subAssemblyPartNumber1 = "";
            var vehicleDict = Vwrvehicle.AsEnumerable()
                .Select(row => new
                {
                    PK_ID = row.Field<decimal?>("PK_ID"),
                    VIN = row.Field<string>("VIN")
                })
                .Distinct() 
                .ToDictionary(row => row.PK_ID, row => row.VIN);
            var subassemblyDict = subassembly.AsEnumerable()
                .Select(row => new
                {
                    PK_ID = row.Field<decimal?>("PK_ID"),
                    SUB_ASSEMBLY_PART_NUMBER = row.Field<string>("SUB_ASSEMBLY_PART_NUMBER")
                })
                .Distinct() 
                .ToDictionary(row => row.PK_ID, row => row.SUB_ASSEMBLY_PART_NUMBER); 
            foreach ( var item in tmphenkaten)
            {
                 vinno = vehicleDict.TryGetValue(item.START_PK_ID_VEHICLE, out var VIN) ? VIN : "";
                 subAssemblyPartNumber = subassemblyDict.TryGetValue(item.START_PK_ID_SUB_ASSY, out var SUBASSYPART) ? SUBASSYPART : "";

                 vinno1 = vehicleDict.TryGetValue(item.END_PK_ID_VEHICLE, out var VIN1) ? VIN1 : "";
                 subAssemblyPartNumber1 = subassemblyDict.TryGetValue(item.END_PK_ID_SUB_ASSY, out var SUBASSYPART1) ? SUBASSYPART1 : "";

                HenkatenDetailsList henkaten = new HenkatenDetailsList();
                henkaten.PK_ID = item.PK_ID;
                henkaten.Henkaten_RegNo = item.HENKATEN_REG_NO;
                henkaten.HenkatenStatus = item.IS_HENKATEN_COMPLETED;
                henkaten.HenkatenDesc = item.HENKATHEN_NAME;
                henkaten.RegShopLineProcess = dfectrespMaster.SingleOrDefault(x => x.DEFECT_RESP_SHOP_CD == item.HENKATEN_REG_NO.Split("-")[1]).DEFECT_RESP_SHOP_NAME + "-" +
                                                tmpLine.SingleOrDefault(x=> x.PK_ID == item.PK_ID_LINE).LINE_NAME +"-"+ tmpprocessMaster.SingleOrDefault(x=>x.PK_ID == item.PK_ID_PROCESS).PROCESS_NAME;
                henkaten.HenkatenCategory = tmpHenkcategory.SingleOrDefault(x => x.PK_ID == item.PK_ID_HENKATEN_CATEGORY).HENKATHEN_CATEGORY_NAME;
                henkaten.HenkatenCondition = tmpHenkcondition.SingleOrDefault(x => x.PK_ID == item.PK_ID_HENKATEN_CONDITION).HENKATHEN_CONDITION_NAME;
                henkaten.HenkatenAction = item.HENKATEN_ACTION;
                henkaten.RiskStatus = item.HENKATEN_ACTION == "FULLY MANAGED" || item.HENKATEN_ACTION =="PENDING PROCESS" ? "No Risk" : "Risk";
                henkaten.StartVIN_SUBNO = string.IsNullOrEmpty(subAssemblyPartNumber) ? vinno: subAssemblyPartNumber ;
                henkaten.StartRegdate = item.Created_Date;
                henkaten.StartRegby = item.Created_By;
                henkaten.StartRegshift = shiftDetails.SingleOrDefault(x => x.PK_ID == item.PK_ID_SHIFT).SHIFT_NAME;
                henkaten.EndVIN_SUBNO = string.IsNullOrEmpty(subAssemblyPartNumber1) ? vinno1: subAssemblyPartNumber1 ;
                henkaten.EndtRegdate = item.UpdateDate==null?null:item.UpdateDate;
                henkaten.EndRegby = item.Update_BY;
                henkaten.EndRegshift = henkatenEndshift.ContainsKey(item.PK_ID) ? henkatenEndshift[item.PK_ID] : "";
                henkaten.TotalVehicles = henkatenToVehicleVins.ContainsKey(item.PK_ID) ? henkatenToVehicleVins[item.PK_ID].TotalRegisteredVehicles : 0;
                henkaten.kakuvehicles = henkatenToVehicleVins.ContainsKey(item.PK_ID) ? henkatenToVehicleVins[item.PK_ID].KakuVehicles : 0;
                henkaten.IsSubassy = !string.IsNullOrEmpty(subAssemblyPartNumber1) || !string.IsNullOrEmpty(subAssemblyPartNumber) ? true : false;
                op.henkatenListDetails.Add(henkaten);
            }
            return rc;
        }
    }
}
