using System;
using System.Collections.Generic;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{


    public class DeleteRabbitChaseFamilyBL : BusinessLogicBC
    {
        public DeleteRabbitChaseFamilyBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch RabbitChase Family data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing RabbitChase Family data</returns>
        public int DeleteRabbitChaseFamily(ref DeleteRabbitChaseFamilyIP ip, ref DeleteRabbitChaseFamilyOP op)
        {
            List<TB_M_RABBITCHASE_FAMILY> tmpmap = new List<TB_M_RABBITCHASE_FAMILY>();
            whereCondition = "WHERE PK_ID = " + ip.pkid;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_RABBITCHASE_FAMILY> tmpfamily = new List<TB_M_RABBITCHASE_FAMILY>();
            whereCondition = "WHERE FAMILY_NAME = '" + tmpmap[0].FAMILY_NAME + "' and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpfamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpfamily)
            {
                item.IS_ACTIVE = false;
                item.UPDATE_BY = ip.userId;
                item.UPDATE_DATE = DateTime.Now;
            }

            rc = dbc.Save(ref errorMessage, ref tmpfamily);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            return rc;
        }
    }
}
