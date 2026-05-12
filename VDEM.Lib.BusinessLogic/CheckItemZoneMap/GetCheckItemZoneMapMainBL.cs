using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.CheckItemZoneMap;
using VDEM.Lib.Interface.CheckItemZoneMap;

namespace VDEM.Lib.BusinessLogic.CheckItemZoneMap
{
    /// <summary>
    /// Common class declared for all business logics related to Company Master
    /// </summary>
    public class GetCheckItemZoneMapMainBL
    {
        private int rc;
        private DBConnection dbc;

        public GetCheckItemZoneMapMainBL()
        {
            
        }

        /// <summary>
        /// Calling GetCheckItemZoneMapDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int GetCheckItemZoneMapDetail(ref GetCheckItemZoneMapDetailIP ip, ref GetCheckItemZoneMapDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetCheckItemZoneMapDetailBL bl = new GetCheckItemZoneMapDetailBL(ref dbc);
                rc = bl.GetCheckItemZoneMapDetail(ref ip, ref op);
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
        /// Calling PutCheckItemZoneMapNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutCheckItemZoneMapNew(ref PutCheckItemZoneMapNewIP ip, ref PutCheckItemZoneMapNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutCheckItemZoneMapNewBL bl = new PutCheckItemZoneMapNewBL(ref dbc);
                rc = bl.PutCheckItemZoneMapNew(ref ip, ref op);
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
