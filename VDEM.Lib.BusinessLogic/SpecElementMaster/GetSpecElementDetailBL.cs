using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecElementMaster;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    public class GetSpecElementDetailBL : BusinessLogicBC
    {
        public GetSpecElementDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of spec element Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing spec element data</returns>
        public int GetSpecElementDetail(ref GetSpecElementDetailIP ip, ref GetSpecElementDetailOP op)
        {
            
            TB_M_SPEC_ELEMENT_MASTER tmpSpecElment = new TB_M_SPEC_ELEMENT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElementMaster = tmpSpecElment;
            return rc;
        }
    }
}
