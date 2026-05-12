using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransmissionTypeMaster;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    public class GetTransmissionTypeDetailBL : BusinessLogicBC
    {
        public GetTransmissionTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Transmission Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Transmission Type data</returns>
        public int GetTransmissionTypeDetail(ref GetTransmissionTypeDetailIP ip, ref GetTransmissionTypeDetailOP op)
        {
            
            TB_M_TRANSMISSION_TYPE tmpTransmissionType = new TB_M_TRANSMISSION_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
