using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GradeTypeMaster;

namespace VDEM.Lib.BusinessLogic.GradeTypeMaster
{
    public class GetGradeTypeDetailBL : BusinessLogicBC
    {
        public GetGradeTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Grade Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Grade Type data</returns>
        public int GetGradeTypeDetail(ref GetGradeTypeDetailIP ip, ref GetGradeTypeDetailOP op)
        {
            
            TB_M_GRADE_TYPE tmpGradeType = new TB_M_GRADE_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGradeType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.GradeTypeMaster = tmpGradeType;
            return rc;
        }
    }
}
