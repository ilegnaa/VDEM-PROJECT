using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;

using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.Process_WiseHenkathenStatus;
using VDEM.Lib.Interface.ProcessMaster;
using VDEM.Lib.Interface.ProcessWiseHenkathenStatus;

namespace VDEM.Lib.BusinessLogic.Process_WiseHenkathenStatus
{
    public class ProcessWiseHenkathenStatusMainBL
    {
        private int rc;
        private DBConnection dbc;

        public ProcessWiseHenkathenStatusMainBL()
        {

        }

        /// <summary>
        /// Calling IQPR method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing IQPR data</returns>
        /// 




        public int GetProcessListforDownload(ref GetProcessWiseHenkathenListIP ip, ref GetProcessWiseHenkathenStatusListForDownloadOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessWiseHenkathenStatusListforDownloadBL bl = new GetProcessWiseHenkathenStatusListforDownloadBL(ref dbc);
                rc = bl.GetProcessWiseHenkathenStatusListforDownload(ref ip, ref op);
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
        /// Calling GetProcessList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Process master data</returns>
        public int GetProcessWiseHenkathenList(ref GetProcessWiseHenkathenListIP ip, ref GetProcessWiseHenkathenListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessWiseHenkathenListBL bl = new GetProcessWiseHenkathenListBL(ref dbc);
                rc = bl.GetProcessWiseHenkathenList(ref ip, ref op);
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

