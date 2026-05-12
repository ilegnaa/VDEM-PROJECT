using log4net;
using Microsoft.AppCenter.Ingestion.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface;
using VDEM.Lib.Interface.Report;

namespace VDEM.Lib.BusinessLogic.Report
{
    public class ReportMainBL
    {
        private int rc;
        private DBConnection dbc;
        public static readonly ILog log = LogManager.GetLogger(typeof(BusinessLogicBC));
        public ReportMainBL()
        {
     
        }

        public int GetPrinterDetails(ref GetPrinterDetailsIP ip, ref GetPrinterDetailsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPrinterDetailsBL bl = new GetPrinterDetailsBL(ref dbc);
                rc = bl.GetPrinterDetails(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int PostRangeOfDatesData(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                PostRangeOfDatesDataBL bl = new PostRangeOfDatesDataBL(ref dbc);
                rc = bl.PostRangeOfDatesData(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int LineWiseRangeOfDatesNo(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                LineWiseRangeOfDatesNoBL bl = new LineWiseRangeOfDatesNoBL(ref dbc);
                rc = bl.LineWiseRangeOfDatesNo(ref ip, ref op);
            }
            catch (Exception ex)
            {
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int LineWiseRangeOfDatesDPV(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                LineWiseRangeOfDatesDPVBL bl = new LineWiseRangeOfDatesDPVBL(ref dbc);
                rc = bl.LineWiseRangeOfDatesDPV(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int ShopWiseRangeOfDatesNo(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ShopWiseRangeOfDatesNoBL bl = new ShopWiseRangeOfDatesNoBL(ref dbc);
                rc = bl.ShopWiseRangeOfDatesNo(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int ShopWiseRangeOfDatesDPV(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                ShopWiseRangeOfDatesDPVBL bl = new ShopWiseRangeOfDatesDPVBL(ref dbc);
                rc = bl.ShopWiseRangeOfDatesDPV(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int RankWiseRangeOfDatesNo(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                RankWiseRangeOfDatesNoBL bl = new RankWiseRangeOfDatesNoBL(ref dbc);
                rc = bl.RankWiseRangeOfDatesNo(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int RankWiseRangeOfDatesDPV(ref PostRangeOfDataIP ip, ref PostRangeOfDataOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                RankWiseRangeOfDatesDPVBL bl = new RankWiseRangeOfDatesDPVBL(ref dbc);
                rc = bl.RankWiseRangeOfDatesDPV(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }

        public int GetPlantKpiMetrics(ref GetPlantKpiMetricsIP ip, ref GetPlantKpiMetricsOP op)
        {
            InputDto _ip = ip;
            OutputDto _op = op;

            if (DBConnectionManagementBL.RequestConnectionObject(ref dbc, ref _ip, ref _op) < 0)
            {
                return -1;
            }
            try
            {
                GetPlantKpiMetricsBL bl = new GetPlantKpiMetricsBL(ref dbc);
                rc = bl.GetPlantKpiMetrics(ref ip, ref op);
            }
            catch (Exception ex)
            {
                log.Info(ex.Message);
                op.returnMessage = ex.Message;
                op.returnValue = rc;
            }

            DBConnectionManagementBL.FreeConnectionObject(ref dbc, ref _ip, ref _op);
            return rc;
        }
    }
}
