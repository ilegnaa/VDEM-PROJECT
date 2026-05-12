using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ShiftMaster;
using System.Collections.Generic;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ModelMaster
{
    public class GetShiftMasterBL : BusinessLogicBC
    {
        public GetShiftMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch company master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing company master data</returns>
        public int GetShiftMaster(ref GetShiftMasterIP ip, ref GetShiftMasterOP op)
        {
            
            List<TB_M_SHIFT_MASTER> tmpShift = new List<TB_M_SHIFT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SHIFT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpShift);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.shiftMaster = tmpShift;

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_COMPANY_MASTER> tmpCompany = new List<TB_M_COMPANY_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by COMPANY_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCompany);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.companyMaster = tmpCompany;

            List<TB_M_BRAND_NAME> tmpbrand = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by BRAND_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpbrand);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandMaster = tmpbrand;

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;

            List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_MANUAL_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpMan)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }

            op.tmpMaster = tmpMan.OrderBy(x => x.VEHICLE_MANUAL_CODE).ToList();

            List<TB_M_MODEL_MASTER> tmpmodel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpmodel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpmodel;


            return rc;
        }
    }
}
