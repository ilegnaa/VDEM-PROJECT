using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;
using VDEM.Lib.Interface.HenkathenMaster;

namespace VDEM.Lib.BusinessLogic.HenkathenMaster
{
    public class GetHenkathenVehicleMapBL : BusinessLogicBC
    {
        public GetHenkathenVehicleMapBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetHenkathenVehicleMap(ref GetHenkathenVehicleMapIP ip, ref GetHenkathenVehicleMapOP op)
        {
            TB_R_VEHICLE tmpVeh = new TB_R_VEHICLE();
            if (ip.vehVin != "ALL")
            {
                whereCondition = "WHERE VIN = '" + ip.vehVin + "'"; 
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVeh);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
            }

            TB_R_HENKATEN_VEHICLE_MAP tmpHenVehMap = new TB_R_HENKATEN_VEHICLE_MAP();
            whereCondition = "WHERE PK_ID > 0 AND PK_ID_VEHICLE = " + tmpVeh.PK_ID; 
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenVehMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpHenVehMap.PK_ID > 0)
            {
                op.isMapped = true;
            }

            return rc;
        }
    }
}
