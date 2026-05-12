using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.PlantMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.PlantMaster
{
    public class PutPlantNewBL : BusinessLogicBC
    {
        public PutPlantNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new role master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutPlantNew(ref PutPlantNewIP ip, ref PutPlantNewOP op)
        {
            
            if (ip.plantMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.plantMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_PLANT_MASTER> tmp = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PLANT_CD = '" + ip.plantMaster.PLANT_CD + "'";
            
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

            List<TB_M_PLANT_MASTER> tmp_Name = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PLANT_NAME = '" + ip.plantMaster.PLANT_NAME + "'";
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
                op.returnMessage = "Duplicate Plant Name";
                return -1;
            }

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            ip.plantMaster.CREATED_DATE = DateTime.Now;
            ip.plantMaster.UPDATE_DATE = DateTime.Now;
            ip.plantMaster.IS_ACTIVE = true;

            tmpPlant.Add(ip.plantMaster);

            rc = dbc.Save(ref errorMessage, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.plantMaster = tmpPlant[0];
            return rc;
        }
    }
}
