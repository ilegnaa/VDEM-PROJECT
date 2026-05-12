using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkatenManagement;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace VDEM.Lib.BusinessLogic.HenkatenManagement
{
 
    public class HenkatenMainBL
    {
        private int rc;
        private DBConnection dbc;
        public HenkatenMainBL()
        {

        }
        public int GetProcessList(ref GetProcessListIP ip, ref GetProcessListOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetProcessListBL bl = new GetProcessListBL(ref dbc);
                rc = bl.GetProcessList(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int UpdateHenkatenAsNoChange(ref DeclareNoHenkatenIP ip, ref DeclareNoHenkatenOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                DeclareNoChangeBL bl = new DeclareNoChangeBL(ref dbc);
                rc = bl.UpdateHenkatenAsNoChange(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int InsertHenkatenDetails(ref AddHenkatenIP ip, ref AddHenkatenOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostHenkatenDetailsBL bl = new PostHenkatenDetailsBL(ref dbc);
                rc = bl.InsertHenkatenDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int ConfirmStartVehicle(ref ConfirmStartVehicleIP ip, ref ConfirmStartVehicleOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ValidateShiftStartVehicleBL bl = new ValidateShiftStartVehicleBL(ref dbc);
                rc = bl.ValidateShiftStartVehicle(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetShiftWiseProcessdetails(ref ShiftWiseProcessDetailsIP ip, ref ShiftWiseProcessdetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetShiftWiseProcessdetailsBL bl = new GetShiftWiseProcessdetailsBL(ref dbc);
                rc = bl.GetShiftWiseProcessdetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int MapOpenHenkatenDetails(ref MapOpenHenkatenDetailsIP ip, ref MapOpenHenkatenDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                MapOpenHenkatenDetailsBL bl = new MapOpenHenkatenDetailsBL(ref dbc);
                rc = bl.MapPrevOpenHenkaten(ref ip, ref op);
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
