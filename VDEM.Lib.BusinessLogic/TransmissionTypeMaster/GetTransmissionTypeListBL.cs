using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransmissionTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    public class GetTransmissionTypeListBL : BusinessLogicBC
    {
        public GetTransmissionTypeListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Transmission Type master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Transmission Type master data</returns>
        public int GetTransmissionTypeList(ref GetTransmissionTypeListIP ip, ref GetTransmissionTypeListOP op)
        {
            
            List<TB_M_TRANSMISSION_TYPE> tmpTransmissionType = new List<TB_M_TRANSMISSION_TYPE>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }


            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by TRANSMISSIOn_NAME ASC";
            

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpTransmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.TransmissionTypeMaster = tmpTransmissionType;

            return rc;
        }
    }
}
