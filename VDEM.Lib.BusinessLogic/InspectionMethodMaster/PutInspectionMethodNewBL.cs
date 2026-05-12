using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspectionMethodMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.InspectionMethodMaster
{
    public class PutInspectionMethodNewBL : BusinessLogicBC
    {
        public PutInspectionMethodNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutInspectionMethodNew(ref PutInspectionMethodNewIP ip, ref PutInspectionMethodNewOP op)
        {
            
            if (ip.inspMethodMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.inspMethodMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_INSPECTION_METHOD_MASTER> tmp = new List<TB_M_INSPECTION_METHOD_MASTER>();
            //whereCondition = " Where INSPECTION_METHOD_CD = '" + ip.inspMethodMaster.INSPECTION_METHOD_CD + "'";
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

            List<TB_M_INSPECTION_METHOD_MASTER> tmp_Name = new List<TB_M_INSPECTION_METHOD_MASTER>();
            whereCondition = " Where INSPECTION_METHOD_NAME = '" + ip.inspMethodMaster.INSPECTION_METHOD_NAME + "' AND PK_ID_PLANT = " + ip.inspMethodMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Insp Method Name";
                return -1;
            }

            TB_M_INSPECTION_METHOD_MASTER newCode = new TB_M_INSPECTION_METHOD_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "INM";
            int number = Convert.ToInt32(newCode.INSPECTION_METHOD_CD.Replace("INM", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_INSPECTION_METHOD_MASTER> tmpInspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
            ip.inspMethodMaster.CREATED_DATE = DateTime.Now;
            ip.inspMethodMaster.UPDATE_DATE = DateTime.Now;
            ip.inspMethodMaster.IS_ACTIVE = true;
            ip.inspMethodMaster.INSPECTION_METHOD_CD = code;

            tmpInspMethodMaster.Add(ip.inspMethodMaster);
            rc = dbc.Save(ref errorMessage, ref tmpInspMethodMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.inspMethodMaster = tmpInspMethodMaster[0];
            return rc;
        }
    }
}
