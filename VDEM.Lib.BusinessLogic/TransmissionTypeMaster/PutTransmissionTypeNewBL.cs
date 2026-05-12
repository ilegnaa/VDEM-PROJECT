using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransmissionTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.TransmissionTypeMaster
{
    public class PutTransmissionTypeNewBL : BusinessLogicBC
    {
        public PutTransmissionTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new Transmission Type master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransmissionTypeNew(ref PutTransmissionTypeNewIP ip, ref PutTransmissionTypeNewOP op)
        {
            
            if (ip.TransmissionTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.TransmissionTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_TRANSMISSION_TYPE> tmp = new List<TB_M_TRANSMISSION_TYPE>();
            whereCondition = " Where TRANSMISSION_CODE = '" + ip.TransmissionTypeMaster.TRANSMISSION_CODE + "' AND PK_ID_PLANT = " + ip.TransmissionTypeMaster.PK_ID_PLANT;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp.Count > 0)
            {
                op.returnValue = -2;
                op.returnMessage = "Duplicate Code Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_TRANSMISSION_TYPE> tmp_Name = new List<TB_M_TRANSMISSION_TYPE>();
            whereCondition = " Where TRANSMISSION_NAME = '" + ip.TransmissionTypeMaster.TRANSMISSION_NAME + "' AND PK_ID_PLANT = " + ip.TransmissionTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Transmission Name";
                return -1;
            }

            TB_M_TRANSMISSION_TYPE newCode = new TB_M_TRANSMISSION_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "TRM";
            int number = 0;
            if (newCode.TRANSMISSION_CODE != null)
            {
                number = Convert.ToInt32(newCode.TRANSMISSION_CODE.Replace("TRM", ""));
            }
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_TRANSMISSION_TYPE> tmpTransmissionType = new List<TB_M_TRANSMISSION_TYPE>();
            ip.TransmissionTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.TransmissionTypeMaster.CREATED_DATE = DateTime.Now;
            ip.TransmissionTypeMaster.IS_ACTIVE = true;
            ip.TransmissionTypeMaster.TRANSMISSION_CODE = code;
            tmpTransmissionType.Add(ip.TransmissionTypeMaster);

            rc = dbc.Save(ref errorMessage, ref tmpTransmissionType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.TransmissionTypeMaster = tmpTransmissionType[0];
            return rc;
        }
    }
}
