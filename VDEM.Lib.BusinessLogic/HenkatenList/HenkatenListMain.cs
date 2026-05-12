using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.HenkathenList;

namespace VDEM.Lib.BusinessLogic.HenkatenList
{
    public class HenkatenListMain
    {
        private int rc;
        private DBConnection dbc;

        public HenkatenListMain()
        { 
        }

        /// <summary>
        /// Calling GetHenkathenList method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen List data</returns>
        public int GetHenkathenListBL(ref GetHenkathenListIP ip, ref GetHenkathenListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkathenListBL bl = new GetHenkathenListBL(ref dbc);
                rc = bl.GetHenkathenList(ref ip, ref op);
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
