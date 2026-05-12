using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ZoneMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ZoneMaster
{
    public class PutZoneNewBL : BusinessLogicBC
    {
        public PutZoneNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new zone master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutZoneNew(ref PutZoneNewIP ip, ref PutZoneNewOP op)
        {
            
            if (ip.zoneMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.zoneMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            //List<TB_M_ZONE_MASTER> tmp = new List<TB_M_ZONE_MASTER>();
            //whereCondition = " Where ZONE_CODE = '" + ip.zoneMaster.ZONE_CODE + "'";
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

            List<TB_M_ZONE_MASTER> tmp_Name = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where ZONE_NAME = '" + ip.zoneMaster.ZONE_NAME + "' AND PK_ID_PLANT = " + ip.zoneMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Zone Name";
                return -1;
            }

            TB_M_ZONE_MASTER tmpZoneCd = new TB_M_ZONE_MASTER();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZoneCd);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "VZ";
            int number = Convert.ToInt32(tmpZoneCd.ZONE_CODE.Replace("VZ", ""));
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(3, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            ip.zoneMaster.UPDATE_DATE = DateTime.Now;
            ip.zoneMaster.CREATED_DATE = DateTime.Now;
            ip.zoneMaster.IS_ACTIVE = true;
            ip.zoneMaster.ZONE_CODE = code;
            tmpZone.Add(ip.zoneMaster);

            rc = dbc.Save(ref errorMessage, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.zoneMaster = tmpZone[0];
            return rc;
        }
    }
}
