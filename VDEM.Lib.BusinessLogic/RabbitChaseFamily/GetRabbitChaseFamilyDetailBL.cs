using System.Collections.Generic;
using System.Linq;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{
    public class GetRabbitChaseFamilyDetailBL : BusinessLogicBC
    {
        public GetRabbitChaseFamilyDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch RabbitChaseFamily master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing RabbitChaseFamily master data</returns>
        public int GetRabbitChaseFamilyDetail(ref GetRabbitChaseFamilyDetailIP ip, ref GetRabbitChaseFamilyDetailOP op)
        {
            TB_M_RABBITCHASE_FAMILY temp = new TB_M_RABBITCHASE_FAMILY();
            whereCondition = " Where PK_ID = " + ip.pkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref temp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_RABBITCHASE_FAMILY> tmpFamily = new List<TB_M_RABBITCHASE_FAMILY>();
            whereCondition = "Where FAMILY_NAME = '" + temp.FAMILY_NAME + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.rabbitChaseFamilyMaster = tmpFamily;

            string inputValues = string.Join(",", tmpFamily.Select(x => x.PK_ID_PROCESS));

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "Where PK_ID IN (" + inputValues + ")";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.processMaster = tmpProcess;

            return rc;
        }
    }
}
