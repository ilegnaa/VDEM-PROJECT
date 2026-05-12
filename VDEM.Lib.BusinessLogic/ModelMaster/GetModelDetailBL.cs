using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class GetModelDetailBL : BusinessLogicBC
    {
        public GetModelDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Model.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Model data</returns>
        public int GetModelDetail(ref GetModelDetailIP ip, ref GetModelDetailOP op)
        {
            
            TB_M_MODEL_MASTER tmpModel = new TB_M_MODEL_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;
            return rc;
        }
    }
}
