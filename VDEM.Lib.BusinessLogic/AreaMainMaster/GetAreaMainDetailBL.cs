using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AreaMainMaster;

namespace VDEM.Lib.BusinessLogic.AreaMainMaster
{
    public class GetAreaMainDetailBL : BusinessLogicBC
    {
        public GetAreaMainDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Area Main Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Area Main data</returns>
        public int GetAreaMainDetail(ref GetAreaMainDetailIP ip, ref GetAreaMainDetailOP op)
        {
            
            TB_M_AREA_MAIN tmpAreaMain = new TB_M_AREA_MAIN();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMain;
            return rc;
        }
    }
}
