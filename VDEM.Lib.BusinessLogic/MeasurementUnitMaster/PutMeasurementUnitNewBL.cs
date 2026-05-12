using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MeasurementUnitMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.MeasurementUnitMaster
{
    public class PutMeasurementUnitNewBL : BusinessLogicBC
    {
        public PutMeasurementUnitNewBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to create a new area master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutMeasurementUnitNew(ref PutMeasurementUnitNewIP ip, ref PutMeasurementUnitNewOP op)
        {
            
            if (ip.measurementUnitMaster.PK_ID != 0)
            {
                op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.measurementUnitMaster.PK_ID.ToString();
                op.returnValue = -1;
                log.Error("Error: " + op.returnMessage);
                return -1;
            }

            List<TB_M_UOM_MASTER> tmp = new List<TB_M_UOM_MASTER>();
            whereCondition = " Where UOM_CD = '" + ip.measurementUnitMaster.UOM_CD + "' AND PK_ID_PLANT = " + ip.measurementUnitMaster.PK_ID_PLANT;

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

            List<TB_M_UOM_MASTER> tmp_Name = new List<TB_M_UOM_MASTER>();
            whereCondition = " Where UOM_NAME = '" + ip.measurementUnitMaster.UOM_NAME + "' AND PK_ID_PLANT = " + ip.measurementUnitMaster.PK_ID_PLANT;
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
                op.returnMessage = "Duplicate UOM Name";
                return -1;
            }

            List<TB_M_UOM_MASTER> tmpUomMaster = new List<TB_M_UOM_MASTER>();
            ip.measurementUnitMaster.UPDATE_DATE = DateTime.Now;
            ip.measurementUnitMaster.CREATED_DATE = DateTime.Now;
            ip.measurementUnitMaster.IS_ACTIVE = true;
            tmpUomMaster.Add(ip.measurementUnitMaster);

            rc = dbc.Save(ref errorMessage, ref tmpUomMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.measurementUnitMaster = tmpUomMaster[0];
            return rc;
        }
    }
}
