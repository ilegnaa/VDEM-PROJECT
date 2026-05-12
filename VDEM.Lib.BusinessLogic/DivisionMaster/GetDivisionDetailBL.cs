using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DivisionMaster;

namespace VDEM.Lib.BusinessLogic.DivisionMaster
{
    public class GetDivisionDetailBL : BusinessLogicBC
    {
        public GetDivisionDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific division.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing division data</returns>
        public int GetDivisionDetail(ref GetDivisionDetailIP ip, ref GetDivisionDetailOP op)
        {
            
            TB_M_DIVISION_MASTER tmpDivision = new TB_M_DIVISION_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;
            return rc;
        }
    }
}
