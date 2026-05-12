using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ScheduleMap;
using VDEM.Lib.BusinessLogic.RabbitChaseFamily;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.ScheduleMap;

namespace VDEM.Lib.BusinessLogic.ScheduleMap
{
    public class ScheduleMapMainBL
    {

        private int rc;
        private DBConnection dbc;

        public ScheduleMapMainBL()
        {

        }

        public int GetScheduleMapList(ref GetScheduleMapListIP ip, ref GetScheduleMapListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetScheduleMapListBL bl = new GetScheduleMapListBL(ref dbc);
                rc = bl.GetScheduleMapList(ref ip, ref op);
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
        /// Calling PutScheduleMapPitchNew method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutScheduleMapNew(ref PutScheduleMapNewIP ip, ref PutScheduleMapNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutScheduleMapNewBL bl = new PutScheduleMapNewBL(ref dbc);
                rc = bl.PutScheduleMapNew(ref ip, ref op);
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
        /// Calling GetScheduleMapDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing ScheduleMap master data</returns>
        public int GetScheduleMapDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetScheduleMapDetailBL bl = new GetScheduleMapDetailBL(ref dbc);
                rc = bl.GetScheduleMapDetail(ref ip, ref op);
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
        /// Calling GetScheduleMapDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing ScheduleMap master data</returns>
        public int GetScheduleMapVinAsyDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetScheduleMapVinAsyDetailBL bl = new GetScheduleMapVinAsyDetailBL(ref dbc);
                rc = bl.GetScheduleMapVinAsyDetail(ref ip, ref op);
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
        /// Calling PutScheduleMapEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutScheduleMapEdit(ref PutScheduleMapEditIP ip, ref PutScheduleMapEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutScheduleMapEditBL bl = new PutScheduleMapEditBL(ref dbc);
                rc = bl.PutScheduleMapEdit(ref ip, ref op);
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
        /// Calling PutScheduleMapEdit method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutScheduleMapDelete(ref PutScheduleMapEditIP ip, ref PutScheduleMapEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutScheduleMapDeleteBL bl = new PutScheduleMapDeleteBL(ref dbc);
                rc = bl.PutScheduleMapDelete(ref ip, ref op);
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
        /// Calling GetScheduleMapDetail method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing ScheduleMap master data</returns>
        public int GetScheduleMapIfMappedDetail(ref GetScheduleMapDetailIP ip, ref GetScheduleMapDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetScheduleMapIfMappedDetailBL bl = new GetScheduleMapIfMappedDetailBL(ref dbc);
                rc = bl.GetScheduleMapIfMappedDetail(ref ip, ref op);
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