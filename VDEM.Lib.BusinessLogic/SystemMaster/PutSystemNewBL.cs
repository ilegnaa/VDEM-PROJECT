using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SystemMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.SystemMaster
{
    public class PutSystemNewBL : BusinessLogicBC
    {
        public PutSystemNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSystemNew(ref PutSystemNewIP ip, ref PutSystemNewOP op)
        {
            
            if (ip.systemMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.systemMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            //List<TB_M_SYSTEM_MASTER> tmp = new List<TB_M_SYSTEM_MASTER>();
            //whereCondition = " Where VEHICLE_SYSTEM_CD = '" + ip.systemMaster.VEHICLE_SYSTEM_CD + "'";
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

            List<TB_M_SYSTEM_MASTER> tmp_Name = new List<TB_M_SYSTEM_MASTER>();
            whereCondition = " Where VEHICLE_SYSTEM_NAME = '" + ip.systemMaster.VEHICLE_SYSTEM_NAME + "' AND PK_ID_PLANT = " + ip.systemMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate System Name";
                return -1;
            }

            TB_M_SYSTEM_MASTER tmpSys = new TB_M_SYSTEM_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSys);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VS";
            int number = Convert.ToInt32(tmpSys.VEHICLE_SYSTEM_CD.Replace("VS", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_SYSTEM_MASTER> tmpSystemMaster = new List<TB_M_SYSTEM_MASTER>();
            ip.systemMaster.CREATED_DATE = DateTime.Now;
            ip.systemMaster.UPDATE_DATE = DateTime.Now;
            ip.systemMaster.IS_ACTIVE = true;
            ip.systemMaster.VEHICLE_SYSTEM_CD = code;


            tmpSystemMaster.Add(ip.systemMaster);

            rc = dbc.Save(ref errorMessage, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.systemMaster = tmpSystemMaster[0];
            return rc;
        }
    }
}
