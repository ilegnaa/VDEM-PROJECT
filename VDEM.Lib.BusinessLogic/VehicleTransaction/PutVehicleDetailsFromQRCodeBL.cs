using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleTransaction;

namespace VDEM.Lib.BusinessLogic.VehicleTransaction
{
    public class PutVehicleDetailsFromQRCodeBL : BusinessLogicBC
    {
        public PutVehicleDetailsFromQRCodeBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update detail of all vehicle.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing vehicle data</returns>
        public int PutVehicleDetailsFromQRCode(ref PutVehicleDetailsFromQRCodeIP ip, ref PutVehicleDetailsFromQRCodeOP op)
        {
            List<String> sParamValues = new List<String>();
            string SqlQueryTemplate = @"
                        DECLARE @PAINT VARCHAR(50)
                DECLARE @ADM VARCHAR(50)
                DECLARE @TOE VARCHAR(50)
                DECLARE @S_T VARCHAR(50)
                DECLARE @DRUM VARCHAR(50)
                DECLARE @BRAKE VARCHAR(50)
                DECLARE @VEHICLE_ID VARCHAR(50)
                DECLARE @OPT1 VARCHAR(50)
                DECLARE @OPT2 VARCHAR(50)
                DECLARE @VIN VARCHAR(50)
				DECLARE @VEHICLE_INFO_CODE VARCHAR(100)

                SET @PAINT = '{0}'
                SET @ADM = '{1}'
                SET @TOE = '{2}'
                SET @S_T = '{3}'
                SET @DRUM = '{4}'
                SET @BRAKE = '{5}'
                SET @VEHICLE_ID = '{6}'
                SET @OPT1 = '{7}'
                SET @OPT2 = '{8}'
                SET @VIN = '{9}'
				SET @VEHICLE_INFO_CODE = '{10}'

				IF EXISTS(SELECT 1 FROM TB_R_VEHICLE WHERE VIN = @VIN)
				BEGIN
					UPDATE TB_R_VEHICLE SET PAINT = @PAINT,ADM = @ADM,TOE = @TOE,VEHICLE_ID = @VEHICLE_ID,VEHICLE_INFO_CODE = @VEHICLE_INFO_CODE,
					S_T = @S_T,DRUM = @DRUM,BRAKE = @BRAKE,OPT1 = @OPT1,OPT2 = @OPT2 WHERE VIN = @VIN
				END
				IF EXISTS(SELECT 1 FROM TB_R0_VEHICLE WHERE VIN = @VIN)
				BEGIN
					UPDATE TB_R0_VEHICLE SET PAINT = @PAINT,ADM = @ADM,TOE = @TOE,VEHICLE_ID = @VEHICLE_ID,VEHICLE_INFO_CODE = @VEHICLE_INFO_CODE,
					S_T = @S_T,DRUM = @DRUM,BRAKE = @BRAKE,OPT1 = @OPT1,OPT2 = @OPT2 WHERE VIN = @VIN
				END";

            foreach (VehicleDetails oVehDetails in ip.VehicleDetails)
            {
                sParamValues = new List<String>();
                sParamValues.Add(oVehDetails.paint);
                sParamValues.Add(oVehDetails.ADM);
                sParamValues.Add(oVehDetails.toe);
                sParamValues.Add(oVehDetails.s_t);
                sParamValues.Add(oVehDetails.drum);
                sParamValues.Add(oVehDetails.brake);
                sParamValues.Add(oVehDetails.vehicleId);
                sParamValues.Add(oVehDetails.opt1);
                sParamValues.Add(oVehDetails.opt2);
                sParamValues.Add(oVehDetails.vin);
                sParamValues.Add(oVehDetails.vehicleInfoCode);

                string SqlQuery = string.Format(SqlQueryTemplate, sParamValues.ToArray());
                rc = dbc.ExecuteSql(ref errorMessage, SqlQuery);
            }
            return rc;
        }
    }
}
