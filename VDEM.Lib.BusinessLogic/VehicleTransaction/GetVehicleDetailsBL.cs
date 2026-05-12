using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleTransaction;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class GetVehicleDetailsBL : BusinessLogicBC
    {
        public GetVehicleDetailsBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific vehicle.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing vehicle data</returns>
        public int GetVehicleDetails(ref GetVehicleDetailsIP ip, ref GetVehicleDetailsOP op)
        {
            if (!ip.IsSubLine && ip.vehicles.Count==0 && ip.VehicleId.Count ==0)
            {
                VW_R_VEHICLE tmpVehicle = new VW_R_VEHICLE();
                whereCondition = " Where VIN = '" + ip.vinNo + "'";

                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                op.vehicleDetails = tmpVehicle;
            }
            else if(ip.IsSubLine)
            {
                List<VW_R_SUBASSEMBLY> tmpsubassy = new List<VW_R_SUBASSEMBLY>();
                string partnumbers = "";
                if (ip.vehicles.Count!=0)
                {
                    partnumbers = string.Join("','",ip.vehicles.ToArray());
                    whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER in ('" + partnumbers + "') OR SUB_ASSY_QR_CODE IN ('"+partnumbers+"')";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                if (ip.VehicleId.Count != 0)
                {
                    partnumbers = string.Join(",", ip.VehicleId.ToArray());
                    whereCondition = "Where PK_ID in (" + partnumbers + ")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                }
                if(tmpsubassy.Count > 0) 
                {
                    List<VW_R_VEHICLE> tmprvehicle = new List<VW_R_VEHICLE>();
                    string marriageVehicles = string.Join(",", tmpsubassy.Select(x=>x.PK_ID_VEHICLE).ToArray());
                    whereCondition = marriageVehicles!=""?"Where PK_ID in (" + marriageVehicles + ")":"";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmprvehicle);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    op.VehicleDetailsList = tmprvehicle;
                }   
                op.SubassyDetails = tmpsubassy;
            }
            else
            {
                List<VW_R_VEHICLE> tmprvehicle = new List<VW_R_VEHICLE>();
                string Vehicles = "";
                if (ip.vehicles.Count != 0)
                {
                    Vehicles = string.Join("','", ip.vehicles.ToArray());
                    whereCondition = "Where VIN in ('"+ Vehicles + "') ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmprvehicle);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                }
                if (ip.VehicleId.Count != 0)
                {
                    Vehicles = string.Join(",", ip.VehicleId.ToArray());
                    whereCondition = "Where PK_ID in (" + Vehicles + ")";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmprvehicle);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                }
                op.VehicleDetailsList = tmprvehicle;
            }
            if(op.VehicleDetailsList.Count!=0 || op.SubassyDetails.Count != 0)
            {
                var katashikiList = op.VehicleDetailsList
                                    .Where(x => !string.IsNullOrWhiteSpace(x.MODEL_CD))
                                    .Select(x => x.MODEL_CD.Replace("-", ""))
                                    .Concat(op.SubassyDetails
                                        .Where(x => !string.IsNullOrWhiteSpace(x.KATASHIKI_CD))
                                        .Select(x => x.KATASHIKI_CD.Replace("-", "")))
                                    .Distinct()
                                    .ToList();
                var suffixList = op.VehicleDetailsList
                                .Select(x => x.SUFFIX_CD)
                                .Concat(op.SubassyDetails.Select(x => x.SUFFIX_CD))
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .Distinct()
                                .ToList();

                string suffixes = string.Join(",", op.VehicleDetailsList.Select(x => x.SUFFIX_CD).Concat(op.SubassyDetails.Select(x => x.SUFFIX_CD)).Distinct());

                List<TB_M_SUFFIX_MASTER> suffixMaster = new List<TB_M_SUFFIX_MASTER>();
                List<TB_M_MODEL_MASTER> modelMaster = new List<TB_M_MODEL_MASTER>();
                List<TB_M_BRAND_NAME> brandMaster = new List<TB_M_BRAND_NAME>();
                List<TB_M_KATASHIKI_MASTER> katMaster = new List<TB_M_KATASHIKI_MASTER>();

                string Condition = "WHERE PK_ID > 0 AND IS_ACTIVE = 1";
                rc = dbc.Select(ref errorMessage, Condition, ref modelMaster);
                 rc = dbc.Select(ref errorMessage, Condition, ref brandMaster);

                if (katashikiList.Any())
                {
                    string katvalues = string.Join(",", katashikiList.Select(x => $"'{x}'"));
                    rc = dbc.Select(ref errorMessage, $"{Condition} AND KATASHIKI_CD IN ({katvalues})", ref katMaster);
                }

                if (suffixList.Any())
                {
                    string suffixvalues = string.Join(",", suffixList.Select(x => $"'{x}'"));
                    string con = $"{Condition} AND VEHICLE_SUFFIX_CODE IN ({suffixvalues})";

                    if (katMaster.Any())
                    {
                        string katIds = string.Join(",", katMaster.Select(k => k.PK_ID));
                        con += $" AND PK_ID_KATASHIKI IN ({katIds})";
                    }

                    rc = dbc.Select(ref errorMessage, con, ref suffixMaster);
                }

                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                var modelDict = modelMaster.ToDictionary(m => m.PK_ID, m => m.MODEL_NAME);
                var brandDict = brandMaster.ToDictionary(b => b.PK_ID, b => b.BRAND_NAME);
                var katDict = katMaster.ToDictionary(k => k.KATASHIKI_CD, k => k);
                var suffixDict = suffixMaster.GroupBy(s => (s.PK_ID_MODEL, s.PK_ID_KATASHIKI, s.VEHICLE_SUFFIX_CODE))
                    .ToDictionary(g => g.Key, g => g.First());

                var requiredList = op.VehicleDetailsList
                    .Select(v => new { v.VIN, MODEL_CD = v.MODEL_CD, v.SUFFIX_CD })
                    .Concat(
                        op.SubassyDetails.Select(s => new { VIN = s.SUB_ASSEMBLY_PART_NUMBER, MODEL_CD = s.KATASHIKI_CD, s.SUFFIX_CD })
                    )
                    .Distinct()
                    .ToList();

                var ModelbrnadValues = requiredList.Select(item =>
                {
                    var katCode = item.MODEL_CD?.Replace("-", "");
                    string modelName = "", brandName = "";

                    if (!string.IsNullOrWhiteSpace(katCode) && katDict.TryGetValue(katCode, out var kat))
                    {
                        modelDict.TryGetValue(kat.PK_ID_MODEL, out modelName);

                        var Key = (kat.PK_ID_MODEL, kat.PK_ID, item.SUFFIX_CD);
                        brandName = (suffixDict.TryGetValue(Key, out var sfx) && brandDict.TryGetValue(sfx.PK_ID_BRAND_NAME, out var b))
                                    ? b
                                    : "";
                    }

                    return new VehicleSubAssyList
                    {
                        VIN = item.VIN,
                        MODEL_NAME = modelName ?? "",
                        BRAND_NAME = brandName ?? ""
                    };
                }).ToList();

                op.VehicleSubAssyList = ModelbrnadValues;
            }
            return rc;
        }
    }
}
