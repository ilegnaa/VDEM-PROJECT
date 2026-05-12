using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.LocationTypeMaster;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
	public class PutLocationTypeNewBL : BusinessLogicBC
	{
		public PutLocationTypeNewBL(ref DBConnection dbco)
		{
			dbc = dbco;
		}

		/// <summary>
		/// Business logic to create a new area main master.
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		public int PutLocationTypeNew(ref PutLocationTypeNewIP ip, ref PutLocationTypeNewOP op)
		{

			if (ip.locationTypeMaster.PK_ID != 0)
			{
				op.returnMessage = "PK_ID ID is Not Equl To Zero, Primary Key ID = " + ip.locationTypeMaster.PK_ID.ToString();
				op.returnValue = -1;
				return -1;
			}

			List<TB_M_LOCATION_TYPE> tmp = new List<TB_M_LOCATION_TYPE>();
			whereCondition = " Where LOCATION_CODE = '" + ip.locationTypeMaster.LOCATION_CODE + "'";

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

			List<TB_M_LOCATION_TYPE> tmp_Name = new List<TB_M_LOCATION_TYPE>();
			whereCondition = " Where LOCATION_NAME = '" + ip.locationTypeMaster.LOCATION_NAME + "'";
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
				op.returnMessage = "Duplicate Location Name";
				return -1;
			}

			TB_M_LOCATION_TYPE newCode = new TB_M_LOCATION_TYPE();
			whereCondition = "order by PK_ID desc";
			rc = dbc.Select(ref errorMessage, whereCondition, ref newCode);
			if (rc < 0)
			{
				op.returnMessage = errorMessage;
				op.returnValue = rc;
				return rc;
			}
			string code = "LOC";
            int number = 0;
            if (newCode.LOCATION_CODE != null && newCode.LOCATION_CODE != "")
            {
                number = Convert.ToInt32(newCode.LOCATION_CODE.Replace("LOC", ""));
			}
			int incrementednumber = number + 1;
			if (incrementednumber < 10)
			{
				code = code.PadRight(4, '0');
			}
			code = code + incrementednumber.ToString();

			List<TB_M_LOCATION_TYPE> tmpLocationType = new List<TB_M_LOCATION_TYPE>();
			ip.locationTypeMaster.UPDATE_DATE = DateTime.Now;
			ip.locationTypeMaster.CREATED_DATE = DateTime.Now;
			ip.locationTypeMaster.IS_ACTIVE = true;
			ip.locationTypeMaster.LOCATION_CODE = code;
			tmpLocationType.Add(ip.locationTypeMaster);
			rc = dbc.Save(ref errorMessage, ref tmpLocationType);
			if (rc < 0)
			{
				log.Error("Error: " + errorMessage);
				op.returnMessage = errorMessage;
				op.returnValue = rc;
				return rc;
			}

			op.locationTypeMaster = tmpLocationType[0];
			return rc;
		}
	}
}
