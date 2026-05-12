using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GradeTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.GradeTypeMaster
{
    public class PutGradeTypeNewBL : BusinessLogicBC
    {
        public PutGradeTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Grade Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutGradeTypeNew(ref PutGradeTypeNewIP ip, ref PutGradeTypeNewOP op)
        {

            if (ip.GradeTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.GradeTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_GRADE_TYPE> tmp = new List<TB_M_GRADE_TYPE>();
            //whereCondition = " Where GRADE_CODE = '" + ip.GradeTypeMaster.GRADE_CODE + "'";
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

            List<TB_M_GRADE_TYPE> tmp_Name = new List<TB_M_GRADE_TYPE>();
            whereCondition = " Where GRADE_NAME = '" + ip.GradeTypeMaster.GRADE_NAME + "' AND PK_ID_PLANT = " + ip.GradeTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Grade Name";
                return -1;
            }

            TB_M_GRADE_TYPE newCode = new TB_M_GRADE_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "GRD";
            int number = 0;
            if (newCode.GRADE_CODE != null)
            {
                number = Convert.ToInt32(newCode.GRADE_CODE.Replace("GRD", ""));
            }
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }

            code = code + incrementednumber.ToString();

            List<TB_M_GRADE_TYPE> tmpGradeType = new List<TB_M_GRADE_TYPE>();
            ip.GradeTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.GradeTypeMaster.CREATED_DATE = DateTime.Now;
            ip.GradeTypeMaster.IS_ACTIVE = true;
            ip.GradeTypeMaster.GRADE_CODE = code;
            tmpGradeType.Add(ip.GradeTypeMaster);
            rc = dbc.Save(ref errorMessage, ref tmpGradeType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.GradeTypeMaster = tmpGradeType[0];
            return rc;
        }
    }
}
