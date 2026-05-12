using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.HenkatenUpdateDetails;

namespace VDEM.Lib.BusinessLogic.HenkatenUpdateDetails
{
    public class HenkatenUpdateDetailsMainBL
    {
        private int rc;
        private DBConnection dbc;

        public HenkatenUpdateDetailsMainBL()
        {
        }

        ///<summary>
        ///calling PutHenkatenUpateDetails method 
        ///</summary>
        ///<param name="ip"></param>
        /// <param name="op"></param>
        /// Insert record of Update Details in Henkathen Details Table 
        
        public int PutHenkatenUpdateDetailsBL(ref PutHenkatenUpdateDetailsIP ip, ref PutHenkatenUpdateDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutHenkatenUpdateDetailsBL bl = new PutHenkatenUpdateDetailsBL(ref dbc);
                rc = bl.PutHenkatenUpdateDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PutHenkathenAddVehicleBL(ref PutHenkathenAddVehicleIP ip, ref PutHenkathenAddVehicleOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;
            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutHenkathenAddVehicleBL bl = new PutHenkathenAddVehicleBL(ref dbc);
                rc = bl.PutHenkathenAddVehicle(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int GetHenkatenUpdateDetailsBL(ref GetUpdateDetailsIP ip, ref GetUpdateDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkatenUpdateDetailsBL bl = new GetHenkatenUpdateDetailsBL(ref dbc);
                rc = bl.GetHenkatenUpdateDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }
            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetHenkathenAppliedCriteriasBL(ref GetHenkathenAppliedCriteriasIP ip, ref GetHenkathenAppliedCriteriasOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetHenkathenAppliedCriteriasBL bl = new GetHenkathenAppliedCriteriasBL(ref dbc);
                rc = bl.GetHenkathenAppliedCriterias(ref ip, ref op);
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
