using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehLocScanMaster;

namespace VDEM.Lib.BusinessLogic.VehLocScanMaster
{
    public class PutVehLocScanBL: BusinessLogicBC
    {
        public PutVehLocScanBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int PutVehLocScan(ref PutVehLocScanIP ip, ref PutVehLocScanOP op)
        {
          
            if (ip.VehicleLocation.PK_ID_LOCATION == 0)
            {
                op.returnMessage = "PK_ID ID is Not Eqaul To Zero, Primary Key ID = " + ip.VehicleLocation.PK_ID_LOCATION.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_R_VEHICLE> tmp = new List<TB_R_VEHICLE>();
            whereCondition = " Where VIN = '" + ip.VehicleLocation.VIN + "' AND PK_ID_LOCATION = '" + ip.VehicleLocation.PK_ID_LOCATION + "' AND BAY_NO = '"+ip.VehicleLocation.BAY_NO+"' ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0 )
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_R_VEHICLE> tmpPut = new List<TB_R_VEHICLE>();
            whereCondition = " Where VIN = '" + ip.VehicleLocation.VIN + "' ";
           
            
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPut);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                tmpPut[0].UPDATE_BY = ip.VehicleLocation.UPDATE_BY;
                tmpPut[0].PK_ID_LOCATION = ip.VehicleLocation.PK_ID_LOCATION;
                tmpPut[0].BAY_NO = ip.VehicleLocation.BAY_NO;
                tmpPut[0].LOCATION_SCANNED_TIME = DateTime.Now;

                rc = dbc.Save(ref errorMessage, ref tmpPut);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                op.VehicleLocation = tmpPut[0];
           

            //San history table
            //Get PK_ID of Required vehicle. 
            List<TB_R_VEHICLE> VehID = new List<TB_R_VEHICLE>();
            whereCondition = " Where VIN = '" + ip.VehicleLocation.VIN + "' ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref VehID);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_R_VEH_LOC_SCAN_HIST> tmp_Hist = new List<TB_R_VEH_LOC_SCAN_HIST>();
            whereCondition = "Where PK_ID_VEHICLE ='" + VehID[0].PK_ID + "' AND PK_ID_LOCATION = '" + ip.VehicleLocation.PK_ID_LOCATION + "'  AND BAY_NO = '"+ip.VehicleLocation.BAY_NO+"'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Hist);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            if (tmp_Hist.Count > 0)
            {
                op.returnValue = -5;
                op.returnMessage = "Duplicate Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_R_VEH_LOC_SCAN_HIST> tmpHistInsert = new List<TB_R_VEH_LOC_SCAN_HIST>();

            TB_R_VEH_LOC_SCAN_HIST newHistRecord = new TB_R_VEH_LOC_SCAN_HIST ();
            newHistRecord.PK_ID_VEHICLE = VehID[0].PK_ID;
            newHistRecord.SCANNED_DATE = DateTime.Now;
            newHistRecord.SCANNED_BY = VehID[0].UPDATE_BY;
            newHistRecord.PK_ID_LOCATION = ip.VehicleLocation.PK_ID_LOCATION;
            newHistRecord.BAY_NO = ip.VehicleLocation.BAY_NO;

            tmpHistInsert.Add(newHistRecord);
            rc = dbc.Save(ref errorMessage, ref tmpHistInsert);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            
            return rc;
        }

    }
}
