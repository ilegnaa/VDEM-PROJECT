using System;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.BusinessLogic.ModelMaster;
using VDEM.Lib.Interface.SpecCheckItemFamily;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemFamily
{
    public class SpecCheckItemFamilyMainBL
    {
        private int rc;
        private DBConnection dbc;

        public SpecCheckItemFamilyMainBL()
        {
            
        }

        public int GetSpecCheckItemFamilyMaster(ref GetSpecCheckItemFamilyMasterIP ip, ref GetSpecCheckItemFamilyMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemFamilyMasterBL bl = new GetSpecCheckItemFamilyMasterBL(ref dbc);
                rc = bl.GetSpecCheckItemFamilyMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetSpecCheckItemMaster(ref GetSpecCheckItemFamilyMasterIP ip, ref GetSpecCheckItemFamilyMasterOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemFamilyMasterBL bl = new GetSpecCheckItemFamilyMasterBL(ref dbc);
                rc = bl.GetSpecCheckItemMaster(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutSpecCheckItemFamilyNew(ref PutSpecCheckItemFamilyNewIP ip, ref PutSpecCheckItemFamilyNewOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemFamilyNewBL bl = new PutSpecCheckItemFamilyNewBL(ref dbc);
                rc = bl.PutSpecCheckItemFamilyNew(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetSpecCheckItemFamilyList(ref GetSpecCheckItemFamilyListIP ip, ref GetSpecCheckItemFamilyListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemFamilyListBL bl = new GetSpecCheckItemFamilyListBL(ref dbc);
                rc = bl.GetSpecCheckItemFamilyList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetSpecCheckItemFamilyDetail(ref GetSpecCheckItemFamilyDetailIP ip, ref GetSpecCheckItemFamilyDetailOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSpecCheckItemFamilyDetailBL bl = new GetSpecCheckItemFamilyDetailBL(ref dbc);
                rc = bl.GetSpecCheckItemFamilyDetail(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutSpecCheckItemFamilyEdit(ref PutSpecCheckItemFamilyEditIP ip, ref PutSpecCheckItemFamilyEditOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutSpecCheckItemFamilyEditBL bl = new PutSpecCheckItemFamilyEditBL(ref dbc);
                rc = bl.PutSpecCheckItemFamilyEdit(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int DeleteSpecCheckItemFamily(ref DeleteSpecCheckItemFamilyIP ip, ref DeleteSpecCheckItemFamilyOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                DeleteSpecCheckItemFamilyBL bl = new DeleteSpecCheckItemFamilyBL(ref dbc);
                rc = bl.DeleteSpecCheckItemFamily(ref ip, ref op);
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
