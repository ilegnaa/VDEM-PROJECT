using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DestinationMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.DestinationMaster
{
    public class PutDestinationNewBL : BusinessLogicBC
    {
        public PutDestinationNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Destination master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutDestinationNew(ref PutDestinationNewIP ip, ref PutDestinationNewOP op)
        {
            
            if (ip.DestinationMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.DestinationMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_DESTINATION> tmp = new List<TB_M_DESTINATION>();
            whereCondition = " Where DESTINATION_CODE = '" + ip.DestinationMaster.DESTINATION_CODE + "' AND PK_ID_PLANT = " + ip.DestinationMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                return -1;
            }

            List<TB_M_DESTINATION> tmp_name = new List<TB_M_DESTINATION>();
            whereCondition = " Where DESTINATION_NAME = '" + ip.DestinationMaster.DESTINATION_NAME + "' AND PK_ID_PLANT = " + ip.DestinationMaster.PK_ID_PLANT;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_name);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_name.Count > 0)
            {
                op.returnValue = -3;
                op.returnMessage = "Duplicate Destination Name";
                return -1;
            }

            //TB_M_DESTINATION newCode = new TB_M_DESTINATION();
            //whereCondition = "order by PK_ID desc";
            //rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            //if (rc < 0)
            //{
            //    op.returnMessage = errorMessage;
            //    op.returnValue = rc;
            //    return rc;
            //}
            //string code = "DEST";
            //int number = Convert.ToInt32(newCode.DESTINATION_CODE.Replace("DEST", ""));
            //int incrementednumber = number + 1;
            //if (incrementednumber < 10)
            //{
            //    code = code.PadRight(5, '0');
            //}

            //code = code + incrementednumber.ToString();

            List<TB_M_DESTINATION> tmpDestination = new List<TB_M_DESTINATION>();
            ip.DestinationMaster.UPDATE_DATE = DateTime.Now;
            ip.DestinationMaster.CREATED_DATE = DateTime.Now;
            ip.DestinationMaster.IS_ACTIVE = true;
            //ip.DestinationMaster.DESTINATION_CODE = code;
            tmpDestination.Add(ip.DestinationMaster);
            rc = dbc.Save(ref errorMessage, ref tmpDestination);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.DestinationMaster = tmpDestination[0];
            return rc;
        }
    }
}
