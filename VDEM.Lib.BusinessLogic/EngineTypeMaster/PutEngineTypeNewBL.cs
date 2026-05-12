using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.EngineTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.EngineTypeMaster
{
    public class PutEngineTypeNewBL : BusinessLogicBC
    {
        public PutEngineTypeNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutEngineTypeNew(ref PutEngineTypeNewIP ip, ref PutEngineTypeNewOP op)
        {
            
            if (ip.engineTypeMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.engineTypeMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_ENGINE_TYPE> tmp = new List<TB_M_ENGINE_TYPE>();
            whereCondition = " Where ENGINE_CODE = '" + ip.engineTypeMaster.ENGINE_CODE + "' AND PK_ID_PLANT = " + ip.engineTypeMaster.PK_ID_PLANT ;
            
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
                return -1;
            }

            List<TB_M_ENGINE_TYPE> tmp_Name = new List<TB_M_ENGINE_TYPE>();
            whereCondition = " Where ENGINE_NAME = '" + ip.engineTypeMaster.ENGINE_NAME + "' AND PK_ID_PLANT = " + ip.engineTypeMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate Engine Name";
                return -1;
            }

            TB_M_ENGINE_TYPE newCode = new TB_M_ENGINE_TYPE();
            whereCondition = "order by PK_ID desc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            string code = "ENG";
            int number = 0;
            if(newCode.ENGINE_CODE != null)
            {
              number = Convert.ToInt32(newCode.ENGINE_CODE.Replace("ENG", ""));
            }
            
            int incrementednumber = number + 1;
            if (incrementednumber < 10)
            {
                code = code.PadRight(4, '0');
            }
            code = code + incrementednumber.ToString();

            List<TB_M_ENGINE_TYPE> tmpEngineType = new List<TB_M_ENGINE_TYPE>();
            ip.engineTypeMaster.UPDATE_DATE = DateTime.Now;
            ip.engineTypeMaster.CREATED_DATE = DateTime.Now;
            ip.engineTypeMaster.IS_ACTIVE = true;
            ip.engineTypeMaster.ENGINE_CODE = code;
            tmpEngineType.Add(ip.engineTypeMaster);
            rc = dbc.Save(ref errorMessage, ref tmpEngineType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.engineTypeMaster = tmpEngineType[0];
            return rc;
        }
    }
}
