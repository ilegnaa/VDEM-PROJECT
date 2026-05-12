using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityConditionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.AbnormalityConditionMaster
{
    public class PutAbnormalityConditionNewBL : BusinessLogicBC
    {
        public PutAbnormalityConditionNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityConditionNew(ref PutAbnormalityConditionNewIP ip, ref PutAbnormalityConditionNewOP op)
        {
            

            if (ip.abnormalityConditionMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.abnormalityConditionMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ABNORMAL_CONDITION> tmp = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where ABNORMAL_CONDITION_CD = '" + ip.abnormalityConditionMaster.ABNORMAL_CONDITION_CD + "' AND PK_ID_PLANT = " + ip.abnormalityConditionMaster.PK_ID_PLANT;


            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_ABNORMAL_CONDITION> tmp_Name = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where ABNORMAL_CONDITION_NAME = '" + ip.abnormalityConditionMaster.ABNORMAL_CONDITION_NAME + "' AND PK_ID_PLANT = " + ip.abnormalityConditionMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Abnormality Condition Name";
                return -1;
            }

            TB_M_ABNORMAL_CONDITION newCode = new TB_M_ABNORMAL_CONDITION();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "ABC";
            int number = Convert.ToInt32(newCode.ABNORMAL_CONDITION_CD.Replace("ABC", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            ip.abnormalityConditionMaster.UPDATE_DATE = DateTime.Now;
            ip.abnormalityConditionMaster.CREATED_DATE = DateTime.Now;
            ip.abnormalityConditionMaster.IS_ACTIVE = true;
            ip.abnormalityConditionMaster.ABNORMAL_CONDITION_CD = code;
            tmpAbnormalCondition.Add(ip.abnormalityConditionMaster);
            log.Info("SavingObject :  " + Serialize(tmpAbnormalCondition));
            rc = dbc.Save(ref errorMessage, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalityConditionMaster = tmpAbnormalCondition[0];
            return rc;
        }
    }
}
