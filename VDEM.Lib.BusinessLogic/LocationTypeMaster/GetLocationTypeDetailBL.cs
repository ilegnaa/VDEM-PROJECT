using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LocationTypeMaster;
using VDEM.Lib.Interface.LocationTypeMaster;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
	public class GetLocationTypeDetailBL : BusinessLogicBC
	{
		public GetLocationTypeDetailBL(ref DBConnection dbco)
		{
			dbc = dbco;
		}

		/// <summary>
		/// Business logic to fetch detail of specific Engine Type Master.
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		/// <returns>Object containing Engine Type data</returns>
		public int GetLocationTypeDetail(ref GetLocationTypeDetailIP ip, ref GetLocationTypeDetailOP op)
		{

			TB_M_LOCATION_TYPE tmpLocationType = new TB_M_LOCATION_TYPE();
			whereCondition = " Where PK_ID = " + ip.pkId;

			rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLocationType);
			if (rc < 0)
			{
				log.Error("Error: " + errorMessage);
				op.returnMessage = errorMessage;
				op.returnValue = rc;
				return rc;
			}
			op.locationMainMaster = tmpLocationType;
			return rc;
		}
	}
}
