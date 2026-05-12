using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.LocationTypeMaster;
using VDEM.Lib.Interface.LocationTypeMaster;

namespace VDEM.Lib.BusinessLogic.LocationTypeMaster
{
	/// <summary>
	/// Common class declared for all business logics related to Area Main Master
	/// </summary>
	public class LocationTypeMasterMainBL
	{
		private int rc;
		private DBConnection dbc;

		public LocationTypeMasterMainBL()
		{

		}

		/// <summary>
		/// Calling GetEngineTypeMaster method 
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		/// <returns>Object containing Area Main master data</returns>
		public int GetLocationTypeMaster(ref GetLocationTypeMasterIP ip, ref GetLocationTypeMasterOP op)
		{
			InputDto _ip = ip;
			OutputDto _op = op;

			if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
			{
				return -1;
			}
			try
			{
				GetLocationTypeMasterBL bl = new GetLocationTypeMasterBL(ref dbc);
				rc = bl.GetLocationTypeMaster(ref ip, ref op);
			}
			catch (Exception ex)
			{
				op.returnMessage = ex.Message;
				op.returnValue = rc;
			}

			DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
			return rc;
		}

		/// <summary>
		/// Calling GetEngineTypeList method 
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		/// <returns>Object containing Area Main master data</returns>
		public int GetLocationTypeList(ref GetLocationTypeListIP ip, ref GetLocationTypeListOP op)
		{
			InputDto _ip = ip;
			OutputDto _op = op;

			if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
			{
				return -1;
			}
			try
			{
				GetLocationTypeListBL bl = new GetLocationTypeListBL(ref dbc);
				rc = bl.GetLocationTypeList(ref ip, ref op);
			}
			catch (Exception ex)
			{
				op.returnMessage = ex.Message;
				op.returnValue = rc;
			}

			DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
			return rc;
		}

		/// <summary>
		/// Calling GetEngineTypeDetail method 
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		/// <returns>Object containing Area Main master data</returns>
		public int GetLocationTypeDetail(ref GetLocationTypeDetailIP ip, ref GetLocationTypeDetailOP op)
		{
			InputDto _ip = ip;
			OutputDto _op = op;

			if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
			{
				return -1;
			}
			try
			{
				GetLocationTypeDetailBL bl = new GetLocationTypeDetailBL(ref dbc);
				rc = bl.GetLocationTypeDetail(ref ip, ref op);
			}
			catch (Exception ex)
			{
				op.returnMessage = ex.Message;
				op.returnValue = rc;
			}

			DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
			return rc;
		}

		/// <summary>
		/// Calling PutEngineTypeNew method 
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		public int PutLocationTypeNew(ref PutLocationTypeNewIP ip, ref PutLocationTypeNewOP op)
		{
			InputDto _ip = ip;
			OutputDto _op = op;

			if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
			{
				return -1;
			}
			try
			{
				PutLocationTypeNewBL bl = new PutLocationTypeNewBL(ref dbc);
				rc = bl.PutLocationTypeNew(ref ip, ref op);
			}
			catch (Exception ex)
			{
				op.returnMessage = ex.Message;
				op.returnValue = rc;
			}

			DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
			return rc;
		}

		/// <summary>
		/// Calling PutEngineTypeEdit method 
		/// </summary>
		/// <param name="ip"></param>
		/// <param name="op"></param>
		public int PutLocationTypeEdit(ref PutLocationTypeEditIP ip, ref PutLocationTypeEditOP op)
		{
			InputDto _ip = ip;
			OutputDto _op = op;

			if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
			{
				return -1;
			}
			try
			{
				PutLocationTypeEditBL bl = new PutLocationTypeEditBL(ref dbc);
				rc = bl.PutLocationTypeEdit(ref ip, ref op);
			}
			catch (Exception ex)
			{
				op.returnMessage = ex.Message;
				op.returnValue = rc;
			}

			DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
			return rc;
		}
	}
}
