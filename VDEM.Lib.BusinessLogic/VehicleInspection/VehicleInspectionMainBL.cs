using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.BusinessLogic.VehicleInspection
{
    /// <summary>
    /// Common class declared for all business logics related to Vehicle Inspection
    /// </summary>
    public class VehicleInspectionMainBL
    {
        private int rc;
        private DBConnection dbc;

        public VehicleInspectionMainBL()
        {

        }

        /// <summary>
        /// Calling PostSpecInspectionDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PostSpecInspectionDetails(ref PostSpecInspectionDetailsIP ip, ref PostSpecInspectionDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostSpecInspectionDetailsBL bl = new PostSpecInspectionDetailsBL(ref dbc);
                rc = bl.PostSpecInspectionDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        /// <summary>
        /// Calling PostAreaInspectionDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PostAreaInspectionDetails(ref PostAreaInspectionDetailsIP ip, ref PostAreaInspectionDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostAreaInspectionDetailsBL bl = new PostAreaInspectionDetailsBL(ref dbc);
                rc = bl.PostAreaInspectionDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        /// <summary>
        /// Calling PostQholdInspectionDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PostQholdInspectionDetails(ref PostQholdInspectionDetailsIP ip, ref PostQholdInspectionDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostQholdInspectionDetailsBL bl = new PostQholdInspectionDetailsBL(ref dbc);
                rc = bl.PostQholdInspectionDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }


        /// <summary>
        /// Calling PostInspectionDefectsDetails method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PostInspectionDefectsDetails(ref PostInspectionDefectsDetailsIP ip, ref PostInspectionDefectsDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostInspectionDefectsDetailsBL bl = new PostInspectionDefectsDetailsBL(ref dbc);
                rc = bl.PostInspectionDefectsDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
        public int ValidateSubAssyForMarriage(ref ValidateSubAssyMarriageIP ip, ref ValidateSubAssyMarriageOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ValidateSubAssyMarriageBL bl = new ValidateSubAssyMarriageBL(ref dbc);
                rc = bl.ValidateSubAssyMarriage(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
                throw ex;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
    }
}
