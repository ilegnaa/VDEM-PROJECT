using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ModelMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class PutModelNewBL : BusinessLogicBC
    {
        public PutModelNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new model master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutModelNew(ref PutModelNewIP ip, ref PutModelNewOP op)
        {
            
            if (ip.modelMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.modelMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MODEL_MASTER> tmp = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where MODEL_CODE = '" + ip.modelMaster.MODEL_CODE + "'";
            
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
                op.returnValue = -5;
                op.returnMessage = "Duplicate Code Entry";
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_MODEL_MASTER> tmp_Name = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where MODEL_NAME = '" + ip.modelMaster.MODEL_NAME + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmp_Name);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmp_Name.Count > 0)
            {
                op.returnValue = -6;
                op.returnMessage = "Duplicate Model Name";
                return -1;
            }

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            ip.modelMaster.CREATED_DATE = DateTime.Now;
            ip.modelMaster.UPDATE_DATE = DateTime.Now;
            ip.modelMaster.IS_ACTIVE = true;
            tmpModel.Add(ip.modelMaster);

            rc = dbc.Save(ref errorMessage, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.modelMaster = tmpModel[0];
            return rc;
        }
    }
}
