using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityGroupMaster;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    public class GetAbnormalityGroupDetailBL : BusinessLogicBC
    {
        public GetAbnormalityGroupDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Abnormal group.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormal group data</returns>
        public int GetAbnormalityGroupDetail(ref GetAbnormalityGroupDetailIP ip, ref GetAbnormalityGroupDetailOP op)
        {
            
            TB_M_ABNORMAL_GROUP tmpAbnormalGroup = new TB_M_ABNORMAL_GROUP();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalityGroupMaster = tmpAbnormalGroup;
            return rc;
        }
    }
}
