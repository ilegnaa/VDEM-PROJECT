using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{
    public class RabbitChaseFamilyMainBL
    {
        private int rc;
        private DBConnection dbc;

        public RabbitChaseFamilyMainBL()
        {

        }

        public int GetRabbitChaseFamilyMaster(ref GetRabbitChaseFamilyMasterIP ip, ref GetRabbitChaseFamilyMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetRabbitChaseFamilyMasterBL bl = new GetRabbitChaseFamilyMasterBL(ref dbc);
                rc = bl.GetRabbitChaseFamilyMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetRabbitChaseFamilyList(ref GetRabbitChaseFamilyListIP ip, ref GetRabbitChaseFamilyListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetRabbitChaseFamilyListBL bl = new GetRabbitChaseFamilyListBL(ref dbc);
                rc = bl.GetRabbitChaseFamilyList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetRabbitChaseFamilyDetail(ref GetRabbitChaseFamilyDetailIP ip, ref GetRabbitChaseFamilyDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetRabbitChaseFamilyDetailBL bl = new GetRabbitChaseFamilyDetailBL(ref dbc);
                rc = bl.GetRabbitChaseFamilyDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetRabbitChaseMaster(ref GetRabbitChaseFamilyMasterIP ip, ref GetRabbitChaseFamilyMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetRabbitChaseFamilyMasterBL bl = new GetRabbitChaseFamilyMasterBL(ref dbc);
                rc = bl.GetRabbitChaseMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutRabbitChaseFamilyNew(ref PutRabbitChaseFamilyNewIP ip, ref PutRabbitChaseFamilyNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutRabbitChaseFamilyNewBL bl = new PutRabbitChaseFamilyNewBL(ref dbc);
                rc = bl.PutRabbitChaseFamilyNew(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int DeleteRabbitChaseFamily(ref DeleteRabbitChaseFamilyIP ip, ref DeleteRabbitChaseFamilyOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                DeleteRabbitChaseFamilyBL bl = new DeleteRabbitChaseFamilyBL(ref dbc);
                rc = bl.DeleteRabbitChaseFamily(ref ip, ref op);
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
