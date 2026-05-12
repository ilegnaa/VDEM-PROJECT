using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecElementMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    public class PutSpecElementNewBL : BusinessLogicBC
    {
        public PutSpecElementNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new spec element master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSpecElementNew(ref PutSpecElementNewIP ip, ref PutSpecElementNewOP op)
        {
            
            if (ip.specElementMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.specElementMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpecElement_Name = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = " Where SPEC_ELEMENT_NAME = '" + ip.specElementMaster.SPEC_ELEMENT_NAME + "' and PK_ID_DIVISION = " + ip.specElementMaster.PK_ID_DIVISION;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElement_Name);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSpecElement_Name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Spec Element Name";
                return -1;
            }

            TB_M_SPEC_ELEMENT_MASTER tmpSpecElement = new TB_M_SPEC_ELEMENT_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElement);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VSE";
            if (!string.IsNullOrEmpty(tmpSpecElement.SPEC_ELEMENT_CODE))
            {
                int number = Convert.ToInt32(tmpSpecElement.SPEC_ELEMENT_CODE.Replace("VSE", ""));
                int incrementednumber = number + 1;
                if (incrementednumber < 10)
                {
                    code = code.PadRight(4, '0');
                }
                code = code + incrementednumber.ToString();
            }
            else
            {
                code = code + "01";
            }
                

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpec = new List<TB_M_SPEC_ELEMENT_MASTER>();
            ip.specElementMaster.UPDATE_DATE = DateTime.Now;
            ip.specElementMaster.CREATED_DATE = DateTime.Now;
            ip.specElementMaster.IS_ACTIVE = true;
            ip.specElementMaster.SPEC_ELEMENT_CODE = code;
            tmpSpec.Add(ip.specElementMaster);
            log.Info("SavingObject :  " + Serialize(tmpSpec));
            rc = dbc.Save(ref errorMessage, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specElementMaster = tmpSpec[0];
            return rc;
        }
    }
}
