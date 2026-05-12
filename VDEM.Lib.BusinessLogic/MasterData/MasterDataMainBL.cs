using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.MasterData;

namespace VDEM.Lib.BusinessLogic.MasterData
{
    public class MasterDataMainBL
    {
        private int rc;
        private DBConnection dbc;
        public MasterDataMainBL()
        {

        }
        /// <summary>
        /// Calling GetMasterData method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Get all master data queries</returns>
        public int GetMasterData(ref GetMasterDataIP ip, ref GetMasterDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMasterDataBL bl = new GetMasterDataBL(ref dbc);
                rc = bl.GetMasterData(ref ip, ref op);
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
        /// Calling GetSourceImages method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Get all Images</returns>
        public int GetSourceImages(ref GetSourceImagesIP ip, ref GetSourceImagesOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetSourceImagesBL bl = new GetSourceImagesBL(ref dbc);
                rc = bl.GetSourceImages(ref ip, ref op);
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
        /// Calling PutMasterData method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Get all master data queries</returns>
        public int PutMasterData(ref PutMasterDataIP ip, ref PutMasterDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PutMasterDataBL bl = new PutMasterDataBL(ref dbc);
                rc = bl.PutMasterData(ref ip, ref op);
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
        /// Calling GetMasterData method 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Get all master data queries for VLT</returns>
        public int GetMasterDataForVLT(ref GetMasterDataIP ip, ref GetMasterDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetMasterDataForVLTBL bl = new GetMasterDataForVLTBL(ref dbc);
                rc = bl.GetMasterDataForVLT(ref ip, ref op);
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
