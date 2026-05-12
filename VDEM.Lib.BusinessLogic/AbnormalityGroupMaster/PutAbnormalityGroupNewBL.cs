using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityGroupMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.AbnormalityGroupMaster
{
    public class PutAbnormalityGroupNewBL : BusinessLogicBC
    {
        public PutAbnormalityGroupNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutAbnormalityGroupNew(ref PutAbnormalityGroupNewIP ip, ref PutAbnormalityGroupNewOP op)
        {
            
            if (ip.abnormalityGroupMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.abnormalityGroupMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_ABNORMAL_GROUP> tmp = new List<TB_M_ABNORMAL_GROUP>();
            //whereCondition = " Where ABNORMAL_GROUP_CD = '" + ip.abnormalityGroupMaster.ABNORMAL_GROUP_CD + "'";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}

            //if (tmp.Count > 0)
            //{
            //    op.returnValue = -2;
            //    op.returnMessage = "Duplicate Code Entry";
            //    return -1;
            //}

            List<TB_M_ABNORMAL_GROUP> tmp_Name = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = " Where ABNORMAL_GROUP_NAME = '" + ip.abnormalityGroupMaster.ABNORMAL_GROUP_NAME + "' AND PK_ID_PLANT = " + ip.abnormalityGroupMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Abnormality Group Name";
                return -1;
            }

            TB_M_ABNORMAL_GROUP newCode = new TB_M_ABNORMAL_GROUP();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "ABG";
            int number = Convert.ToInt32(newCode.ABNORMAL_GROUP_CD.Replace("ABG", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            ip.abnormalityGroupMaster.UPDATE_DATE = DateTime.Now;
            ip.abnormalityGroupMaster.CREATED_DATE = DateTime.Now;
            ip.abnormalityGroupMaster.IS_ACTIVE = true;
            ip.abnormalityGroupMaster.ABNORMAL_GROUP_CD = code;
            tmpAbnormalGroup.Add(ip.abnormalityGroupMaster);
            log.Info("SavingObject :  " + Serialize(tmpAbnormalGroup));
            rc = dbc.Save(ref errorMessage, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.abnormalityGroupMaster = tmpAbnormalGroup[0];
            return rc;
        }
    }
}
