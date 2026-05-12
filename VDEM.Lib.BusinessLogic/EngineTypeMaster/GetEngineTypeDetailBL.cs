using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EngineTypeMaster;

namespace VDEM.Lib.BusinessLogic.EngineTypeMaster
{
    public class GetEngineTypeDetailBL : BusinessLogicBC
    {
        public GetEngineTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Engine Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Engine Type data</returns>
        public int GetEngineTypeDetail(ref GetEngineTypeDetailIP ip, ref GetEngineTypeDetailOP op)
        {
            
            TB_M_ENGINE_TYPE tmpEngineType = new TB_M_ENGINE_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpEngineType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.engineMainMaster = tmpEngineType;
            return rc;
        }
    }
}
