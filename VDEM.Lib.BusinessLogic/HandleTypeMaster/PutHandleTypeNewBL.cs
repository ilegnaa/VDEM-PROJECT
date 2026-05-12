using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HandleTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.HandleTypeMaster
{
    public class PutHandleTypeNewBL : BusinessLogicBC
    {
        public PutHandleTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Handle Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutHandleTypeNew(ref PutHandleTypeNewIP ip, ref PutHandleTypeNewOP op)
        {

            if (ip.HandleTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.HandleTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_HANDLE_TYPE> tmp = new List<TB_M_HANDLE_TYPE>();
            //whereCondition = " Where HANDLE_CODE = '" + ip.HandleTypeMaster.HANDLE_CODE + "'";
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

            List<TB_M_HANDLE_TYPE> tmp_Name = new List<TB_M_HANDLE_TYPE>();
            whereCondition = " Where HANDLE_NAME = '" + ip.HandleTypeMaster.HANDLE_NAME + "' AND PK_ID_PLANT = " + ip.HandleTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Handle Name";
                return -1;
            }

            TB_M_HANDLE_TYPE newCode = new TB_M_HANDLE_TYPE();
            whereCondition = "order by HANDLE_CODE desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "HNDL";
            int number = 0;
            if (newCode.HANDLE_CODE != null)
            {
                number = Convert.ToInt32(newCode.HANDLE_CODE.Replace("HNDL", ""));
            }

            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(5, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_HANDLE_TYPE> tmpHandleType = new List<TB_M_HANDLE_TYPE>();
            ip.HandleTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.HandleTypeMaster.CREATED_DATE = DateTime.Now;
            ip.HandleTypeMaster.IS_ACTIVE = true;
            ip.HandleTypeMaster.HANDLE_CODE = code;
            tmpHandleType.Add(ip.HandleTypeMaster);
            rc = dbc.Save(ref errorMessage, ref tmpHandleType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.HandleTypeMaster = tmpHandleType[0];
            return rc;
        }
    }
}
