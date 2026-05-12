using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.TransactionWeb;
using System.Collections.Generic;
using System;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class PutTransactionWebEditBL : BusinessLogicBC
    {
        public PutTransactionWebEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to update Kaku.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutTransactionWebEdit(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            List<TB_R_VEHICLE> tmpVehicle = new List<TB_R_VEHICLE>();
            whereCondition = "WHERE VIN = '" + ip.vinNo + "'";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicle.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, For VinNo = " + ip.vinNo;
                op.returnValue = -2;
                return -2;
            }

            tmpVehicle[0].KAKU_STATUS = true;
            tmpVehicle[0].UPDATE_BY = ip.userId;
            tmpVehicle[0].UPDATE_ON = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.returnValue = 2;

            return rc;
        }

        public int PutTransactionWebExportUpdate(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            List<TB_R_VEHICLE> tmpVehicle = new List<TB_R_VEHICLE>();
            whereCondition = "WHERE PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpVehicle.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, For VinNo = " + ip.vinNo;
                op.returnValue = -2;
                return -2;
            }

            tmpVehicle[0].EXPORT_STATUS = true;
            tmpVehicle[0].EXPORT_UPDATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpVehicle);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.vehicleDetail = tmpVehicle[0];
            op.returnValue = 2;

            return rc;
        }

        public int PutTransactionWebFeedToLine(ref PutTransactionWebEditIP ip, ref PutTransactionWebEditOP op)
        {
            List<TB_R_VEH_DEFECT_H> tmpDefect = new List<TB_R_VEH_DEFECT_H>();
            whereCondition = "WHERE PK_ID = " + ip.pkId;
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpDefect.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, For PK_ID = " + ip.pkId;
                op.returnValue = -2;
                return -2;
            }

            tmpDefect[0].DEFECT_NO = "FEED";
            tmpDefect[0].UPDATE_BY = ip.userId;
            tmpDefect[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpDefect);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.returnValue = 2;

            return rc;
        }
    }
}
