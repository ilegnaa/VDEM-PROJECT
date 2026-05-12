using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HandleTypeMaster;

namespace VDEM.Lib.BusinessLogic.HandleTypeMaster
{
    public class GetHandleTypeDetailBL : BusinessLogicBC
    {
        public GetHandleTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Handle Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Handle Type data</returns>
        public int GetHandleTypeDetail(ref GetHandleTypeDetailIP ip, ref GetHandleTypeDetailOP op)
        {
            
            TB_M_HANDLE_TYPE tmpHandleType = new TB_M_HANDLE_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHandleType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.HandleTypeMaster = tmpHandleType;
            return rc;
        }
    }
}
