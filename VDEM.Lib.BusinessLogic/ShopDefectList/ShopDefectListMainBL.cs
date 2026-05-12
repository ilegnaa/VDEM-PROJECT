using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ShopDefectList;
using VDEM.Lib.Interface.ShopDefectList;
using Microsoft.Extensions.Configuration;
using VDEM.Lib.BusinessLogic.VehicleDefectList;
using VDEM.Lib.Interface.VehicleDefectList;

namespace VDEM.Lib.BusinessLogic.ShopDefectList
{
    /// <summary>
    /// Common class declared for all business logics related to Plant Master
    /// </summary>
    public class ShopDefectListMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ShopDefectListMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetVehicleDefectListMaster method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing VehicleDefectListmaster data</returns>
       

        public int GetShopDefectList(ref GetShopDefectListIP ip, ref GetShopDefectListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetShopDefectListBL bl = new GetShopDefectListBL(ref dbc);
                rc = bl.GetShopDefectList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetDateWiseRangeReport(ref GetShopDefectRangeWiseListIP ip, ref GetShopDefectRangeWiseListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetShopDefectListForRangeBL bl = new GetShopDefectListForRangeBL(ref dbc);
                
                rc = bl.GetDateWiseRangeReport(ref ip, ref op);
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
