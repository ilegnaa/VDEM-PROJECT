using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.Report;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenUpdateDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenUpdateDetails
{
    public class PutHenkathenAddVehicleBL : BusinessLogicBC
    {

        public PutHenkathenAddVehicleBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int PutHenkathenAddVehicle(ref PutHenkathenAddVehicleIP ip, ref PutHenkathenAddVehicleOP op)
        {
            string vehicleID = "";
            List<string> sParamValues = new List<string>();
            string SqlInsertQueryTemplate = string.Empty;
            TB_R0_VEHICLE tmpR0Vehicle = new TB_R0_VEHICLE();
            TB_R_HENKATEN_VEHICLE_MAP tmpEntryCount = new TB_R_HENKATEN_VEHICLE_MAP();
            Dictionary<string, (decimal PK_ID, decimal SUFFIX_ID, decimal COLOR_ID, decimal MANUAL_ID)> vehicleDetailsDict = new Dictionary<string, (decimal, decimal, decimal, decimal)>();
            Dictionary<string, (decimal PK_ID, decimal PK_ID_VEHICLE, decimal SUFFIX_ID, decimal COLOR_ID, decimal MANUAL_ID)> subAssyDetailsDict = new Dictionary<string, (decimal, decimal,decimal, decimal, decimal)>();
            try
            {
                TB_R_HENKATEN_DETAILS henkatenDetails = new TB_R_HENKATEN_DETAILS();
                whereCondition = " WHERE PK_ID = " + ip.pk_Id_Henkathen;
                rc = dbc.Select(ref errorMessage, whereCondition, ref henkatenDetails);

                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (henkatenDetails != null && henkatenDetails.IS_CLOSED == true)
                {
                    op.returnMessage = "This Henkaten item is already closed.";
                    op.returnValue = -1;
                    return -1;
                }
                else
                {

                    if (ip.Vehicles.Count != 0)
                    {
                        string whereCondition = "";
                        List<TB_R_HENKATEN_DETAILS> tmphkt = new List<TB_R_HENKATEN_DETAILS>();
                        whereCondition = "WHERE PK_ID=" + ip.pk_Id_Henkathen;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmphkt);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        List<TB_M_SUFFIX_MASTER> sfxmaster = new List<TB_M_SUFFIX_MASTER>();
                        List<TB_M_MANUAL_SFX_MAP> manualsfxmap = new List<TB_M_MANUAL_SFX_MAP>();
                        List<TB_M_MODEL_COLOR> modelcolor = new List<TB_M_MODEL_COLOR>();
                        List<TB_M_KATASHIKI_MASTER> katmaster = new List<TB_M_KATASHIKI_MASTER>();

                        whereCondition = "Where PK_ID>0 and IS_ACTIVE=1";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref sfxmaster);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref manualsfxmap);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref modelcolor);
                        rc = dbc.Select(ref errorMessage, whereCondition, ref katmaster);

                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        var katDict = katmaster.ToDictionary(x => x.PK_ID, x => x.KATASHIKI_CD);
                        var sfxMasterDict = sfxmaster.Where(sfx => katDict.ContainsKey(sfx.PK_ID_KATASHIKI)).GroupBy(x => (x.VEHICLE_SUFFIX_CODE, katDict[x.PK_ID_KATASHIKI])).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var SuffixOnlyDict = sfxmaster.GroupBy(sfx => sfx.VEHICLE_SUFFIX_CODE).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var manualSfxMapDict = manualsfxmap.GroupBy(x => (x.VEHICLE_MANUAL_CODE, x.PK_ID_SUFFIX)).ToDictionary(g => g.Key, g => g.First().PK_ID);
                        var modelColorDict = modelcolor.GroupBy(x => (x.VEHICLE_COLOR_CODE, x.PK_ID_SUFFIX)).ToDictionary(g => g.Key, g => g.First().PK_ID);

                        List<TB_R_HENKATEN_VEHICLE_MAP> tmpEntryCountnew = new List<TB_R_HENKATEN_VEHICLE_MAP>();
                        whereCondition = "WHERE PK_ID_HENKATEN = " + ip.pk_Id_Henkathen +
                                          " AND PK_ID_PROCESS = " + ip.pk_Id_Process;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCountnew);
                        if (rc < 0)
                        {
                            log.Error("Error: " + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }

                        if (ip.IsSubAssy)
                        {
                            List<TB_R_SUBASSEMBLY> tmpsubassy = new List<TB_R_SUBASSEMBLY>();
                            string VIN = string.Join(",", ip.Vehicles.Select(v => $"'{v}'"));
                            whereCondition = $"WHERE SUB_ASSEMBLY_PART_NUMBER IN ({VIN}) OR SUB_ASSY_QR_CODE IN ({VIN})";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            string vehicles = string.Join(",", tmpsubassy.Where(x => x.PK_ID_VEHICLE != 0).Select(x => x.PK_ID_VEHICLE).Distinct());
                            if (vehicles != "")
                            {
                                List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                                whereCondition = "WHERE PK_ID IN (" + vehicles + ")";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if (tmpvehicle.Any(v => v.KAKU_STATUS == true))
                                {
                                    op.returnMessage = "KAKU completed VIN Nos identified";
                                    op.returnValue = -1;
                                    return rc;
                                }
                            }
                            HashSet<decimal?> registeredVehicles = tmpEntryCountnew.Select(x => x.PK_ID_SUBASSY).ToHashSet();

                            foreach (var subassypart in tmpsubassy)
                            {
                                if (registeredVehicles.Contains(subassypart.PK_ID))
                                {
                                    op.returnMessage = "Sub Assembly Parts are Already registered to Henkaten";
                                    op.returnValue = -1;
                                    return rc;
                                }
                                if (!subAssyDetailsDict.ContainsKey(subassypart.SUB_ASSEMBLY_PART_NUMBER))
                                {
                                    string katcd = subassypart.KATASHIKI_CD?.Replace("-", "").Trim();
                                    decimal suffixId = !string.IsNullOrEmpty(katcd) && sfxMasterDict.ContainsKey((subassypart.SUFFIX_CD, katcd)) ? sfxMasterDict[(subassypart.SUFFIX_CD, katcd)]
                                                       : SuffixOnlyDict.ContainsKey(subassypart.SUFFIX_CD) ? SuffixOnlyDict[subassypart.SUFFIX_CD] : 0;
                                    decimal colorId = modelColorDict.ContainsKey((subassypart.COLOR_CD, suffixId)) ? modelColorDict[(subassypart.COLOR_CD, suffixId)] : 0;
                                    decimal manualId = manualSfxMapDict.ContainsKey((subassypart.MANUAL_CD, suffixId)) ? manualSfxMapDict[(subassypart.MANUAL_CD, suffixId)] : 0;
                                    subAssyDetailsDict.Add(subassypart.SUB_ASSEMBLY_PART_NUMBER, (subassypart.PK_ID, subassypart.PK_ID_VEHICLE, suffixId, colorId, manualId));
                                }
                            }
                        }
                        else
                        {
                            List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                            string VIN = string.Join(",", ip.Vehicles.Select(v => $"'{v}'"));
                            whereCondition = $"WHERE VIN IN ({VIN})";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            HashSet<decimal?> registeredVehicles = tmpEntryCountnew.Select(x => x.PK_ID_VEHICLE).ToHashSet();
                            if (tmpvehicle.Any(v => v.KAKU_STATUS == true))
                            {
                                op.returnMessage = "KAKU completed VIN Nos identified";
                                op.returnValue = -1;
                                return rc;
                            }
                            foreach (var vehicle in tmpvehicle)
                            {
                                if (registeredVehicles.Contains(vehicle.PK_ID))
                                {
                                    op.returnMessage = "Vehicles are Already registered to Henkaten";
                                    op.returnValue = -1;
                                    return rc;
                                }
                                if (!vehicleDetailsDict.ContainsKey(vehicle.VIN))
                                {
                                    string katcd = vehicle.MODEL_CD?.Replace("-", "").Trim();
                                    decimal suffixId = !string.IsNullOrEmpty(katcd) && sfxMasterDict.ContainsKey((vehicle.SUFFIX_CD, katcd)) ? sfxMasterDict[(vehicle.SUFFIX_CD, katcd)]
                                                       : SuffixOnlyDict.ContainsKey(vehicle.SUFFIX_CD) ? SuffixOnlyDict[vehicle.SUFFIX_CD] : 0;
                                    decimal colorId = modelColorDict.ContainsKey((vehicle.COLOR_CD, suffixId)) ? modelColorDict[(vehicle.COLOR_CD, suffixId)] : 0;
                                    decimal manualId = manualSfxMapDict.ContainsKey((vehicle.MANUAL_CD, suffixId)) ? manualSfxMapDict[(vehicle.MANUAL_CD, suffixId)] : 0;
                                    vehicleDetailsDict.Add(vehicle.VIN, (vehicle.PK_ID, suffixId, colorId, manualId));
                                }
                            }
                        }

                        DataSet oDsResultsveh = new DataSet();
                        List<String> QuerListsnew = new List<String>();
                        string SqlInsertQuery = "";

                        SqlInsertQueryTemplate = @"DECLARE @PK_ID_HENKATEN NUMERIC(18,0)
                                        DECLARE @PK_ID_PROCESS NUMERIC(18,0)
                                        DECLARE @PK_ID_VEHICLE NUMERIC(18,0)
                                        DECLARE @PK_ID_SUFFIX NUMERIC(18,0)
                                        DECLARE @PK_ID_COLOR NUMERIC(18,0)
                                        DECLARE @PK_ID_MANUAL NUMERIC(18,0)
                                        DECLARE @PK_ID_SUBASSY NUMERIC(18,0)
                                        DECLARE @CREATED_BY VARCHAR(400)
                                        DECLARE @PK_ID_SHIFT NUMERIC(18,0)
                                        DECLARE @IS_CRITICAL_REQUIRED INT
    
                                        SET @PK_ID_HENKATEN = {0}
                                        SET @PK_ID_PROCESS = {1}
                                        SET @PK_ID_VEHICLE = {2}
                                        SET @PK_ID_SUFFIX = {3}
                                        SET @PK_ID_COLOR = {4}
                                        SET @PK_ID_MANUAL = {5}
                                        SET @PK_ID_SUBASSY = {6}
                                        SET @CREATED_BY = '{7}'
                                        SET @PK_ID_SHIFT = {8}
                                        SET @IS_CRITICAL_REQUIRED={9}

                                        INSERT INTO TB_R_HENKATEN_VEHICLE_MAP(
                                        PK_ID_HENKATEN, PK_ID_PROCESS, PK_ID_VEHICLE, PK_ID_SUFFIX,PK_ID_COLOR,PK_ID_MANUAL,PK_ID_SUBASSY,Created_By,Created_Date,PK_ID_SHIFT,IS_CRITICAL_REQUIRED,IS_CRITICAL_GENERATED,IS_ACTIVE)
                                        VALUES(@PK_ID_HENKATEN,@PK_ID_PROCESS,@PK_ID_VEHICLE,@PK_ID_SUFFIX,@PK_ID_COLOR,@PK_ID_MANUAL,@PK_ID_SUBASSY,@CREATED_BY,GETDATE(),@PK_ID_SHIFT,@IS_CRITICAL_REQUIRED,0,1)
                                       ";
                        if (!ip.IsSubAssy)
                        {
                            foreach (var vehicle in vehicleDetailsDict)
                            {
                                var vehicledetails = vehicle.Value;
                                sParamValues = new List<String>();
                                sParamValues.Add(ip.pk_Id_Henkathen.ToString());
                                sParamValues.Add(ip.pk_Id_Process.ToString());
                                sParamValues.Add(vehicledetails.PK_ID == 0 ? "NULL" : vehicledetails.PK_ID.ToString());
                                sParamValues.Add(vehicledetails.SUFFIX_ID.ToString());
                                sParamValues.Add(vehicledetails.COLOR_ID.ToString());
                                sParamValues.Add(vehicledetails.MANUAL_ID.ToString());
                                sParamValues.Add("NULL");
                                sParamValues.Add(ip.userId);
                                sParamValues.Add(ip.ShiftId.ToString());
                                sParamValues.Add(tmphkt[0].HENKATEN_ACTION == "NOT MANAGED" ? "1" : "0");
                                SqlInsertQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                                QuerListsnew.Add(SqlInsertQuery);
                            }
                        }
                        else
                        {
                            foreach (var subassy in subAssyDetailsDict)
                            {
                                var vehicledetails = subassy.Value;
                                sParamValues = new List<String>();
                                sParamValues.Add(ip.pk_Id_Henkathen.ToString());
                                sParamValues.Add(ip.pk_Id_Process.ToString());
                                sParamValues.Add(vehicledetails.PK_ID_VEHICLE == 0 ? "NULL" : vehicledetails.PK_ID_VEHICLE.ToString());
                                sParamValues.Add(vehicledetails.SUFFIX_ID.ToString());
                                sParamValues.Add(vehicledetails.COLOR_ID.ToString());
                                sParamValues.Add(vehicledetails.MANUAL_ID.ToString());
                                sParamValues.Add(vehicledetails.PK_ID.ToString());
                                sParamValues.Add(ip.userId);
                                sParamValues.Add(ip.ShiftId.ToString());
                                sParamValues.Add(tmphkt[0].HENKATEN_ACTION == "NOT MANAGED" ? "1" : "0");
                                SqlInsertQuery = string.Format(SqlInsertQueryTemplate, sParamValues.ToArray());
                                QuerListsnew.Add(SqlInsertQuery);
                            }
                        }

                        if (QuerListsnew.Count > 0)
                        {
                            rc = dbc.ExecuteSql(ref errorMessage, QuerListsnew, ref oDsResultsveh);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                    }
                    else
                    {
                        TB_R_SUBASSEMBLY tmpSubAssemblyDetails = new TB_R_SUBASSEMBLY();
                        TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
                        TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
                        tmpEntryCount = new TB_R_HENKATEN_VEHICLE_MAP();
                        TB_R_HENKATEN_DETAILS hktdetails = new TB_R_HENKATEN_DETAILS();

                        string SqlShiftQuery = string.Empty;
                        #region ShiftDetails
                        if (!string.IsNullOrEmpty(ip.userId))
                        {
                            DataTable oDtShiftDetails = new DataTable();
                            SqlShiftQuery = @"DECLARE @PK_ID_SHIFT_TIMING INT
                            SELECT @PK_ID_SHIFT_TIMING = PK_ID FROM TB_M_SHIFT_TIMING_MASTER WHERE Convert(Time, GetDate()) >= FROM_TIME AND 
                            Convert(Time, GetDate()) <= TO_TIME AND SHIFT_YEAR = YEAR(GETDATE())

                            SELECT UM.USER_ID,SHIFT_DETAILS.PK_ID PK_ID_SHIFT,SHIFT_DETAILS.SHIFT_NAME FROM TB_M_USER_MASTER UM
                            JOIN TB_M_SHIFT_MASTER SM ON UM.PK_ID_SHIFT = SM.PK_ID
                            JOIN TB_M_PLANT_MASTER PM ON UM.PK_ID_PLANT = PM.PK_ID
                            OUTER APPLY
								(
									SELECT SM.PK_ID,SM.SHIFT_NAME FROM TB_M_CALENDER_MASTER CM
									JOIN TB_M_SHIFT_MASTER SM ON SM.PK_ID = CM.PK_ID_SHIFT
									WHERE CM.PK_ID_PLANT = UM.PK_ID_PLANT AND GETDATE() >= FROM_DATE AND GETDATE() <= TO_DATE AND PK_ID_SHIFT_TIMING = @PK_ID_SHIFT_TIMING
								) SHIFT_DETAILS
                                WHERE UM.USER_ID = '{0}' ";

                            List<string> sParam = new List<string>();
                            sParam.Add(ip.userId.ToString());
                            SqlShiftQuery = string.Format(SqlShiftQuery, sParam.ToArray());

                            rc = dbc.ExecuteSql(ref errorMessage, SqlShiftQuery, ref oDtShiftDetails);
                            if (oDtShiftDetails != null && oDtShiftDetails.Rows.Count > 0)
                            {
                                int shiftId = 0;
                                int.TryParse(oDtShiftDetails.Rows[0]["PK_ID_SHIFT"].ToString(), out shiftId);
                                ip.ShiftId = shiftId;
                            }
                        }
                        #endregion
                        if (string.IsNullOrEmpty(ip.vin))
                        {
                            whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.subAssy_Part + "'OR SUB_ASSY_QR_CODE='" + ip.subAssy_Part + "' ";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssemblyDetails);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if (tmpSubAssemblyDetails.PK_ID == 0 || tmpSubAssemblyDetails == null)
                            {
                                whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.subAssy_Part + "' OR SUB_ASSY_QR_CODE='"+ip.subAssy_Part + "' ";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                                {
                                    op.returnMessage = "Vehicle KAKU completed.Henkaten Closure not possible.";
                                    op.returnValue = -2;
                                    return rc;
                                }
                                else
                                {
                                    op.returnMessage = "Sub Assembly Part doesn't exist in VDEM";
                                    op.returnValue = -2;
                                    return rc;
                                }
                            }

                            if (tmpSubAssemblyDetails.PK_ID_VEHICLE != 0)
                            {
                                TB_R_VEHICLE tmpvehicle = new TB_R_VEHICLE();
                                whereCondition = "Where PK_ID=" + tmpSubAssemblyDetails.PK_ID_VEHICLE;
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if (tmpvehicle==null || tmpvehicle.PK_ID == 0)
                                {
                                    whereCondition = "Where PK_ID=" + tmpSubAssemblyDetails.PK_ID_VEHICLE;
                                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
                                    if (rc < 0)
                                    {
                                        op.returnMessage = errorMessage;
                                        op.returnValue = rc;
                                        return rc;
                                    }
                                    if (tmpR0Vehicle == null || tmpR0Vehicle.PK_ID == 0)
                                    {
                                        op.returnMessage = "This Vehicle does not exist in VDEM";
                                        op.returnValue = -1;
                                        return rc;
                                    }
                                    else
                                    {
                                        op.returnMessage = "Vehicle KAKU completed. No  Henkaten Addition possible.";
                                        op.returnValue = -1;
                                        return rc;
                                    }

                                }
                            }
                            whereCondition = "WHERE PK_ID_HENKATEN = " + ip.pk_Id_Henkathen +
                                            " AND PK_ID_PROCESS = " + ip.pk_Id_Process +
                                            " AND PK_ID_SUBASSY = " + tmpSubAssemblyDetails.PK_ID;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                        else
                        {
                            whereCondition = " where VIN = '" + ip.vin + "'";
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
                            {
                                whereCondition = " where  VIN = '" + ip.vin + "'";
                                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0Vehicle);
                                if (rc < 0)
                                {
                                    op.returnMessage = errorMessage;
                                    op.returnValue = rc;
                                    return rc;
                                }
                                if (tmpR0Vehicle == null || tmpR0Vehicle.PK_ID == 0)
                                {
                                    op.returnMessage = "This Vehicle does not exist in VDEM";
                                    op.returnValue = -1;
                                    return rc;
                                }
                                else
                                {
                                    op.returnMessage = "Vehicle KAKU completed. No  Henkaten Addition possible.";
                                    op.returnValue = -1;
                                    return rc;

                                }

                            }
                            else if (tmpVehicleDetails.KAKU_STATUS == true)
                            {
                                op.returnMessage = "Vehicle KAKU completed. Vehicle cannot be added to respective Henkaten";
                                op.returnValue = -1;
                                return rc;

                            }
                            whereCondition = "WHERE PK_ID_HENKATEN = " + ip.pk_Id_Henkathen +
                                            " AND PK_ID_PROCESS = " + ip.pk_Id_Process +
                                            " AND PK_ID_VEHICLE = " + tmpVehicleDetails.PK_ID;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEntryCount);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }

                        }
                        whereCondition = "WHERE PK_ID=" + ip.pk_Id_Henkathen;
                        rc = dbc.Select(ref errorMessage, whereCondition, ref hktdetails);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        bool value = ip.is_closed == 1 ? true : false;
                        if (tmpEntryCount != null && tmpEntryCount.PK_ID > 0 && tmpEntryCount.IS_CLOSED == value)
                        {
                            op.returnMessage = "This vehicle already registered for the Henkaten";
                            op.returnValue = -1;
                            return rc;
                        }
                        string SqlQuery = string.Empty;
                        List<string> sParams = new List<string>();
                        if (hktdetails.IS_CLOSED == true && hktdetails.SELECTION_CRITERIA == 1 && tmpEntryCount.PK_ID > 0)
                        {
                            SqlQuery = @"   DECLARE @PK_ID_HENKATEN INT;
                                    DECLARE @Created_By NVARCHAR(50);
                                    DECLARE @VIN NVARCHAR(MAX);
                                    DECLARE @SUB_ASSEMBLY_PART_NUMBER NVARCHAR(MAX);
							        DECLARE @PK_ID_VEHICLE INT;
							        DECLARE @PK_ID_SUB_ASSY INT;
                                    DECLARE @PK_ID_SHIFT INT; 

                                    SET @PK_ID_HENKATEN = {0};                     
                                    SET @Created_By = '{1}';                   
                                    SET @VIN = '{2}';                       
                                    SET @SUB_ASSEMBLY_PART_NUMBER = '{3}';   
                                    SET @PK_ID_SHIFT = {4};

							        SELECT @PK_ID_VEHICLE = PK_ID
							        FROM dbo.TB_R_VEHICLE
							        WHERE VIN = @VIN;

							        SELECT @PK_ID_SUB_ASSY = PK_ID
							        FROM dbo.TB_R_SUBASSEMBLY
							        WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER OR SUB_ASSY_QR_CODE =@SUB_ASSEMBLY_PART_NUMBER;
                                    
                                    IF @VIN <> '' 
                                    BEGIN
                                        UPDATE TB_R_HENKATEN_VEHICLE_MAP
                                        SET IS_CLOSED = 1,
                                            Update_By = @Created_By,
                                            Update_Date = GetDate(),
                                            PK_ID_SHIFT = @PK_ID_SHIFT
                                        WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN 
                                        AND PK_ID_VEHICLE = @PK_ID_VEHICLE;
                                    END
                                    ELSE
                                    BEGIN
                                        UPDATE TB_R_HENKATEN_VEHICLE_MAP
                                        SET IS_CLOSED = 1,
                                            Update_By = @Created_By,
                                            Update_Date = GetDate(),
                                            PK_ID_SHIFT = @PK_ID_SHIFT
                                        WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN 
                                        AND PK_ID_SUBASSY = @PK_ID_SUB_ASSY;
                                    END

                                            ";
                            sParams = new List<string>();
                            sParams.Add(ip.pk_Id_Henkathen.ToString());
                            sParams.Add(ip.userId);
                            sParams.Add(ip.vin);
                            sParams.Add(ip.subAssy_Part);
                            sParams.Add(ip.ShiftId.ToString());
                            SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                        else if (hktdetails.SELECTION_CRITERIA == 1)
                        {
                            SqlQuery = @"   DECLARE @PK_ID_HENKATEN INT;
                                    DECLARE @PK_ID_PROCESS INT;
                                    DECLARE @Created_By NVARCHAR(50);
                                    DECLARE @IS_CLOSED BIT;
                                    DECLARE @VIN NVARCHAR(MAX);
                                    DECLARE @SUB_ASSEMBLY_PART_NUMBER NVARCHAR(MAX);
							        DECLARE @PK_ID_VEHICLE INT;
							        DECLARE @PK_ID_SUB_ASSY INT;
                                    DECLARE @PK_ID_SHIFT INT;
                                    DECLARE @IS_CRITICAL_REQUIRED INT;

                                    SET @PK_ID_HENKATEN = {0};                     
                                    SET @PK_ID_PROCESS = {1};                      
                                    SET @Created_By = '{2}';                   
                                    SET @IS_CLOSED = {3};                          
                                    SET @VIN = '{4}';                       
                                    SET @SUB_ASSEMBLY_PART_NUMBER = '{5}';   
                                    SET @PK_ID_SHIFT = {6};
                                    SET @IS_CRITICAL_REQUIRED ={7};

							        SELECT @PK_ID_VEHICLE = PK_ID
							        FROM dbo.TB_R_VEHICLE
							        WHERE VIN = @VIN;

							        SELECT @PK_ID_SUB_ASSY = PK_ID,@PK_ID_VEHICLE=PK_ID_VEHICLE
							        FROM dbo.TB_R_SUBASSEMBLY
							        WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER OR SUB_ASSY_QR_CODE =@SUB_ASSEMBLY_PART_NUMBER;

                                    IF (@VIN IS NULL OR @VIN = '')
                                    BEGIN
                                        IF NOT EXISTS (
                                            SELECT 1
                                            FROM TB_R_HENKATEN_VEHICLE_MAP
                                            WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                              AND PK_ID_PROCESS = @PK_ID_PROCESS
                                              AND PK_ID_SUBASSY = @PK_ID_SUB_ASSY
                                        )
                                        BEGIN
                                            INSERT INTO TB_R_HENKATEN_VEHICLE_MAP (
                                                PK_ID_HENKATEN,
                                                PK_ID_PROCESS,
                                                PK_ID_VEHICLE,
                                                PK_ID_SUFFIX,
                                                PK_ID_COLOR,
                                                PK_ID_MANUAL,
                                                PK_ID_SUBASSY,
                                                Created_By,
                                                Created_Date,
                                                IS_CLOSED,
                                                PK_ID_SHIFT,
                                                 IS_CRITICAL_REQUIRED,
                                                 IS_CRITICAL_GENERATED,
                                                 IS_ACTIVE
                                            )
                                            SELECT 
                                                @PK_ID_HENKATEN,                        
                                                @PK_ID_PROCESS,    
                                                @PK_ID_VEHICLE AS PK_ID_VEHICLE,
                                                S.PK_ID AS PK_ID_SUFFIX,                
                                                C.PK_ID AS PK_ID_COLOR,
                                                M.PK_ID AS PK_ID_MANUAL,
                                                @PK_ID_SUB_ASSY,
                                                @Created_By,                            
                                                GETDATE() AS Created_Date,              
                                                @IS_CLOSED,
                                                @PK_ID_SHIFT,
                                                 @IS_CRITICAL_REQUIRED,
                                                  0,1
                                            FROM 
                                                (SELECT SUFFIX_CD, COLOR_CD, MANUAL_CD, KATASHIKI_CD
                                                 FROM TB_R_SUBASSEMBLY
                                                 WHERE SUB_ASSEMBLY_PART_NUMBER = @SUB_ASSEMBLY_PART_NUMBER OR SUB_ASSY_QR_CODE =@SUB_ASSEMBLY_PART_NUMBER
                                                ) AS V
                                            JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD  = REPLACE(V.KATASHIKI_CD,'-','')
                                            JOIN TB_M_SUFFIX_MASTER S 
                                                ON V.SUFFIX_CD = S.VEHICLE_SUFFIX_CODE AND KM.PK_ID = S.PK_ID_KATASHIKI
                                            JOIN TB_M_MODEL_COLOR C 
                                                ON V.COLOR_CD = C.VEHICLE_COLOR_CODE
                                               AND S.PK_ID = C.PK_ID_SUFFIX
                                           JOIN TB_M_MANUAL_SFX_MAP M 
                                                ON V.MANUAL_CD = M.VEHICLE_MANUAL_CODE AND M.PK_ID_SUFFIX = S.PK_ID
                                        END;
                                    END
                                    ELSE 
                                    BEGIN
                                        IF NOT EXISTS (
                                            SELECT 1
                                            FROM TB_R_HENKATEN_VEHICLE_MAP
                                            WHERE PK_ID_HENKATEN = @PK_ID_HENKATEN
                                              AND PK_ID_PROCESS = @PK_ID_PROCESS
                                              AND PK_ID_VEHICLE = @PK_ID_VEHICLE
                                        )
                                        BEGIN
                                            INSERT INTO TB_R_HENKATEN_VEHICLE_MAP (
                                                PK_ID_HENKATEN,
                                                PK_ID_PROCESS,
                                                PK_ID_VEHICLE,
                                                PK_ID_SUFFIX,
                                                PK_ID_COLOR,
                                                PK_ID_MANUAL,
                                                PK_ID_SUBASSY,
                                                Created_By,
                                                Created_Date,
                                                IS_CLOSED,
                                                PK_ID_SHIFT,
                                                IS_CRITICAL_REQUIRED,
                                                IS_CRITICAL_GENERATED,
                                                IS_ACTIVE
                                            )
                                            SELECT 
                                                @PK_ID_HENKATEN,                        
                                                @PK_ID_PROCESS,    
                                                @PK_ID_VEHICLE,
                                                ISNULL(S1.PK_ID, S2.PK_ID) AS PK_ID_SUFFIX,                
                                                C.PK_ID AS PK_ID_COLOR,
                                                M.PK_ID AS PK_ID_MANUAL,
                                                NULL AS PK_ID_SUB_ASSY,
                                                @Created_By,                            
                                                GETDATE() AS Created_Date,              
                                                @IS_CLOSED,
                                                @PK_ID_SHIFT,
                                                @IS_CRITICAL_REQUIRED,
                                                 0,1
                                            FROM 
                                                (SELECT SUFFIX_CD, COLOR_CD, MANUAL_CD,MODEL_CD
                                                 FROM TB_R_VEHICLE
                                                 WHERE VIN = @VIN
                                                ) AS V
                                            LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD  = REPLACE(V.MODEL_CD,'-','')
                                            LEFT JOIN TB_M_SUFFIX_MASTER S1 
                                                ON V.SUFFIX_CD = S1.VEHICLE_SUFFIX_CODE AND KM.PK_ID = S1.PK_ID_KATASHIKI
                                            LEFT JOIN TB_M_SUFFIX_MASTER S2
                                                ON (V.MODEL_CD IS NULL OR LTRIM(RTRIM(V.MODEL_CD)) = '') AND V.SUFFIX_CD = S2.VEHICLE_SUFFIX_CODE
                                            JOIN TB_M_MODEL_COLOR C 
                                                ON V.COLOR_CD = C.VEHICLE_COLOR_CODE
                                               AND C.PK_ID_SUFFIX = ISNULL(S1.PK_ID, S2.PK_ID)
                                            JOIN TB_M_MANUAL_SFX_MAP M 
                                                ON V.MANUAL_CD = M.VEHICLE_MANUAL_CODE AND M.PK_ID_SUFFIX = ISNULL(S1.PK_ID, S2.PK_ID);
                                        END;
                                    END;
                                    ";
                            sParams = new List<string>();
                            sParams.Add(ip.pk_Id_Henkathen.ToString());
                            sParams.Add(ip.pk_Id_Process.ToString());
                            sParams.Add(ip.userId);
                            sParams.Add(ip.is_closed.ToString());
                            sParams.Add(ip.vin);
                            sParams.Add(ip.subAssy_Part);
                            sParams.Add(ip.ShiftId.ToString());
                            sParams.Add(hktdetails.HENKATEN_ACTION == "NOT MANAGED" ? "1" : "0");
                            SqlQuery = string.Format(SqlQuery, sParams.ToArray());

                            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
                            if (rc < 0)
                            {
                                log.Error("Error: " + errorMessage);
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }
            return rc;
        }
    }
}
