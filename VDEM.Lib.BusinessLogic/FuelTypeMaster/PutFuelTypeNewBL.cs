using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.FuelTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    public class PutFuelTypeNewBL : BusinessLogicBC
    {
        public PutFuelTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Fuel Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutFuelTypeNew(ref PutFuelTypeNewIP ip, ref PutFuelTypeNewOP op)
        {
            
            if (ip.FuelTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.FuelTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            //List<TB_M_FUEL_TYPE> tmp = new List<TB_M_FUEL_TYPE>();
            //whereCondition = " Where FUEL_CODE = '" + ip.FuelTypeMaster.FUEL_CODE + "'";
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

            List<TB_M_FUEL_TYPE> tmp_Name = new List<TB_M_FUEL_TYPE>();
            whereCondition = " Where FUEL_NAME = '" + ip.FuelTypeMaster.FUEL_NAME + "' AND PK_ID_PLANT = " + ip.FuelTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Fuel Name";
                return -1;
            }

            TB_M_FUEL_TYPE newCode = new TB_M_FUEL_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "FUEL";
            int number = 0;
            if(newCode.FUEL_CODE != null)
            {
                number = Convert.ToInt32(newCode.FUEL_CODE.Replace("FUEL", ""));
            }
                
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(5, '0');
            }

            code = code + incrementednumber.ToString();

            List<TB_M_FUEL_TYPE> tmpFuelType = new List<TB_M_FUEL_TYPE>();
            ip.FuelTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.FuelTypeMaster.CREATED_DATE = DateTime.Now;
            ip.FuelTypeMaster.IS_ACTIVE = true;
            ip.FuelTypeMaster.FUEL_CODE = code;
            tmpFuelType.Add(ip.FuelTypeMaster);
            rc = dbc.Save(ref errorMessage, ref tmpFuelType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.FuelTypeMaster = tmpFuelType[0];
            return rc;
        }
    }
}
