using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleFunctionMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.VehicleFunctionMaster
{
    public class PutVehicleFunctionNewBL : BusinessLogicBC
    {
        public PutVehicleFunctionNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Vehicle Function master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutVehicleFunctionNew(ref PutVehicleFunctionNewIP ip, ref PutVehicleFunctionNewOP op)
        {
            
            if (ip.vehicleFunctionMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.vehicleFunctionMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            //List<TB_M_VEH_FUNCTION_MASTER> tmp = new List<TB_M_VEH_FUNCTION_MASTER>();
            //whereCondition = " Where VEHICLE_FUNCTION_CD = '" + ip.vehicleFunctionMaster.VEHICLE_FUNCTION_CD + "'";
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

            List<TB_M_VEH_FUNCTION_MASTER> tmp_Name = new List<TB_M_VEH_FUNCTION_MASTER>();
            whereCondition = " Where VEHICLE_FUNCTION_NAME = '" + ip.vehicleFunctionMaster.VEHICLE_FUNCTION_NAME + "' AND PK_ID_PLANT = " + ip.vehicleFunctionMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Function Name";
                return -1;
            }


            TB_M_VEH_FUNCTION_MASTER tmpFun = new TB_M_VEH_FUNCTION_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFun);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VF";
            int number = Convert.ToInt32(tmpFun.VEHICLE_FUNCTION_CD.Replace("VF", ""));
            int incrementednumber = number + 1;
            if(incrementednumber < 10)
            {
                code = code.PadRight(3,'0');
            }

            code = code + incrementednumber.ToString();
            List<TB_M_VEH_FUNCTION_MASTER> tmpVehicleFunction = new List<TB_M_VEH_FUNCTION_MASTER>();
            ip.vehicleFunctionMaster.UPDATE_DATE = DateTime.Now;
            ip.vehicleFunctionMaster.CREATED_DATE = DateTime.Now;
            ip.vehicleFunctionMaster.IS_ACTIVE = true;
            ip.vehicleFunctionMaster.VEHICLE_FUNCTION_CD = code;
            tmpVehicleFunction.Add(ip.vehicleFunctionMaster);

            rc = dbc.Save(ref errorMessage, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehicleFunctionMaster = tmpVehicleFunction[0];
            return rc;
        }
    }
}
