using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MfgProcessCategory;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    public class PutMfgProcessCatNewBL : BusinessLogicBC
    {
        public PutMfgProcessCatNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMfgProcessCatNew(ref PutMfgProcessCatNewIP ip, ref PutMfgProcessCatNewOP op)
        {
            
            if (ip.mfgProcessCatMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.mfgProcessCatMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            //List<TB_M_MFG_PROCESS_CAT_MASTER> tmp = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            //whereCondition = " Where MFG_PROCESS_CATAGORY_CD = '" + ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_CD + "'";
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

            List<TB_M_MFG_PROCESS_CAT_MASTER> tmp_Name = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            whereCondition = " Where MFG_PROCESS_CATAGORY_NAME = '" + ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_NAME + "' AND PK_ID_PLANT = " + ip.mfgProcessCatMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate MFG Process Category Name";
                return -1;
            }

            TB_M_MFG_PROCESS_CAT_MASTER newCode = new TB_M_MFG_PROCESS_CAT_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "MFGP";
            int number = Convert.ToInt32(newCode.MFG_PROCESS_CATAGORY_CD.Replace("MFGP", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(5, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_MFG_PROCESS_CAT_MASTER> tmpMfgProcessMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            ip.mfgProcessCatMaster.CREATED_DATE = DateTime.Now;
            ip.mfgProcessCatMaster.UPDATE_DATE = DateTime.Now;
            ip.mfgProcessCatMaster.IS_ACTIVE = true;
            ip.mfgProcessCatMaster.MFG_PROCESS_CATAGORY_CD = code;

            tmpMfgProcessMaster.Add(ip.mfgProcessCatMaster);

            rc = dbc.Save(ref errorMessage, ref tmpMfgProcessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.mfgProcessCatMaster = tmpMfgProcessMaster[0];
            return rc;
        }
    }
}
