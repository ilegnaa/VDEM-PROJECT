using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.VinmsSearch;
using VDEM.Lib.Interface.VinmsSearch;
using Microsoft.Extensions.Configuration;

namespace VDEM.Lib.BusinessLogic.VinmsSearch
{
    /// <summary>
    /// Common class declared for all business logics related to Area Master
    /// </summary>
    public class VinmsSearchMainBL
    {
        private int rc;
        private DBConnection dbc;

        IConfiguration _configuration;

        public VinmsSearchMainBL(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Calling GetVinmsList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle master data</returns>
        public int GetVinmsList(ref GetVinmsListIP ip, ref GetVinmsListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {

                GetVinmsListBL bl = new GetVinmsListBL(_configuration, ref dbc);
                rc = bl.GetVinmsList(ref ip, ref op);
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
        /// Calling GetVinmsList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle master data</returns>
        public int GetPDFDownload(ref GetPDFDownloadIP ip, ref GetPDFDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPDFDownloadBL bl = new GetPDFDownloadBL(ref dbc);
                rc = bl.GetPDFDownload(ref ip, ref op);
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
