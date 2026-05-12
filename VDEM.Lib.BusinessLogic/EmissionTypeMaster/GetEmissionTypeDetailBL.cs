using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EmissionTypeMaster;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    public class GetEmissionTypeDetailBL : BusinessLogicBC
    {
        public GetEmissionTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Emission Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Emission Type data</returns>
        public int GetEmissionTypeDetail(ref GetEmissionTypeDetailIP ip, ref GetEmissionTypeDetailOP op)
        {
            
            TB_M_EMISSION_TYPE tmpEmissionType = new TB_M_EMISSION_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.EmissionTypeMaster = tmpEmissionType;
            return rc;
        }
    }
}
