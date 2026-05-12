using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EmissionTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.EmissionTypeMaster
{
    public class PutEmissionTypeNewBL : BusinessLogicBC
    {
        public PutEmissionTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Emission Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEmissionTypeNew(ref PutEmissionTypeNewIP ip, ref PutEmissionTypeNewOP op)
        {
            
            if (ip.EmissionTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.EmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_EMISSION_TYPE> tmp = new List<TB_M_EMISSION_TYPE>();
            //whereCondition = " Where EMISSION_CODE = '" + ip.EmissionTypeMaster.EMISSION_CODE + "'";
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


            List<TB_M_EMISSION_TYPE> tmp_Name = new List<TB_M_EMISSION_TYPE>();
            whereCondition = " Where EMISSION_NAME = '" + ip.EmissionTypeMaster.EMISSION_NAME + "' AND PK_ID_PLANT = " + ip.EmissionTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Emission Name";
                return -1;
            }

            TB_M_EMISSION_TYPE newCode = new TB_M_EMISSION_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "EMISSION";
            int number = 0;
            if(newCode.EMISSION_CODE != null) 
            {
                number = Convert.ToInt32(newCode.EMISSION_CODE.Replace("EMISSION", ""));
            }
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(9, '0');
            }

            code = code + incrementednumber.ToString();

            List<TB_M_EMISSION_TYPE> tmpEmissionType = new List<TB_M_EMISSION_TYPE>();
            ip.EmissionTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.EmissionTypeMaster.CREATED_DATE = DateTime.Now;
            ip.EmissionTypeMaster.IS_ACTIVE = true;
            ip.EmissionTypeMaster.EMISSION_CODE = code;
            tmpEmissionType.Add(ip.EmissionTypeMaster);
            rc = dbc.Save(ref errorMessage, ref tmpEmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.EmissionTypeMaster = tmpEmissionType[0];
            return rc;
        }
    }
}
