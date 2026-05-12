using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenConditionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    public class PutHenkathenConditionNewBL : BusinessLogicBC
    {
        public PutHenkathenConditionNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Henkathen Condition master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHenkathenConditionNew(ref PutHenkathenConditionNewIP ip, ref PutHenkathenConditionNewOP op)
        {

            if (ip.henkathenConditionMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.henkathenConditionMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_HENKATHEN_CONDITION> tmp_Name = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = " Where HENKATHEN_CONDITION_NAME = '" + ip.henkathenConditionMaster.HENKATHEN_CONDITION_NAME + "' AND PK_ID_PLANT = " + ip.henkathenConditionMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Henkathen Condition Name";
                return -1;
            }

            TB_M_HENKATHEN_CONDITION tmpHenkathen = new TB_M_HENKATHEN_CONDITION();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkathen);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<TB_M_HENKATHEN_CONDITION> tmpHenkathenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            ip.henkathenConditionMaster.UPDATE_DATE = DateTime.Now;
            ip.henkathenConditionMaster.CREATED_DATE = DateTime.Now;
            ip.henkathenConditionMaster.IS_ACTIVE = true;
            tmpHenkathenCondition.Add(ip.henkathenConditionMaster);
            log.Info("SavingObject :  " + Serialize(tmpHenkathenCondition));
            rc = dbc.Save(ref errorMessage, ref tmpHenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.henkathenConditionMaster = tmpHenkathenCondition[0];
            return rc;
        }
    }
}
