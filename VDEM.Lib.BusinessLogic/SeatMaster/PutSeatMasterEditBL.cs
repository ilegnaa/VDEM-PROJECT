using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SeatMaster;
using System.Collections.Generic;
using System;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SeatMaster
{
    public class PutSeatMasterEditBL : BusinessLogicBC
    {
        public PutSeatMasterEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to Edit a Area Main master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        public int PutSeatMasterEdit(ref PutSeatMasterEditIP ip, ref PutSeatMasterEditOP op)
        {
            

            if (ip.seatMaster.PK_ID == 0)
            {
                op.returnMessage = "PK_ID is Equl To Zero, Primary Key ID = " + ip.seatMaster.PK_ID.ToString();
                op.returnValue = -1;
                return -1;
            }

            List<TB_M_SEAT_MASTER> tmpSeatMaster = new List<TB_M_SEAT_MASTER>();
            whereCondition = "WHERE PK_ID = " + ip.seatMaster.PK_ID.ToString();
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSeatMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSeatMaster.Count != 1)
            {
                op.returnMessage = "No Data or Multiple Data, Primary Key PK_ID = " + ip.seatMaster.PK_ID.ToString();
                op.returnValue = -2;
                return -2;
            }

            if (tmpSeatMaster[0].IS_ACTIVE != ip.seatMaster.IS_ACTIVE)
            {
                if (ip.seatMaster.IS_ACTIVE == false)
                {
                    DataTable oData = new DataTable();
                    DataSet tmpData = new DataSet();
                    List<string> QuerLists = new List<string>();
                    string strQuery;

                    QuerLists.Add("select Count(*) as tmpSuffix from TB_M_SUFFIX_MASTER where PK_ID_SEAT_TYPE = " + ip.seatMaster.PK_ID + " and IS_ACTIVE = 1");

                    rc = dbc.ExecuteSql(ref errorMessage, QuerLists, ref tmpData);
                    if (rc < 0)
                    {
                        log.Error("Error: " + errorMessage);
                        op.returnValue = rc;
                        op.returnMessage = errorMessage;
                        return rc;
                    }

                    if (tmpData.Tables.Count > 0)
                    {
                        bool isReturn = false;
                        if (Convert.ToInt32(tmpData.Tables["Table1"].Rows[0]["tmpSuffix"]) > 0)
                        {
                            isReturn = true;
                            if (op.returnMessage != null)
                            {
                                op.returnMessage = op.returnMessage + ", Suffix";
                            }
                            else
                            {
                                op.returnMessage = "This Seat is referenced to Suffix";
                            }
                        }
                        if (isReturn == true)
                        {
                            op.returnValue = -9;
                            return -1;
                        }
                    }
                }
            }

            if (ip.seatMaster.SEAT_CODE != tmpSeatMaster[0].SEAT_CODE)

            {
                List<TB_M_SEAT_MASTER> tmp = new List<TB_M_SEAT_MASTER>();
                whereCondition = " Where SEAT_CODE = '" + ip.seatMaster.SEAT_CODE + "' AND PK_ID_PLANT = " + ip.seatMaster.PK_ID_PLANT;
                
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -2;
                    op.returnMessage = "Duplicate Code Entry";
                    return -1;
                }
            }

            if (ip.seatMaster.SEAT_NAME.ToUpper() != tmpSeatMaster[0].SEAT_NAME.ToUpper())
            {
                List<TB_M_SEAT_MASTER> tmp = new List<TB_M_SEAT_MASTER>();
                whereCondition = " Where SEAT_NAME = '" + ip.seatMaster.SEAT_NAME + "' AND PK_ID_PLANT = " + ip.seatMaster.PK_ID_PLANT;
                rc = dbc.Select(ref errorMessage, whereCondition, ref tmp);
                if (rc < 0)
                {
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }

                if (tmp.Count > 0)
                {
                    op.returnValue = -3;
                    op.returnMessage = "Duplicate Seat Name";
                    return -1;
                }
            }
            tmpSeatMaster[0].PK_ID_PLANT = ip.seatMaster.PK_ID_PLANT;
            tmpSeatMaster[0].SEAT_CODE = ip.seatMaster.SEAT_CODE;
            tmpSeatMaster[0].SEAT_NAME = ip.seatMaster.SEAT_NAME;
            tmpSeatMaster[0].IS_ACTIVE = ip.seatMaster.IS_ACTIVE;
            tmpSeatMaster[0].UPDATE_BY = ip.seatMaster.UPDATE_BY;
            tmpSeatMaster[0].UPDATE_DATE = DateTime.Now;

            rc = dbc.Save(ref errorMessage, ref tmpSeatMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.seatMaster = tmpSeatMaster[0];

            return rc;
        }
    }
}
