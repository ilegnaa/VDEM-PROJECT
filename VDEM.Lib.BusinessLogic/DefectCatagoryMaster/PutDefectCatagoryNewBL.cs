using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DefectCatagoryMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DefectCatagoryMaster
{
    public class PutDefectCatagoryNewBL : BusinessLogicBC
    {
        public PutDefectCatagoryNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new defectCatagory master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDefectCatagoryNew(ref PutDefectCatagoryNewIP ip, ref PutDefectCatagoryNewOP op)
        {
            
            if (ip.defectCatagoryMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.defectCatagoryMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_DEFECT_CATAGORY_MASTER> tmp = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            //whereCondition = " Where DEFECT_CATAGORY_CODE = '" + ip.defectCatagoryMaster.DEFECT_CATAGORY_CODE + "'";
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

            

            List<TB_M_DEFECT_CATAGORY_MASTER> tmp_Name = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where DEFECT_CATAGORY_NAME = '" + ip.defectCatagoryMaster.DEFECT_CATAGORY_NAME + "' AND PK_ID_PLANT = " + ip.defectCatagoryMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Category Name";
                return -1;
            }

            TB_M_DEFECT_CATAGORY_MASTER newCode = new TB_M_DEFECT_CATAGORY_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "DC";
            int number = Convert.ToInt32(newCode.DEFECT_CATAGORY_CODE.Replace("DC", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpDefectCatagory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            ip.defectCatagoryMaster.UPDATE_DATE = DateTime.Now;
            ip.defectCatagoryMaster.CREATED_DATE = DateTime.Now;
            ip.defectCatagoryMaster.IS_ACTIVE = true;
            ip.defectCatagoryMaster.DEFECT_CATAGORY_CODE = code;
            tmpDefectCatagory.Add(ip.defectCatagoryMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDefectCatagory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.defectCatagoryMaster = tmpDefectCatagory[0];
            return rc;
        }
    }
}
