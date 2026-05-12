using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using VDEM.Lib.Database;
using System.Data;

namespace VDEM.Lib.BusinessLogic.HenkatenManagement
{
   
    public class ValidateShiftStartVehicleBL : BusinessLogicBC
    {
        public ValidateShiftStartVehicleBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to save defect details
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns></returns>

        public int ValidateShiftStartVehicle(ref ConfirmStartVehicleIP ip, ref ConfirmStartVehicleOP op)
        {
            try
            {
                String SqlQueryTemplate = String.Empty;
                DataTable tmpdtTable = new DataTable();
                List<String> sParamValues = null;
                List<String> QuerLists = new List<String>();
                TB_R_VEHICLE tmpVehicleDetails = new TB_R_VEHICLE();
                TB_R_SUBASSEMBLY tmpSubAssembly = new TB_R_SUBASSEMBLY();
                TB_R0_SUBASSEMBLY tmpR0SubAssy = new TB_R0_SUBASSEMBLY();
                if (!string.IsNullOrWhiteSpace(ip.SUB_ASSY_PARTNUMBER))
                {
                    whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.SUB_ASSY_PARTNUMBER + "'  OR SUB_ASSY_QR_CODE='"+ip.SUB_ASSY_PARTNUMBER+"' ";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpSubAssembly == null || tmpSubAssembly.PK_ID == 0)
                    {

                        whereCondition = " where SUB_ASSEMBLY_PART_NUMBER = '" + ip.SUB_ASSY_PARTNUMBER + "'  OR SUB_ASSY_QR_CODE='" + ip.SUB_ASSY_PARTNUMBER + "' ";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpR0SubAssy);
                        if (rc < 0)
                        {
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        if (tmpR0SubAssy != null && tmpR0SubAssy.PK_ID > 0)
                        {
                            op.returnMessage = "Vehicle KAKU completed. No Henkaten Addition possible.";
                            op.returnValue = -2;
                            return rc;
                        }

                    }

                }
                else
                {
                    whereCondition = " where VIN = '" + ip.VIN + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
                    if (rc < 0)
                    {
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }

                    if (tmpVehicleDetails == null || tmpVehicleDetails.PK_ID == 0)
                    {
                        op.returnMessage = "VIN No doesn't exist in VDEM";
                        op.returnValue = -3;
                        return rc = -3;
                    }
                    if (tmpVehicleDetails.KAKU_STATUS == true)
                    {
                        op.returnMessage = "Vehicle KAKU completed. No Henkaten Addition possible.";
                        op.returnValue = -1;
                        return rc = -1;
                    }

                }

                SqlQueryTemplate = @"DECLARE @PK_ID_VEHICLE NUMERIC(18, 0) = {0}
                                    DECLARE @PK_ID_SUBASSEMBLY NUMERIC(18, 0) = {1}
                                    DECLARE @PK_ID_LINE NUMERIC(18, 0) = {2}
                                    DECLARE @PK_ID_DIVISION NUMERIC(18, 0) = {3}

		                            SET @PK_ID_VEHICLE = {0};
		                            SET @PK_ID_SUBASSEMBLY = {1};
		                            SET @PK_ID_LINE = {2};
                                    SET @PK_ID_DIVISION = {3}

                                    DECLARE @FromDate DATETIME;
                                    DECLARE @ToDate DATETIME;
 
                                    -- Get the current shift timing
                                    EXEC dbo.GET_CURRENT_SHIFT_TIMING @FromDate OUTPUT, @ToDate OUTPUT;
 
                                    -- Case 1: Check for PK_ID_VEHICLE
                                    IF @PK_ID_VEHICLE IS NOT NULL AND @PK_ID_VEHICLE <> 0
                                    BEGIN
                                        -- Check if the vehicle was scanned at the shift start
                                        IF EXISTS (
                                            SELECT 1
                                            FROM (
                                                SELECT TOP 1 PK_ID_VEHICLE
                                                FROM TB_R_VEHICLE_QUEUE
                                                WHERE PK_ID_LINE     = @PK_ID_LINE
                                                  AND PK_ID_DIVISION = @PK_ID_DIVISION
                                                  AND SCANNED_DATE  >= @FromDate
                                                ORDER BY SCANNED_DATE ASC
                                            ) FirstVehicle
                                            WHERE FirstVehicle.PK_ID_VEHICLE = @PK_ID_VEHICLE
                                        )
                                        BEGIN
                                            -- If scanned at shift start, return nothing (or NULL)
                                            SELECT NULL AS ResultID;
                                            RETURN;
                                        END
 
                                        -- Return the first scanned vehicle of the current shift
                                        SELECT TOP 1 PK_ID_VEHICLE AS ResultID
                                        FROM TB_R_VEHICLE_QUEUE
                                        WHERE 
                                            PK_ID_LINE = @PK_ID_LINE
                                            AND PK_ID_DIVISION = @PK_ID_DIVISION
                                            AND PK_ID_VEHICLE IS NOT NULL
                                            AND SCANNED_DATE BETWEEN @FromDate AND @ToDate
                                        ORDER BY SCANNED_DATE ASC;
 
                                        RETURN;
                                    END
 
                                    -- Case 2: Check for PK_ID_SUBASSEMBLY
                                    IF @PK_ID_SUBASSEMBLY IS NOT NULL AND @PK_ID_SUBASSEMBLY <> 0
                                    BEGIN
                                        -- Check if the sub-assembly was scanned at the shift start
                                        IF EXISTS (
                                           SELECT 1
                                            FROM (
                                                SELECT TOP 1 PK_ID_SUBASSY 
                                                FROM TB_R_VEHICLE_QUEUE
                                                WHERE PK_ID_LINE     = @PK_ID_LINE
                                                  AND PK_ID_DIVISION = @PK_ID_DIVISION
                                                  AND SCANNED_DATE  >= @FromDate
                                                ORDER BY SCANNED_DATE ASC
                                            ) FirstVehicle
                                            WHERE FirstVehicle.PK_ID_SUBASSY = @PK_ID_SUBASSEMBLY    
                                        )
                                        BEGIN
                                            -- If scanned at shift start, return nothing (or NULL)
                                            SELECT NULL AS ResultID;
                                            RETURN;
                                        END
 
                                        -- Return the first scanned sub-assembly of the current shift
                                        SELECT TOP 1 PK_ID_SUBASSY AS ResultID
                                        FROM TB_R_VEHICLE_QUEUE
                                        WHERE 
                                            PK_ID_LINE = @PK_ID_LINE
                                            AND PK_ID_DIVISION = @PK_ID_DIVISION
                                            AND PK_ID_SUBASSY IS NOT NULL
                                            AND SCANNED_DATE BETWEEN @FromDate AND @ToDate
                                        ORDER BY SCANNED_DATE ASC;
 
                                        RETURN;
                                    END
 
                                    -- If both inputs are null or zero, return nothing
                                    SELECT NULL AS ResultID;";
                log.Info("Start : ValidateShiftStartVehicle Input UserId: " + ip.userId + " source: " + ip.source + " DeviceId: " + ip.deviceId + " ProcessCode: " + ip.processCode);
                sParamValues = new List<string>();
                sParamValues.Add(tmpVehicleDetails.PK_ID.ToString() == "0" ? "NULL" : tmpVehicleDetails.PK_ID.ToString());
                sParamValues.Add(tmpSubAssembly.PK_ID.ToString() == "0" ? "NULL" : tmpSubAssembly.PK_ID.ToString());
                sParamValues.Add(ip.PK_ID_LINE.ToString());
                sParamValues.Add(ip.PK_ID_DIVISION.ToString());
                tmpdtTable = new DataTable();
                SqlQueryTemplate = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQueryTemplate, ref tmpdtTable);
                if (rc < 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (tmpdtTable.Rows != null && tmpdtTable.Rows.Count > 0)
                {

                    decimal vehicleID = 0;


                    DataRow row = tmpdtTable.Rows[0];

                   
                    if (row["ResultID"] != DBNull.Value && !string.IsNullOrEmpty(row["ResultID"].ToString()))
                    {
                        decimal.TryParse(row["ResultID"].ToString(), out vehicleID);
                      
                        Console.WriteLine("Process ID: " + vehicleID);
                    }

                    if (Convert.ToInt32(vehicleID) ==Convert.ToInt32( tmpVehicleDetails.PK_ID) || Convert.ToInt32(vehicleID) == Convert.ToInt32(tmpSubAssembly.PK_ID))
                    {
                        op.IsSameVehicle = true;
                    }
                        

                    else
                    {
                        if (!string.IsNullOrWhiteSpace(ip.SUB_ASSY_PARTNUMBER))
                        {
                            whereCondition = " where PK_ID = " + vehicleID;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSubAssembly);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            else
                            {
                                op.Start_SUB_ASSY = tmpSubAssembly.SUB_ASSEMBLY_PART_NUMBER;
                                op.IsSameVehicle = false;
                            }
                        }
                        else
                        {
                            whereCondition = " where PK_ID = " + vehicleID;
                            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleDetails);
                            if (rc < 0)
                            {
                                op.returnMessage = errorMessage;
                                op.returnValue = rc;
                                return rc;
                            }
                            else
                            {
                                op.StartVIN = tmpVehicleDetails.VIN;
                                op.IsSameVehicle = false;
                            }

                        }
                    }




                }



                return 1;

            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
               
                op.returnValue = -2;
                return -2;
            }


        }
    }
}
