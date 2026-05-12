using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.LocationTypeMaster;
using VDEM.Lib.Interface.LocationTypeMaster;
using Microsoft.AppCenter.Ingestion.Models;
using System.Collections.Generic;
using VDEM.Lib.Interface.EngineTypeMaster;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
	/// <summary>
	/// Common class declared for all business logics related to Area Main Master
	/// </summary>
	public class GetLocationTypeMasterBL : BusinessLogicBC
	{
		private int rc;
		private DBConnection dbc;

		public GetLocationTypeMasterBL(ref DBConnection dbco)
		{
			dbc = dbco;
		}

		/// <summary>
		/// Business logic to fetch Engine Type master data
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		/// <returns>Object containing Engine Type master data</returns>
		public int GetLocationTypeMaster(ref GetLocationTypeMasterIP ip, ref GetLocationTypeMasterOP op)
		{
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
            
			List<TB_M_LOCATION_TYPE> tmpLocationType = new List<TB_M_LOCATION_TYPE>();
			whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by LOCATION_NAME ASC";

			rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLocationType);
			if (rc < 0)
			{
				log.Error("Error: " + errorMessage);
				op.returnMessage = errorMessage;
				op.returnValue = rc;
				return rc;
			}
			op.locationTypeMaster = tmpLocationType;

			return rc;
		}
	}
}
