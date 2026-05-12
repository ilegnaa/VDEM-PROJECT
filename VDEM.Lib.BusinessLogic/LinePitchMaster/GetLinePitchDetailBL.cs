using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LinePitchMaster;

namespace VDEM.Lib.BusinessLogic.LinePitchMaster
{
    public class GetLinePitchDetailBL : BusinessLogicBC
    {
        public GetLinePitchDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific linepitch.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing linepitch data</returns>
        public int GetLinePitchDetail(ref GetLinePitchDetailIP ip, ref GetLinePitchDetailOP op)
        {
            
            TB_M_LINE_PITCH_MASTER tmpPitch = new TB_M_LINE_PITCH_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPitch);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.linePitchMaster = tmpPitch;
            return rc;
        }
    }
}
