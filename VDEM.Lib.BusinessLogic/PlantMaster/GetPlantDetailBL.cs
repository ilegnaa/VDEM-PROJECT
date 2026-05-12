using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.PlantMaster;

namespace VDEM.Lib.BusinessLogic.PlantMaster
{
    public class GetPlantDetailBL : BusinessLogicBC
    {
        public GetPlantDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Plant.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Plant data</returns>
        public int GetPlantDetail(ref GetPlantDetailIP ip, ref GetPlantDetailOP op)
        {
            
            TB_M_PLANT_MASTER tmpPlant = new TB_M_PLANT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;
            return rc;
        }
    }
}
