using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ColorMaster;

namespace VDEM.Lib.BusinessLogic.ColorMaster
{
    public class GetColorMasterDetailBL : BusinessLogicBC
    {
        public GetColorMasterDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Brand Name Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Brand Name data</returns>
        public int GetColorMasterDetail(ref GetColorMasterDetailIP ip, ref GetColorMasterDetailOP op)
        {
            

            TB_M_COLOR_MASTER tmpColorMaster = new TB_M_COLOR_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpColorMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.colorMaster = tmpColorMaster;
            return rc;
        }
    }
}
